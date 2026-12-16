using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class DoiTraRepository
    {
        public const string DoiHang = "DoiHang";
        public const string TraHang = "TraHang";

        private readonly DbContextOptions<AppDbContext> _options;

        public DoiTraRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Lấy đơn gốc kèm các dòng hàng và số lượng đã đổi. Trả null nếu không có đơn.
        // Chỉ cần đơn hoàn tất mới đổi hàng được (kiểm tra ở service).
        public async Task<(DonGocDTO? don, string trangThai)> LayDonAsync(int maHoaDon)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblHoaDon? hoaDon = await db.TblHoaDons
                    .Include(hd => hd.MaKhachHangNavigation)
                    .FirstOrDefaultAsync(hd => hd.MaHoaDon == maHoaDon);
                if (hoaDon == null)
                {
                    return (null, "");
                }

                string tenKhach = "Khách lẻ";
                if (hoaDon.MaKhachHangNavigation != null)
                {
                    tenKhach = hoaDon.MaKhachHangNavigation.TenKhachHang;
                }

                // Số lượng đã đổi (DaTra) của từng dòng được tính ngay trên SQL
                IQueryable<DongDonGocDTO> truyVanDong = db.TblChiTietBans
                    .Where(chiTiet => chiTiet.MaHoaDon == maHoaDon)
                    .Select(chiTiet => new DongDonGocDTO
                    {
                        MaChiTietBan = chiTiet.MaChiTietBan,
                        MaBienThe = chiTiet.MaBienThe,
                        MaSanPham = chiTiet.MaBienTheNavigation.MaSanPham,
                        TenSanPham = chiTiet.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham,
                        MauSac = chiTiet.MaBienTheNavigation.MaMauSacNavigation.TenMauSac,
                        KichCo = chiTiet.MaBienTheNavigation.MaKichCoNavigation.TenKichCo,
                        SoLuongMua = chiTiet.SoLuong,
                        DonGia = chiTiet.DonGiaBan,
                        DaTra = db.TblChiTietDoiTras
                            .Where(doiTra => doiTra.MaChiTietBan == chiTiet.MaChiTietBan && doiTra.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                            .Sum(doiTra => (int?)doiTra.SoLuongTra) ?? 0
                    });
                List<DongDonGocDTO> cacDong = await truyVanDong.ToListAsync();

                bool daDoi = await db.TblPhieuDoiTras.AnyAsync(phieu => phieu.MaHoaDon == maHoaDon && phieu.TrangThai == "DaHoanTat");

                DonGocDTO donGoc = new DonGocDTO
                {
                    MaHoaDon = hoaDon.MaHoaDon,
                    TenKhach = tenKhach,
                    NgayLap = hoaDon.NgayLap,
                    Dong = cacDong,
                    DaDoi = daDoi
                };
                return (donGoc, hoaDon.TrangThai);
            }
        }

        // Gợi ý tìm đơn gốc: các đơn đã hoàn tất gần đây (mã + tên khách), tối đa 500 đơn
        public async Task<List<(int ma, string khach)>> LayDonHoanTatGanDayAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                List<TblHoaDon> cacHoaDon = await db.TblHoaDons
                    .AsNoTracking()
                    .Include(hd => hd.MaKhachHangNavigation)
                    .Where(hd => hd.TrangThai == "DaHoanTat")
                    .OrderByDescending(hd => hd.NgayLap)
                    .Take(500)
                    .ToListAsync();

                List<(int ma, string khach)> ketQua = new List<(int ma, string khach)>();
                foreach (TblHoaDon hoaDon in cacHoaDon)
                {
                    string tenKhach = "Khách lẻ";
                    if (hoaDon.MaKhachHangNavigation != null)
                    {
                        tenKhach = hoaDon.MaKhachHangNavigation.TenKhachHang;
                    }
                    ketQua.Add((hoaDon.MaHoaDon, tenKhach));
                }
                return ketQua;
            }
        }

        // Lấy các sản phẩm còn bán và còn biến thể có tồn để chọn làm hàng thay thế
        public async Task<List<LuaChonDTO>> LaySanPhamDoiAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<LuaChonDTO> truyVanDto = db.TblSanPhams
                    .Where(sanPham => !sanPham.TrangThai.StartsWith("Ng")
                        && sanPham.TblBienThes.Any(bienThe => !bienThe.TrangThai.StartsWith("Ng") && bienThe.SoLuongTon > 0))
                    .OrderBy(sanPham => sanPham.TenSanPham)
                    .Select(sanPham => new LuaChonDTO { Ma = sanPham.MaSanPham, Ten = sanPham.TenSanPham });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy các biến thể còn bán và còn tồn của một sản phẩm (để chọn hàng thay thế)
        public async Task<List<BienTheDoiDTO>> LayBienTheDoiAsync(int maSanPham)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<BienTheDoiDTO> truyVanDto = db.TblBienThes
                    .Where(bienThe => bienThe.MaSanPham == maSanPham && !bienThe.TrangThai.StartsWith("Ng") && bienThe.SoLuongTon > 0)
                    .OrderBy(bienThe => bienThe.MaMauSac)
                    .ThenBy(bienThe => bienThe.MaKichCo)
                    .Select(bienThe => new BienTheDoiDTO
                    {
                        MaBienThe = bienThe.MaBienThe,
                        GiaBan = bienThe.GiaBan,
                        SoLuongTon = bienThe.SoLuongTon,
                        Ten = bienThe.MaMauSacNavigation.TenMauSac + " / " + bienThe.MaKichCoNavigation.TenKichCo
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Đổi 1 mặt hàng lấy 1 sản phẩm thay thế (giữ cho tương thích)
        public Task<KetQuaDoiTraDTO> XacNhanAsync(int maTaiKhoan, int maHoaDon, int maChiTietBan, int soLuong,
                                                  string lyDo, int? maBienTheDoi)
        {
            List<(int, int)> danhSachDoi = new List<(int, int)>();
            if (maBienTheDoi != null)
            {
                danhSachDoi.Add((maBienTheDoi.Value, soLuong));
            }
            return XacNhanNhieuAsync(maTaiKhoan, maHoaDon, maChiTietBan, soLuong, lyDo, danhSachDoi);
        }

        // Ghi phiếu + cập nhật kho trong một giao dịch: trả soLuongTra của 1 mặt hàng, nhận về 1..n sản phẩm thay thế.
        // Quy tắc: tổng giá trị hàng đổi phải >= giá trị hàng trả (khách không được hoàn tiền).
        public async Task<KetQuaDoiTraDTO> XacNhanNhieuAsync(int maTaiKhoan, int maHoaDon, int maChiTietBan, int soLuongTra,
                                                             string lyDo, IReadOnlyList<(int maBienThe, int soLuong)> doi)
        {
            if (doi == null || doi.Count == 0)
            {
                throw new InvalidOperationException("Vui lòng chọn ít nhất một sản phẩm thay thế.");
            }
            foreach ((int maBienThe, int soLuong) dongDoi in doi)
            {
                if (dongDoi.soLuong <= 0)
                {
                    throw new InvalidOperationException("Số lượng sản phẩm thay thế phải lớn hơn 0.");
                }
            }

            // Gộp các dòng trùng biến thể: cộng dồn số lượng (giữ thứ tự xuất hiện đầu tiên)
            List<int> thuTuMaBienThe = new List<int>();
            Dictionary<int, int> soLuongTheoMa = new Dictionary<int, int>();
            foreach ((int maBienThe, int soLuong) dongDoi in doi)
            {
                if (!soLuongTheoMa.ContainsKey(dongDoi.maBienThe))
                {
                    thuTuMaBienThe.Add(dongDoi.maBienThe);
                    soLuongTheoMa[dongDoi.maBienThe] = 0;
                }
                soLuongTheoMa[dongDoi.maBienThe] = soLuongTheoMa[dongDoi.maBienThe] + dongDoi.soLuong;
            }
            List<(int maBienThe, int soLuong)> gop = new List<(int maBienThe, int soLuong)>();
            foreach (int maBienThe in thuTuMaBienThe)
            {
                gop.Add((maBienThe, soLuongTheoMa[maBienThe]));
            }

            using (AppDbContext db = new AppDbContext(_options))
            {
                // Transaction chạy trong execution strategy để tự thử lại khi lỗi kết nối tạm thời
                var strategy = db.Database.CreateExecutionStrategy();
                return await strategy.ExecuteAsync(async () =>
                {
                    db.ChangeTracker.Clear();
                    using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
                    {
                        TblHoaDon? hoaDon = await db.TblHoaDons.FirstOrDefaultAsync(hd => hd.MaHoaDon == maHoaDon);
                        if (hoaDon == null)
                        {
                            throw new InvalidOperationException("Không tìm thấy đơn hàng.");
                        }
                        if (hoaDon.TrangThai != "DaHoanTat")
                        {
                            throw new InvalidOperationException("Chỉ đơn đã hoàn tất mới đổi hàng được.");
                        }

                        // Quy tắc: mỗi hóa đơn chỉ được đổi hàng một lần
                        bool daDoiRoi = await db.TblPhieuDoiTras.AnyAsync(phieuCu => phieuCu.MaHoaDon == maHoaDon && phieuCu.TrangThai == "DaHoanTat");
                        if (daDoiRoi)
                        {
                            throw new InvalidOperationException("Đơn DH-" + maHoaDon.ToString("D4") + " đã đổi hàng 1 lần, mỗi hóa đơn chỉ được đổi hàng một lần.");
                        }

                        TblChiTietBan? chiTietBan = await db.TblChiTietBans.FirstOrDefaultAsync(ct => ct.MaChiTietBan == maChiTietBan && ct.MaHoaDon == maHoaDon);
                        if (chiTietBan == null)
                        {
                            throw new InvalidOperationException("Mặt hàng không thuộc đơn này.");
                        }

                        // Số lượng trả phải từ 1 đến số còn lại có thể đổi
                        int daTra = await db.TblChiTietDoiTras
                            .Where(doiTra => doiTra.MaChiTietBan == maChiTietBan && doiTra.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                            .SumAsync(doiTra => (int?)doiTra.SoLuongTra) ?? 0;
                        int soLuongConLai = chiTietBan.SoLuong - daTra;
                        if (soLuongTra <= 0 || soLuongTra > soLuongConLai)
                        {
                            throw new InvalidOperationException("Số lượng trả phải từ 1 đến " + soLuongConLai + " (số còn lại có thể đổi hàng).");
                        }

                        TblBienThe bienTheTra = await db.TblBienThes.FirstAsync(bienThe => bienThe.MaBienThe == chiTietBan.MaBienThe);
                        Dictionary<int, TblBienThe> bienTheTheoMa = await db.TblBienThes
                            .Include(bienThe => bienThe.MaSanPhamNavigation)
                            .Where(bienThe => thuTuMaBienThe.Contains(bienThe.MaBienThe))
                            .ToDictionaryAsync(bienThe => bienThe.MaBienThe);

                        // Tính giá trị hàng trả và hàng đổi; kiểm tra từng sản phẩm thay thế
                        decimal giaTriHangTra = chiTietBan.DonGiaBan * soLuongTra;
                        decimal giaTriHangDoi = 0;
                        foreach ((int maBienThe, int soLuong) dongGop in gop)
                        {
                            if (dongGop.maBienThe == chiTietBan.MaBienThe)
                            {
                                throw new InvalidOperationException("Sản phẩm thay thế phải khác mặt hàng đang trả.");
                            }

                            TblBienThe? bienTheDoi;
                            bool coBienThe = bienTheTheoMa.TryGetValue(dongGop.maBienThe, out bienTheDoi);
                            if (!coBienThe || bienTheDoi == null)
                            {
                                throw new InvalidOperationException("Không tìm thấy sản phẩm thay thế.");
                            }

                            string tenSanPham = bienTheDoi.MaSanPhamNavigation.TenSanPham;
                            if (bienTheDoi.TrangThai.StartsWith("Ng") || bienTheDoi.MaSanPhamNavigation.TrangThai.StartsWith("Ng"))
                            {
                                throw new InvalidOperationException("Sản phẩm thay thế \"" + tenSanPham + "\" không còn kinh doanh.");
                            }
                            if (bienTheDoi.SoLuongTon < dongGop.soLuong)
                            {
                                throw new InvalidOperationException("Sản phẩm thay thế \"" + tenSanPham + "\" chỉ còn " + bienTheDoi.SoLuongTon + " trong kho.");
                            }
                            giaTriHangDoi = giaTriHangDoi + bienTheDoi.GiaBan * dongGop.soLuong;
                        }

                        // Quy tắc: giá trị hàng đổi >= giá trị hàng trả (cửa hàng không hoàn tiền)
                        decimal chenhLech = giaTriHangDoi - giaTriHangTra;
                        if (chenhLech < 0)
                        {
                            throw new InvalidOperationException("Giá trị hàng đổi (" + giaTriHangDoi.ToString("N0") + " ₫) phải lớn hơn hoặc bằng giá trị hàng cũ (" + giaTriHangTra.ToString("N0") + " ₫). Cửa hàng không hoàn tiền.");
                        }

                        // Tạo phiếu đổi trả; số lượng trả chỉ ghi ở dòng đầu để không bị tính nhiều lần
                        TblPhieuDoiTra phieu = new TblPhieuDoiTra
                        {
                            MaHoaDon = maHoaDon,
                            MaTaiKhoan = maTaiKhoan,
                            NgayDoiTra = DateTime.Now,
                            LoaiDoiTra = DoiHang,
                            LyDo = lyDo,
                            TongTienHoan = 0,
                            TrangThai = "DaHoanTat"
                        };
                        bool laDongDau = true;
                        foreach ((int maBienThe, int soLuong) dongGop in gop)
                        {
                            TblBienThe bienTheDoi = bienTheTheoMa[dongGop.maBienThe];
                            int soLuongTraCuaDong = 0;
                            if (laDongDau)
                            {
                                soLuongTraCuaDong = soLuongTra;
                            }

                            TblChiTietDoiTra chiTietDoiTra = new TblChiTietDoiTra
                            {
                                MaChiTietBan = maChiTietBan,
                                MaBienTheTra = bienTheTra.MaBienThe,
                                MaBienTheDoi = dongGop.maBienThe,
                                SoLuongTra = soLuongTraCuaDong,
                                SoLuongDoi = dongGop.soLuong,
                                DonGiaHoan = chiTietBan.DonGiaBan,
                                DonGiaDoi = bienTheDoi.GiaBan
                            };
                            phieu.TblChiTietDoiTras.Add(chiTietDoiTra);
                            laDongDau = false;
                        }
                        db.TblPhieuDoiTras.Add(phieu);
                        await db.SaveChangesAsync();   // có MaPhieuDoiTra để ghi lịch sử kho

                        // Cập nhật kho: nhận lại hàng cũ (+), xuất hàng thay thế (-)
                        await LichSuKhoRepository.GhiAsync(db, bienTheTra.MaBienThe, maTaiKhoan, DoiHang, soLuongTra, bienTheTra.SoLuongTon, phieu.MaPhieuDoiTra, "Nhận lại hàng khi đổi");
                        foreach ((int maBienThe, int soLuong) dongGop in gop)
                        {
                            TblBienThe bienTheDoi = bienTheTheoMa[dongGop.maBienThe];
                            await LichSuKhoRepository.GhiAsync(db, dongGop.maBienThe, maTaiKhoan, DoiHang, -dongGop.soLuong, bienTheDoi.SoLuongTon, phieu.MaPhieuDoiTra, "Xuất hàng khi đổi");
                        }
                        await db.SaveChangesAsync();
                        await giaoDich.CommitAsync();

                        return new KetQuaDoiTraDTO { MaPhieu = phieu.MaPhieuDoiTra, ChenhLech = chenhLech };
                    }
                });
            }
        }
    }
}
