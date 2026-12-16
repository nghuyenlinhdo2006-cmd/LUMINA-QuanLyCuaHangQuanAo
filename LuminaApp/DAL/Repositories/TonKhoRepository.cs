using LuminaApp.Common;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LuminaApp.DAL.Repositories
{
    public class TonKhoRepository
    {
        public const int DinhMucTon = TongQuanRepository.DinhMucTon;

        private readonly DbContextOptions<AppDbContext> _options;

        public TonKhoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Thống kê tổng hợp tồn kho: số sản phẩm, tổng tồn, số biến thể sắp hết và hết hàng.
        public async Task<TonKhoTongDTO> TongHopAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                // Chỉ tính biến thể còn kinh doanh (trạng thái ngừng đều bắt đầu bằng "Ng")
                IQueryable<TblBienThe> bienTheConBan = db.TblBienThes.Where(bt => !bt.TrangThai.StartsWith("Ng"));

                TonKhoTongDTO ketQua = new TonKhoTongDTO();
                ketQua.SoSanPham = await db.TblSanPhams.CountAsync(sp => !sp.TrangThai.StartsWith("Ng"));

                int? tongTon = await bienTheConBan.SumAsync(bt => (int?)bt.SoLuongTon);
                if (tongTon == null)
                {
                    ketQua.TongTon = 0;
                }
                else
                {
                    ketQua.TongTon = tongTon.Value;
                }

                ketQua.BienTheSapHet = await bienTheConBan.CountAsync(bt => bt.SoLuongTon > 0 && bt.SoLuongTon <= DinhMucTon);
                ketQua.BienTheHetHang = await bienTheConBan.CountAsync(bt => bt.SoLuongTon <= 0);
                return ketQua;
            }
        }

        // Lấy danh sách thương hiệu, màu sắc, kích cỡ để đổ vào các ô lọc.
        public async Task<LocTonKhoDTO> LayBoLocAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                LocTonKhoDTO ketQua = new LocTonKhoDTO();

                List<TblThuongHieu> danhSachThuongHieu = await db.TblThuongHieus.OrderBy(th => th.TenThuongHieu).ToListAsync();
                foreach (TblThuongHieu thuongHieu in danhSachThuongHieu)
                {
                    ketQua.ThuongHieu.Add((thuongHieu.MaThuongHieu, thuongHieu.TenThuongHieu));
                }

                List<TblMauSac> danhSachMauSac = await db.TblMauSacs.OrderBy(mau => mau.TenMauSac).ToListAsync();
                foreach (TblMauSac mauSac in danhSachMauSac)
                {
                    ketQua.MauSac.Add((mauSac.MaMauSac, mauSac.TenMauSac));
                }

                List<TblKichCo> danhSachKichCo = await db.TblKichCos.OrderBy(co => co.MaKichCo).ToListAsync();
                foreach (TblKichCo kichCo in danhSachKichCo)
                {
                    ketQua.KichCo.Add((kichCo.MaKichCo, kichCo.TenKichCo));
                }

                return ketQua;
            }
        }

        // Tìm tồn kho theo từ khóa (tên hoặc mã sản phẩm, không phân biệt dấu), thương hiệu, màu, cỡ, trạng thái.
        // trangThai: 0 = hết hàng, 1 = sắp hết, 2 = đủ hàng, null = tất cả. Tối đa 1000 dòng.
        public async Task<List<DongTonKhoDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, int? maMau, int? maCo, int? trangThai = null)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblBienThe> truyVan = db.TblBienThes.Where(bt => !bt.TrangThai.StartsWith("Ng"));

                string tuKhoaDaCat = (tuKhoa ?? "").Trim();
                if (tuKhoaDaCat.Length > 0)
                {
                    // Nếu từ khóa có chữ số thì thử hiểu là mã sản phẩm (tối đa 8 chữ số để không tràn int)
                    string chuSo = "";
                    foreach (char kyTu in tuKhoaDaCat)
                    {
                        if (char.IsDigit(kyTu))
                        {
                            chuSo = chuSo + kyTu;
                        }
                    }
                    int maSanPhamTimDuoc = -1;
                    if (chuSo.Length > 0 && chuSo.Length < 9)
                    {
                        maSanPhamTimDuoc = int.Parse(chuSo);
                    }

                    // Tìm tên không phân biệt dấu nên so khớp trong bộ nhớ
                    var tatCaSanPham = await db.TblSanPhams
                        .Select(sp => new { sp.MaSanPham, sp.TenSanPham })
                        .ToListAsync();
                    List<int> danhSachMaSanPham = new List<int>();
                    foreach (var sanPham in tatCaSanPham)
                    {
                        if (VanBan.Khop(sanPham.TenSanPham, tuKhoaDaCat))
                        {
                            danhSachMaSanPham.Add(sanPham.MaSanPham);
                        }
                    }

                    truyVan = truyVan.Where(bt => danhSachMaSanPham.Contains(bt.MaSanPham) || bt.MaSanPham == maSanPhamTimDuoc);
                }

                if (maThuongHieu != null)
                {
                    truyVan = truyVan.Where(bt => bt.MaSanPhamNavigation.MaThuongHieu == maThuongHieu);
                }
                if (maMau != null)
                {
                    truyVan = truyVan.Where(bt => bt.MaMauSac == maMau);
                }
                if (maCo != null)
                {
                    truyVan = truyVan.Where(bt => bt.MaKichCo == maCo);
                }

                if (trangThai == 0)
                {
                    truyVan = truyVan.Where(bt => bt.SoLuongTon <= 0);
                }
                else if (trangThai == 1)
                {
                    truyVan = truyVan.Where(bt => bt.SoLuongTon > 0 && bt.SoLuongTon <= DinhMucTon);
                }
                else if (trangThai == 2)
                {
                    truyVan = truyVan.Where(bt => bt.SoLuongTon > DinhMucTon);
                }

                IOrderedQueryable<TblBienThe> daSapXep = truyVan
                    .OrderBy(bt => bt.MaSanPham)
                    .ThenBy(bt => bt.MaMauSac)
                    .ThenBy(bt => bt.MaKichCo);

                List<DongTonKhoDTO> ketQua = await daSapXep
                    .Take(1000)
                    .Select(bt => new DongTonKhoDTO
                    {
                        MaBienThe = bt.MaBienThe,
                        MaSanPham = bt.MaSanPham,
                        TenSanPham = bt.MaSanPhamNavigation.TenSanPham,
                        MauSac = bt.MaMauSacNavigation.TenMauSac,
                        KichCo = bt.MaKichCoNavigation.TenKichCo,
                        SoLuongTon = bt.SoLuongTon
                    })
                    .ToListAsync();
                return ketQua;
            }
        }

        // Kiểm kê: đặt tồn bằng số đếm thực tế; chênh lệch được ghi vào lịch sử kho (loại DieuChinh) trong 1 transaction.
        // Trả về chênh lệch (thực tế - hệ thống).
        public async Task<int> KiemKeAsync(int maBienThe, int soThucTe, int maTaiKhoan, string? ghiChu)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IExecutionStrategy strategy = db.Database.CreateExecutionStrategy();
                int chenhLech = await strategy.ExecuteAsync(() => KiemKeTrongGiaoDichAsync(db, maBienThe, soThucTe, maTaiKhoan, ghiChu));
                return chenhLech;
            }
        }

        // Các bước kiểm kê (chạy trong execution strategy). Trả về chênh lệch.
        private static async Task<int> KiemKeTrongGiaoDichAsync(AppDbContext db, int maBienThe, int soThucTe, int maTaiKhoan, string? ghiChu)
        {
            db.ChangeTracker.Clear();
            using (IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
            {
                // Khóa dòng biến thể và đọc tồn thực tế trong DB
                List<int> danhSachTon = await db.Database.SqlQuery<int>(
                    $"SELECT SoLuongTon AS Value FROM dbo.tblBienThe WITH (UPDLOCK, ROWLOCK) WHERE MaBienThe = {maBienThe}").ToListAsync();
                if (danhSachTon.Count == 0)
                {
                    throw new InvalidOperationException("Không tìm thấy biến thể.");
                }

                int tonHeThong = danhSachTon[0];
                int chenhLech = soThucTe - tonHeThong;

                // Có chênh lệch thì ghi lịch sử kho (hàm Ghi sẽ điều chỉnh tồn)
                if (chenhLech != 0)
                {
                    string noiDung = "Kiểm kê: hệ thống " + tonHeThong + ", thực tế " + soThucTe;
                    if (!string.IsNullOrWhiteSpace(ghiChu))
                    {
                        noiDung = noiDung + " - " + ghiChu;
                    }
                    await LichSuKhoRepository.GhiAsync(db, maBienThe, maTaiKhoan, "DieuChinh", chenhLech, 0, null, noiDung);
                }

                await giaoDich.CommitAsync();
                return chenhLech;
            }
        }

        // Lấy 50 giao dịch kho gần nhất của một biến thể.
        public async Task<List<LichSuTonDTO>> LichSuAsync(int maBienThe)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblLichSuKho> truyVan = db.TblLichSuKhos.Where(ls => ls.MaBienThe == maBienThe);
                IOrderedQueryable<TblLichSuKho> daSapXep = truyVan
                    .OrderByDescending(ls => ls.NgayGiaoDich)
                    .ThenByDescending(ls => ls.MaLichSuKho);

                List<LichSuTonDTO> ketQua = await daSapXep
                    .Take(50)
                    .Select(ls => new LichSuTonDTO
                    {
                        Ngay = ls.NgayGiaoDich,
                        LoaiGiaoDich = ls.LoaiGiaoDich,
                        MaChungTu = ls.MaChungTu,
                        SoLuongThayDoi = ls.SoLuongThayDoi,
                        SoLuongSau = ls.SoLuongSau
                    })
                    .ToListAsync();
                return ketQua;
            }
        }
    }
}
