using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LuminaApp.DAL.Repositories
{
    public class NhapKhoRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public NhapKhoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Lấy danh sách nhà cung cấp còn hoạt động, sắp xếp theo tên.
        public async Task<List<NccNhapDTO>> LayNhaCungCapAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblNhaCungCap> truyVan = db.TblNhaCungCaps;
                // Trạng thái ngừng đều bắt đầu bằng "Ng"
                truyVan = truyVan.Where(ncc => !ncc.TrangThai.StartsWith("Ng"));
                truyVan = truyVan.OrderBy(ncc => ncc.TenNhaCungCap);

                List<NccNhapDTO> ketQua = await truyVan
                    .Select(ncc => new NccNhapDTO
                    {
                        Ma = ncc.MaNhaCungCap,
                        Ten = ncc.TenNhaCungCap,
                        Sdt = ncc.Sdt,
                        Email = ncc.Email,
                        DiaChi = ncc.DiaChi
                    })
                    .ToListAsync();
                return ketQua;
            }
        }

        // Lấy sản phẩm còn bán và có biến thể còn bán.
        // maNcc: nếu có thì chỉ lấy sản phẩm có thương hiệu thuộc NCC đó hoặc thương hiệu chưa gắn NCC nào.
        public async Task<List<LuaChonDTO>> LaySanPhamAsync(int? maNcc = null)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblSanPham> truyVan = db.TblSanPhams;
                truyVan = truyVan.Where(sp => !sp.TrangThai.StartsWith("Ng"));
                truyVan = truyVan.Where(sp => sp.TblBienThes.Any(bt => !bt.TrangThai.StartsWith("Ng")));

                // Thương hiệu thuộc NCC nào thì chỉ nhập được từ NCC đó
                if (maNcc != null)
                {
                    truyVan = truyVan.Where(sp => sp.MaThuongHieuNavigation.MaNhaCungCap == null
                        || sp.MaThuongHieuNavigation.MaNhaCungCap == maNcc);
                }

                truyVan = truyVan.OrderBy(sp => sp.TenSanPham);

                List<LuaChonDTO> ketQua = await truyVan
                    .Select(sp => new LuaChonDTO { Ma = sp.MaSanPham, Ten = sp.TenSanPham })
                    .ToListAsync();
                return ketQua;
            }
        }

        // Lấy các biến thể còn bán của một sản phẩm (màu, cỡ, giá nhập, tồn).
        public async Task<List<BienTheNhapDTO>> LayBienTheAsync(int maSanPham)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblBienThe> truyVan = db.TblBienThes;
                truyVan = truyVan.Where(bt => bt.MaSanPham == maSanPham);
                truyVan = truyVan.Where(bt => !bt.TrangThai.StartsWith("Ng"));
                IOrderedQueryable<TblBienThe> daSapXep = truyVan.OrderBy(bt => bt.MaMauSac).ThenBy(bt => bt.MaKichCo);

                List<BienTheNhapDTO> ketQua = await daSapXep
                    .Select(bt => new BienTheNhapDTO
                    {
                        MaBienThe = bt.MaBienThe,
                        GiaNhap = bt.GiaNhap,
                        SoLuongTon = bt.SoLuongTon,
                        MauSac = bt.MaMauSacNavigation.TenMauSac,
                        KichCo = bt.MaKichCoNavigation.TenKichCo
                    })
                    .ToListAsync();
                return ketQua;
            }
        }

        // Mã phiếu nhập dự kiến tiếp theo (mã lớn nhất hiện có + 1).
        public async Task<int> MaDuKienAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                int? maLonNhat = await db.TblPhieuNhaps.MaxAsync(phieu => (int?)phieu.MaPhieuNhap);
                if (maLonNhat == null)
                {
                    return 1;
                }
                return maLonNhat.Value + 1;
            }
        }

        // Lấy danh sách phiếu nhập, mới nhất trước.
        public async Task<List<PhieuNhapDTO>> LayDanhSachAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IOrderedQueryable<TblPhieuNhap> truyVan = db.TblPhieuNhaps
                    .OrderByDescending(phieu => phieu.NgayNhap)
                    .ThenByDescending(phieu => phieu.MaPhieuNhap);

                List<PhieuNhapDTO> ketQua = await truyVan
                    .Select(phieu => new PhieuNhapDTO
                    {
                        MaPhieuNhap = phieu.MaPhieuNhap,
                        NhaCungCap = phieu.MaNhaCungCapNavigation.TenNhaCungCap,
                        NgayNhap = phieu.NgayNhap,
                        TongTien = phieu.TongTien,
                        TrangThai = phieu.TrangThai,
                        SoDong = phieu.TblChiTietPhieuNhaps.Count
                    })
                    .ToListAsync();
                return ketQua;
            }
        }

        // Tạo phiếu nhập trong một transaction.
        // xacNhan = true: nhập kho ngay (cộng tồn + ghi lịch sử kho); false: lưu nháp (ChoXacNhan).
        // Trả về mã phiếu vừa tạo.
        public async Task<int> LuuAsync(int maTaiKhoan, int maNcc, DateTime ngay, List<DongNhapDTO> dong, bool xacNhan, string? ghiChu = null)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IExecutionStrategy strategy = db.Database.CreateExecutionStrategy();
                int maPhieu = await strategy.ExecuteAsync(() => LuuTrongGiaoDichAsync(db, maTaiKhoan, maNcc, ngay, dong, xacNhan, ghiChu));
                return maPhieu;
            }
        }

        // Các bước lưu phiếu (chạy trong execution strategy để tự thử lại khi lỗi tạm thời).
        private static async Task<int> LuuTrongGiaoDichAsync(AppDbContext db, int maTaiKhoan, int maNcc, DateTime ngay,
            List<DongNhapDTO> dong, bool xacNhan, string? ghiChu)
        {
            db.ChangeTracker.Clear();
            using (IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
            {
                TblNhaCungCap? nhaCungCap = await db.TblNhaCungCaps.FirstOrDefaultAsync(ncc => ncc.MaNhaCungCap == maNcc);
                if (nhaCungCap == null)
                {
                    throw new InvalidOperationException("Không tìm thấy nhà cung cấp.");
                }
                if (nhaCungCap.TrangThai.StartsWith("Ng"))
                {
                    throw new InvalidOperationException("Nhà cung cấp này đã ngừng hoạt động.");
                }

                // Quy tắc: thương hiệu thuộc NCC nào thì chỉ nhập từ NCC đó
                List<int> danhSachMaBienThe = dong.Select(dongNhap => dongNhap.MaBienThe).Distinct().ToList();
                IQueryable<TblBienThe> bienTheSaiNcc = db.TblBienThes.Where(bt => danhSachMaBienThe.Contains(bt.MaBienThe));
                bienTheSaiNcc = bienTheSaiNcc.Where(bt => bt.MaSanPhamNavigation.MaThuongHieuNavigation.MaNhaCungCap != null);
                bienTheSaiNcc = bienTheSaiNcc.Where(bt => bt.MaSanPhamNavigation.MaThuongHieuNavigation.MaNhaCungCap != maNcc);
                string? tenSanPhamSaiNcc = await bienTheSaiNcc
                    .Select(bt => bt.MaSanPhamNavigation.TenSanPham)
                    .FirstOrDefaultAsync();
                if (tenSanPhamSaiNcc != null)
                {
                    throw new InvalidOperationException("Sản phẩm \"" + tenSanPhamSaiNcc + "\" thuộc thương hiệu của nhà cung cấp khác, không nhập từ " + nhaCungCap.TenNhaCungCap + " được.");
                }

                // Tạo phiếu ở trạng thái chờ xác nhận
                string? ghiChuLuu = null;
                if (!string.IsNullOrWhiteSpace(ghiChu))
                {
                    ghiChuLuu = ghiChu.Trim();
                }

                TblPhieuNhap phieu = new TblPhieuNhap();
                phieu.MaNhaCungCap = maNcc;
                phieu.MaTaiKhoan = maTaiKhoan;
                phieu.NgayNhap = ngay;
                phieu.TrangThai = "ChoXacNhan";
                phieu.TongTien = dong.Sum(dongNhap => dongNhap.ThanhTien);
                phieu.GhiChu = ghiChuLuu;

                foreach (DongNhapDTO dongNhap in dong)
                {
                    TblChiTietPhieuNhap chiTiet = new TblChiTietPhieuNhap();
                    chiTiet.MaBienThe = dongNhap.MaBienThe;
                    chiTiet.SoLuongNhap = dongNhap.SoLuong;
                    chiTiet.DonGiaNhap = dongNhap.DonGia;
                    phieu.TblChiTietPhieuNhaps.Add(chiTiet);
                }

                db.TblPhieuNhaps.Add(phieu);
                await db.SaveChangesAsync();

                // Nhập kho ngay nếu người dùng chọn xác nhận
                if (xacNhan)
                {
                    await NhapKhoAsync(db, phieu, maTaiKhoan);
                }

                await giaoDich.CommitAsync();
                return phieu.MaPhieuNhap;
            }
        }

        // Xác nhận phiếu đang chờ: nhập kho cho phiếu đó trong một transaction.
        // maTaiKhoan: người xác nhận; maPhieu: phiếu cần xác nhận.
        public async Task XacNhanPhieuAsync(int maTaiKhoan, int maPhieu)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IExecutionStrategy strategy = db.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(() => XacNhanTrongGiaoDichAsync(db, maTaiKhoan, maPhieu));
            }
        }

        // Các bước xác nhận phiếu (chạy trong execution strategy).
        private static async Task XacNhanTrongGiaoDichAsync(AppDbContext db, int maTaiKhoan, int maPhieu)
        {
            db.ChangeTracker.Clear();
            using (IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
            {
                TblPhieuNhap? phieu = await db.TblPhieuNhaps.FirstOrDefaultAsync(p => p.MaPhieuNhap == maPhieu);
                if (phieu == null)
                {
                    throw new InvalidOperationException("Không tìm thấy phiếu nhập.");
                }
                if (phieu.TrangThai != "ChoXacNhan")
                {
                    throw new InvalidOperationException("Chỉ phiếu đang chờ xác nhận mới nhập kho được.");
                }

                await NhapKhoAsync(db, phieu, maTaiKhoan);
                await giaoDich.CommitAsync();
            }
        }

        // Nhập kho cho một phiếu (chạy trong giao dịch của nơi gọi):
        // cộng tồn + ghi lịch sử kho, cập nhật giá nhập gần nhất, đổi trạng thái phiếu thành DaNhapKho.
        private static async Task NhapKhoAsync(AppDbContext db, TblPhieuNhap phieu, int maTaiKhoan)
        {
            List<TblChiTietPhieuNhap> danhSachChiTiet = await db.TblChiTietPhieuNhaps
                .Where(chiTiet => chiTiet.MaPhieuNhap == phieu.MaPhieuNhap)
                .ToListAsync();

            foreach (TblChiTietPhieuNhap chiTiet in danhSachChiTiet)
            {
                TblBienThe bienThe = await db.TblBienThes.FirstAsync(bt => bt.MaBienThe == chiTiet.MaBienThe);

                // Ghi lịch sử kho (hàm này cũng cộng SoLuongTon trong DB)
                await LichSuKhoRepository.GhiAsync(db, bienThe.MaBienThe, maTaiKhoan, "NhapHang",
                    chiTiet.SoLuongNhap, bienThe.SoLuongTon, phieu.MaPhieuNhap, "Nhập kho theo phiếu nhập");

                // Cập nhật giá nhập gần nhất
                bienThe.GiaNhap = chiTiet.DonGiaNhap;
            }

            phieu.TrangThai = "DaNhapKho";
            await db.SaveChangesAsync();
        }
    }
}
