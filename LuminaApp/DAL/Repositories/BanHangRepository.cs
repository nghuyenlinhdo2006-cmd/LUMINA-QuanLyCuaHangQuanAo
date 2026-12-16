using System.Text.RegularExpressions;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Truy vấn và lưu đơn bán tại quầy (không sửa AppDbContext/Entities)
    public class BanHangRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public BanHangRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tìm sản phẩm còn kinh doanh (và còn ít nhất một biến thể còn tồn) theo tên hoặc mã (SP-014 / 14).
        // tuKhoa: rỗng = lấy tất cả. Kết quả: danh sách sản phẩm kèm giá thấp nhất
        public async Task<List<SanPhamBanDTO>> TimSanPhamAsync(string? tuKhoa)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblSanPham> truyVan = db.TblSanPhams
                    .Where(sanPham => !sanPham.TrangThai.StartsWith("Ng")
                        && sanPham.TblBienThes.Any(bienThe => !bienThe.TrangThai.StartsWith("Ng") && bienThe.SoLuongTon > 0));

                string tuKhoaDaCat = (tuKhoa ?? "").Trim();
                if (tuKhoaDaCat.Length > 0)
                {
                    // Lấy phần số trong từ khóa để so với mã sản phẩm
                    string chuSo = Regex.Replace(tuKhoaDaCat, @"\D", "");
                    int maSanPham = -1;
                    if (chuSo.Length > 0 && chuSo.Length < 9)
                    {
                        maSanPham = int.Parse(chuSo);
                    }

                    // Tìm theo tên không phân biệt dấu: lọc trong bộ nhớ rồi lấy danh sách mã
                    var tatCaSanPham = await db.TblSanPhams.Select(sanPham => new { sanPham.MaSanPham, sanPham.TenSanPham }).ToListAsync();
                    List<int> danhSachMaKhop = new List<int>();
                    foreach (var sanPham in tatCaSanPham)
                    {
                        if (VanBan.Khop(sanPham.TenSanPham, tuKhoaDaCat))
                        {
                            danhSachMaKhop.Add(sanPham.MaSanPham);
                        }
                    }

                    truyVan = truyVan.Where(sanPham => danhSachMaKhop.Contains(sanPham.MaSanPham) || sanPham.MaSanPham == maSanPham);
                }

                // Giá thấp nhất được tính ngay trên SQL
                IQueryable<SanPhamBanDTO> truyVanDto = truyVan
                    .OrderBy(sanPham => sanPham.MaSanPham)
                    .Select(sanPham => new SanPhamBanDTO
                    {
                        MaSanPham = sanPham.MaSanPham,
                        TenSanPham = sanPham.TenSanPham,
                        GiaTu = sanPham.TblBienThes.Where(bienThe => !bienThe.TrangThai.StartsWith("Ng")).Min(bienThe => bienThe.GiaBan)
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy các biến thể còn kinh doanh của một sản phẩm, sắp theo màu rồi cỡ
        public async Task<List<BienTheBanDTO>> LayBienTheAsync(int maSanPham)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<BienTheBanDTO> truyVanDto = db.TblBienThes
                    .Where(bienThe => bienThe.MaSanPham == maSanPham && !bienThe.TrangThai.StartsWith("Ng"))
                    .OrderBy(bienThe => bienThe.MaMauSac)
                    .ThenBy(bienThe => bienThe.MaKichCo)
                    .Select(bienThe => new BienTheBanDTO
                    {
                        MaBienThe = bienThe.MaBienThe,
                        MaMauSac = bienThe.MaMauSac,
                        TenMauSac = bienThe.MaMauSacNavigation.TenMauSac,
                        MaKichCo = bienThe.MaKichCo,
                        TenKichCo = bienThe.MaKichCoNavigation.TenKichCo,
                        GiaBan = bienThe.GiaBan,
                        SoLuongTon = bienThe.SoLuongTon
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy danh sách khách hàng còn hoạt động, sắp theo tên
        public async Task<List<KhachBanDTO>> LayKhachHangAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<KhachBanDTO> truyVanDto = db.TblKhachHangs
                    .Where(khach => !khach.TrangThai.StartsWith("Ng"))
                    .OrderBy(khach => khach.TenKhachHang)
                    .Select(khach => new KhachBanDTO { MaKhachHang = khach.MaKhachHang, TenKhachHang = khach.TenKhachHang });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lưu đơn. hoanTat = true: đơn bán hoàn tất, trừ kho + ghi lịch sử kho.
        // hoanTat = false: lưu đơn "Chờ xác nhận", chưa trừ kho. Trả về mã hóa đơn.
        public async Task<int> LuuDonAsync(int maTaiKhoan, int? maKhachHang, IReadOnlyList<DongGioDTO> gio,
                                           decimal giamGia, string phuongThuc, bool hoanTat)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                // Transaction chạy trong execution strategy để tự thử lại khi lỗi kết nối tạm thời
                var strategy = db.Database.CreateExecutionStrategy();
                return await strategy.ExecuteAsync(async () =>
                {
                    db.ChangeTracker.Clear();
                    using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
                    {
                        // Giá và tồn kho lấy lại từ database, không tin số liệu từ giao diện
                        List<int> danhSachMaBienThe = new List<int>();
                        foreach (DongGioDTO dong in gio)
                        {
                            danhSachMaBienThe.Add(dong.MaBienThe);
                        }

                        Dictionary<int, TblBienThe> bienTheTheoMa = await db.TblBienThes
                            .Include(bienThe => bienThe.MaSanPhamNavigation)
                            .Where(bienThe => danhSachMaBienThe.Contains(bienThe.MaBienThe))
                            .ToDictionaryAsync(bienThe => bienThe.MaBienThe);

                        if (maKhachHang != null)
                        {
                            bool khachTonTai = await db.TblKhachHangs.AnyAsync(khach => khach.MaKhachHang == maKhachHang);
                            if (!khachTonTai)
                            {
                                throw new InvalidOperationException("Khách hàng không tồn tại.");
                            }
                        }

                        // Đơn hoàn tất: bán xong ngay; đơn chưa hoàn tất: chờ xác nhận
                        TblHoaDon hoaDon = new TblHoaDon
                        {
                            MaKhachHang = maKhachHang,
                            MaTaiKhoan = maTaiKhoan,
                            NgayLap = DateTime.Now,
                            PhuongThucThanhToan = phuongThuc,
                            DaTruKho = hoanTat,
                            DaHoanKho = false,
                            GhiChu = "Bán tại quầy"
                        };
                        if (hoanTat)
                        {
                            hoaDon.NgayXacNhan = DateTime.Now;
                            hoaDon.LoaiHoaDon = "BanHang";
                            hoaDon.TrangThai = "DaHoanTat";
                        }
                        else
                        {
                            hoaDon.NgayXacNhan = null;
                            hoaDon.LoaiHoaDon = "DatHang";
                            hoaDon.TrangThai = "ChoXacNhan";
                        }

                        // Kiểm tra từng dòng: còn kinh doanh, số lượng > 0, đủ tồn kho
                        decimal tongTien = 0;
                        foreach (DongGioDTO dong in gio)
                        {
                            TblBienThe? bienThe;
                            bool coBienThe = bienTheTheoMa.TryGetValue(dong.MaBienThe, out bienThe);
                            if (!coBienThe || bienThe == null)
                            {
                                throw new InvalidOperationException("Sản phẩm \"" + dong.Ten + "\" không còn kinh doanh.");
                            }
                            if (bienThe.TrangThai.StartsWith("Ng") || bienThe.MaSanPhamNavigation.TrangThai.StartsWith("Ng"))
                            {
                                throw new InvalidOperationException("Sản phẩm \"" + dong.Ten + "\" không còn kinh doanh.");
                            }
                            if (dong.SoLuong <= 0)
                            {
                                throw new InvalidOperationException("Số lượng của \"" + dong.Ten + "\" phải lớn hơn 0.");
                            }
                            if (bienThe.SoLuongTon < dong.SoLuong)
                            {
                                throw new InvalidOperationException("\"" + dong.Ten + "\" chỉ còn " + bienThe.SoLuongTon + " sản phẩm trong kho.");
                            }

                            TblChiTietBan chiTiet = new TblChiTietBan { MaBienThe = bienThe.MaBienThe, SoLuong = dong.SoLuong, DonGiaBan = bienThe.GiaBan };
                            hoaDon.TblChiTietBans.Add(chiTiet);
                            tongTien = tongTien + bienThe.GiaBan * dong.SoLuong;
                        }

                        // Giảm giá nằm trong khoảng 0 .. tổng tiền
                        hoaDon.GiamGia = Math.Min(Math.Max(giamGia, 0), tongTien);
                        hoaDon.TongTien = tongTien - hoaDon.GiamGia;

                        db.TblHoaDons.Add(hoaDon);
                        await db.SaveChangesAsync();   // có MaHoaDon để ghi lịch sử kho

                        // Chỉ đơn hoàn tất mới ghi lịch sử kho (hàm Ghi cũng trừ tồn kho)
                        if (hoanTat)
                        {
                            foreach (DongGioDTO dong in gio)
                            {
                                TblBienThe bienThe = bienTheTheoMa[dong.MaBienThe];
                                await LichSuKhoRepository.GhiAsync(db, bienThe.MaBienThe, maTaiKhoan, "BanHang", -dong.SoLuong, bienThe.SoLuongTon, hoaDon.MaHoaDon, "Bán tại quầy");
                            }
                            await db.SaveChangesAsync();
                        }

                        await giaoDich.CommitAsync();
                        return hoaDon.MaHoaDon;
                    }
                });
            }
        }
    }
}
