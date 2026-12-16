using System.Text.RegularExpressions;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class DonHangRepository
    {
        public const string HoanTat = "DaHoanTat";
        public const string ChoXacNhan = "ChoXacNhan";
        public const string DaHuy = "DaHuy";

        private readonly DbContextOptions<AppDbContext> _options;

        public DonHangRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tìm đơn hàng (tối đa 500 đơn; đơn chờ xác nhận lên trước, rồi mới nhất trước).
        // tuKhoa: mã đơn (DH-0185 / 185) hoặc tên khách / nhân viên; ngay: lọc theo ngày lập; trangThai: mã trạng thái hoặc null
        public async Task<List<DonHangDTO>> TimAsync(string? tuKhoa, DateTime? ngay, string? trangThai)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblHoaDon> truyVan = db.TblHoaDons.AsQueryable();

                string tuKhoaDaCat = (tuKhoa ?? "").Trim();
                if (tuKhoaDaCat.Length > 0)
                {
                    string chuSo = Regex.Replace(tuKhoaDaCat, @"\D", "");

                    // Gõ mã đơn ("DH-0008", "8", "0008"): khớp đơn có số mã chứa dãy số đó.
                    // Còn lại: tìm theo khách, nhân viên lập, "Khách lẻ"
                    bool laMaDon = Regex.IsMatch(tuKhoaDaCat, @"^\s*(dh)?[-\s]*\d+\s*$", RegexOptions.IgnoreCase);
                    string soKhongSo0 = chuSo.TrimStart('0');
                    bool coSo = soKhongSo0.Length > 0;
                    int maDon = -1;
                    if (chuSo.Length > 0 && chuSo.Length < 9)
                    {
                        maDon = int.Parse(chuSo);
                    }

                    if (laMaDon)
                    {
                        truyVan = truyVan.Where(hoaDon => hoaDon.MaHoaDon == maDon
                            || (coSo && hoaDon.MaHoaDon.ToString().Contains(soKhongSo0)));
                    }
                    else
                    {
                        // Tìm tên không phân biệt dấu: lọc trong bộ nhớ rồi lấy danh sách mã khớp
                        List<int> maKhachKhop = new List<int>();
                        var tatCaKhach = await db.TblKhachHangs.Select(khach => new { khach.MaKhachHang, khach.TenKhachHang }).ToListAsync();
                        foreach (var khach in tatCaKhach)
                        {
                            if (VanBan.Khop(khach.TenKhachHang, tuKhoaDaCat))
                            {
                                maKhachKhop.Add(khach.MaKhachHang);
                            }
                        }

                        List<int> maNhanVienKhop = new List<int>();
                        var tatCaNhanVien = await db.TblTaiKhoans.Select(taiKhoan => new { taiKhoan.MaTaiKhoan, taiKhoan.HoTen }).ToListAsync();
                        foreach (var nhanVien in tatCaNhanVien)
                        {
                            if (VanBan.Khop(nhanVien.HoTen, tuKhoaDaCat))
                            {
                                maNhanVienKhop.Add(nhanVien.MaTaiKhoan);
                            }
                        }

                        bool timKhachLe = VanBan.Khop("Khách lẻ", tuKhoaDaCat);

                        truyVan = truyVan.Where(hoaDon => hoaDon.MaHoaDon == maDon
                            || (timKhachLe && hoaDon.MaKhachHang == null)
                            || (hoaDon.MaKhachHang != null && maKhachKhop.Contains(hoaDon.MaKhachHang.Value))
                            || maNhanVienKhop.Contains(hoaDon.MaTaiKhoan));
                    }
                }

                if (ngay != null)
                {
                    DateTime dauNgay = ngay.Value.Date;
                    DateTime dauNgayHomSau = dauNgay.AddDays(1);
                    truyVan = truyVan.Where(hoaDon => hoaDon.NgayLap >= dauNgay && hoaDon.NgayLap < dauNgayHomSau);
                }

                if (!string.IsNullOrEmpty(trangThai))
                {
                    truyVan = truyVan.Where(hoaDon => hoaDon.TrangThai == trangThai);
                }

                // Sắp xếp: đơn chờ xác nhận trước, sau đó đơn mới nhất trước
                IOrderedQueryable<TblHoaDon> truyVanDaSapXep = truyVan
                    .OrderBy(hoaDon => hoaDon.TrangThai == ChoXacNhan ? 0 : 1)
                    .ThenByDescending(hoaDon => hoaDon.NgayLap);

                // Dựng DTO ngay trên SQL (tên khách, số lần đổi được tính bằng SQL)
                IQueryable<DonHangDTO> truyVanDto = truyVanDaSapXep
                    .Take(500)
                    .Select(hoaDon => new DonHangDTO
                    {
                        MaHoaDon = hoaDon.MaHoaDon,
                        TenKhach = hoaDon.MaKhachHangNavigation != null ? hoaDon.MaKhachHangNavigation.TenKhachHang : "Khách lẻ",
                        NgayLap = hoaDon.NgayLap,
                        GiamGia = hoaDon.GiamGia,
                        TongTien = hoaDon.TongTien,
                        TrangThai = hoaDon.TrangThai,
                        NhanVien = hoaDon.MaTaiKhoanNavigation.HoTen,
                        PhuongThuc = hoaDon.PhuongThucThanhToan ?? "",
                        LoaiHoaDon = hoaDon.LoaiHoaDon,
                        NgayXacNhan = hoaDon.NgayXacNhan,
                        GhiChu = hoaDon.GhiChu,
                        SoLanDoi = hoaDon.TblPhieuDoiTras.Count(phieu => phieu.TrangThai == "DaHoanTat")
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy các dòng chi tiết (mặt hàng, số lượng, thành tiền) của một đơn
        public async Task<List<DongDonHangDTO>> LayChiTietAsync(int maHoaDon)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<DongDonHangDTO> truyVanDto = db.TblChiTietBans
                    .Where(chiTiet => chiTiet.MaHoaDon == maHoaDon)
                    .Select(chiTiet => new DongDonHangDTO
                    {
                        MatHang = chiTiet.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham + " · "
                            + chiTiet.MaBienTheNavigation.MaMauSacNavigation.TenMauSac + " / "
                            + chiTiet.MaBienTheNavigation.MaKichCoNavigation.TenKichCo,
                        SoLuong = chiTiet.SoLuong,
                        ThanhTien = chiTiet.ThanhTien ?? chiTiet.SoLuong * chiTiet.DonGiaBan
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Chỉ hủy được đơn chưa thanh toán (Chờ xác nhận, chưa trừ kho)
        public async Task HuyAsync(int maHoaDon, string lyDo)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblHoaDon? hoaDon = await db.TblHoaDons.FindAsync(maHoaDon);
                if (hoaDon == null)
                {
                    throw new InvalidOperationException("Không tìm thấy đơn hàng.");
                }

                if (hoaDon.TrangThai == HoanTat)
                {
                    throw new InvalidOperationException("Đơn đã hoàn thành không hủy trực tiếp được. Hãy dùng nghiệp vụ Đổi/Trả hàng.");
                }
                if (hoaDon.TrangThai != ChoXacNhan || hoaDon.DaTruKho)
                {
                    throw new InvalidOperationException("Chỉ hủy được đơn đang chờ xác nhận.");
                }

                hoaDon.TrangThai = DaHuy;
                hoaDon.GhiChu = "Lý do hủy: " + lyDo;
                await db.SaveChangesAsync();
            }
        }

        // Xác nhận hoàn thành: kiểm tra tồn mọi biến thể, trừ kho + đổi trạng thái trong 1 Transaction (BR02)
        public async Task XacNhanAsync(int maHoaDon, int maTaiKhoan)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                // Transaction chạy trong execution strategy để tự thử lại khi lỗi kết nối tạm thời
                await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
                {
                    db.ChangeTracker.Clear();
                    using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
                    {
                        TblHoaDon? hoaDon = await db.TblHoaDons
                            .Include(hd => hd.TblChiTietBans)
                            .FirstOrDefaultAsync(hd => hd.MaHoaDon == maHoaDon);
                        if (hoaDon == null)
                        {
                            throw new InvalidOperationException("Không tìm thấy đơn hàng.");
                        }
                        if (hoaDon.TrangThai != ChoXacNhan || hoaDon.DaTruKho)
                        {
                            throw new InvalidOperationException("Chỉ xác nhận được đơn đang chờ xác nhận.");
                        }

                        // Gộp số lượng cần theo từng biến thể (giữ thứ tự xuất hiện đầu tiên)
                        List<int> thuTuMaBienThe = new List<int>();
                        Dictionary<int, int> soLuongCanTheoMa = new Dictionary<int, int>();
                        foreach (TblChiTietBan chiTiet in hoaDon.TblChiTietBans)
                        {
                            if (!soLuongCanTheoMa.ContainsKey(chiTiet.MaBienThe))
                            {
                                thuTuMaBienThe.Add(chiTiet.MaBienThe);
                                soLuongCanTheoMa[chiTiet.MaBienThe] = 0;
                            }
                            soLuongCanTheoMa[chiTiet.MaBienThe] = soLuongCanTheoMa[chiTiet.MaBienThe] + chiTiet.SoLuong;
                        }

                        Dictionary<int, TblBienThe> bienTheTheoMa = await db.TblBienThes
                            .Include(bienThe => bienThe.MaSanPhamNavigation)
                            .Include(bienThe => bienThe.MaMauSacNavigation)
                            .Include(bienThe => bienThe.MaKichCoNavigation)
                            .Where(bienThe => thuTuMaBienThe.Contains(bienThe.MaBienThe))
                            .ToDictionaryAsync(bienThe => bienThe.MaBienThe);

                        // Quy tắc: mọi biến thể phải đủ tồn kho, thiếu một cái là không xác nhận
                        List<string> danhSachThieu = new List<string>();
                        foreach (int maBienThe in thuTuMaBienThe)
                        {
                            int soLuongCan = soLuongCanTheoMa[maBienThe];
                            TblBienThe? bienThe;
                            bool coBienThe = bienTheTheoMa.TryGetValue(maBienThe, out bienThe);
                            if (!coBienThe || bienThe == null)
                            {
                                throw new InvalidOperationException("Không tìm thấy biến thể #" + maBienThe + ".");
                            }

                            if (bienThe.SoLuongTon < soLuongCan)
                            {
                                string moTa = bienThe.MaSanPhamNavigation.TenSanPham + " " + bienThe.MaMauSacNavigation.TenMauSac + "/" + bienThe.MaKichCoNavigation.TenKichCo
                                    + " (cần " + soLuongCan + ", còn " + bienThe.SoLuongTon + ")";
                                danhSachThieu.Add(moTa);
                            }
                        }
                        if (danhSachThieu.Count > 0)
                        {
                            throw new InvalidOperationException("Không đủ tồn kho: " + string.Join("; ", danhSachThieu) + ". Đơn giữ nguyên Chờ xác nhận.");
                        }

                        // Trừ kho + ghi lịch sử kho cho từng biến thể
                        foreach (int maBienThe in thuTuMaBienThe)
                        {
                            TblBienThe bienThe = bienTheTheoMa[maBienThe];
                            int soLuongCan = soLuongCanTheoMa[maBienThe];
                            await LichSuKhoRepository.GhiAsync(db, bienThe.MaBienThe, maTaiKhoan, "BanHang", -soLuongCan, bienThe.SoLuongTon, hoaDon.MaHoaDon, "Xác nhận hoàn thành đơn");
                        }

                        hoaDon.TrangThai = HoanTat;
                        hoaDon.DaTruKho = true;
                        hoaDon.NgayXacNhan = DateTime.Now;
                        await db.SaveChangesAsync();
                        await giaoDich.CommitAsync();
                    }
                });
            }
        }
    }
}
