using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Truy cập dữ liệu danh mục: thương hiệu, màu sắc, kích cỡ.
    public class DanhMucRepository
    {
        public const string HoatDong = "HoatDong";
        public const string Ngung = "NgungHoatDong";

        private readonly DbContextOptions<AppDbContext> _options;

        public DanhMucRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Liệt kê danh mục theo loại, lọc theo từ khóa (không phân biệt dấu), sắp xếp theo mã.
        // loai: loại danh mục; tuKhoa: từ khóa tìm theo tên hoặc mã hiển thị (có thể rỗng).
        // Trả về: danh sách DanhMucDTO kèm số sản phẩm đang dùng.
        public async Task<List<DanhMucDTO>> LietKeAsync(LoaiDanhMuc loai, string? tuKhoa)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                string tuKhoaDaCat = "";
                if (tuKhoa != null)
                {
                    tuKhoaDaCat = tuKhoa.Trim();
                }

                // Bước 1: lấy danh sách theo loại (đếm số sản phẩm ngay trong câu truy vấn)
                List<DanhMucDTO> danhSach;
                if (loai == LoaiDanhMuc.ThuongHieu)
                {
                    IQueryable<DanhMucDTO> truyVan = db.TblThuongHieus.Select(thuongHieu => new DanhMucDTO
                    {
                        Ma = thuongHieu.MaThuongHieu,
                        Ten = thuongHieu.TenThuongHieu,
                        HoatDong = !thuongHieu.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblSanPhams.Count(sanPham => sanPham.MaThuongHieu == thuongHieu.MaThuongHieu),
                        MaNhaCungCap = thuongHieu.MaNhaCungCap,
                        TenNhaCungCap = thuongHieu.MaNhaCungCapNavigation != null ? thuongHieu.MaNhaCungCapNavigation.TenNhaCungCap : ""
                    });
                    danhSach = await truyVan.ToListAsync();
                }
                else if (loai == LoaiDanhMuc.MauSac)
                {
                    IQueryable<DanhMucDTO> truyVan = db.TblMauSacs.Select(mauSac => new DanhMucDTO
                    {
                        Ma = mauSac.MaMauSac,
                        Ten = mauSac.TenMauSac,
                        HoatDong = !mauSac.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblBienThes.Where(bienThe => bienThe.MaMauSac == mauSac.MaMauSac).Select(bienThe => bienThe.MaSanPham).Distinct().Count()
                    });
                    danhSach = await truyVan.ToListAsync();
                }
                else
                {
                    IQueryable<DanhMucDTO> truyVan = db.TblKichCos.Select(kichCo => new DanhMucDTO
                    {
                        Ma = kichCo.MaKichCo,
                        Ten = kichCo.TenKichCo,
                        HoatDong = !kichCo.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblBienThes.Where(bienThe => bienThe.MaKichCo == kichCo.MaKichCo).Select(bienThe => bienThe.MaSanPham).Distinct().Count()
                    });
                    danhSach = await truyVan.ToListAsync();
                }

                // Bước 2: lọc theo từ khóa (so khớp không phân biệt dấu, thực hiện trong bộ nhớ)
                if (tuKhoaDaCat.Length > 0)
                {
                    List<DanhMucDTO> ketQuaLoc = new List<DanhMucDTO>();
                    foreach (DanhMucDTO danhMuc in danhSach)
                    {
                        bool khopTen = VanBan.Khop(danhMuc.Ten, tuKhoaDaCat);
                        bool khopMa = VanBan.Khop(MaHienThi(loai, danhMuc.Ma), tuKhoaDaCat);
                        if (khopTen || khopMa)
                        {
                            ketQuaLoc.Add(danhMuc);
                        }
                    }
                    danhSach = ketQuaLoc;
                }

                // Bước 3: sắp xếp theo mã
                List<DanhMucDTO> ketQua = danhSach.OrderBy(danhMuc => danhMuc.Ma).ToList();
                return ketQua;
            }
        }

        // Lấy các nhà cung cấp đang hoạt động (sắp theo tên) để chọn cho thương hiệu.
        public async Task<List<LuaChonDTO>> LayNhaCungCapAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblNhaCungCap> truyVan = db.TblNhaCungCaps.Where(nhaCungCap => !nhaCungCap.TrangThai.StartsWith("Ng"));
                List<TblNhaCungCap> dsNhaCungCap = await truyVan.OrderBy(nhaCungCap => nhaCungCap.TenNhaCungCap).ToListAsync();

                List<LuaChonDTO> ketQua = new List<LuaChonDTO>();
                foreach (TblNhaCungCap nhaCungCap in dsNhaCungCap)
                {
                    LuaChonDTO luaChon = new LuaChonDTO();
                    luaChon.Ma = nhaCungCap.MaNhaCungCap;
                    luaChon.Ten = nhaCungCap.TenNhaCungCap;
                    ketQua.Add(luaChon);
                }
                return ketQua;
            }
        }

        // Tạo mã hiển thị: TH-001 (thương hiệu), MS-001 (màu sắc), KC-001 (kích cỡ).
        public static string MaHienThi(LoaiDanhMuc loai, int ma)
        {
            string tienTo;
            if (loai == LoaiDanhMuc.ThuongHieu)
            {
                tienTo = "TH-";
            }
            else if (loai == LoaiDanhMuc.MauSac)
            {
                tienTo = "MS-";
            }
            else
            {
                tienTo = "KC-";
            }
            return tienTo + ma.ToString("D3");
        }

        // Kiểm tra tên đã tồn tại chưa (bỏ qua bản ghi có mã boQuaMa khi sửa).
        public async Task<bool> TrungTenAsync(LoaiDanhMuc loai, string ten, int? boQuaMa)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                bool trung;
                if (loai == LoaiDanhMuc.ThuongHieu)
                {
                    trung = await db.TblThuongHieus.AnyAsync(x => x.TenThuongHieu == ten && x.MaThuongHieu != boQuaMa);
                }
                else if (loai == LoaiDanhMuc.MauSac)
                {
                    trung = await db.TblMauSacs.AnyAsync(x => x.TenMauSac == ten && x.MaMauSac != boQuaMa);
                }
                else
                {
                    trung = await db.TblKichCos.AnyAsync(x => x.TenKichCo == ten && x.MaKichCo != boQuaMa);
                }
                return trung;
            }
        }

        // Thêm mới một danh mục với trạng thái hoạt động. maNcc chỉ dùng cho thương hiệu.
        public async Task ThemAsync(LoaiDanhMuc loai, string ten, int? maNcc = null)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                if (loai == LoaiDanhMuc.ThuongHieu)
                {
                    TblThuongHieu thuongHieu = new TblThuongHieu();
                    thuongHieu.TenThuongHieu = ten;
                    thuongHieu.MaNhaCungCap = maNcc;
                    thuongHieu.TrangThai = HoatDong;
                    db.TblThuongHieus.Add(thuongHieu);
                }
                else if (loai == LoaiDanhMuc.MauSac)
                {
                    TblMauSac mauSac = new TblMauSac();
                    mauSac.TenMauSac = ten;
                    mauSac.TrangThai = HoatDong;
                    db.TblMauSacs.Add(mauSac);
                }
                else
                {
                    TblKichCo kichCo = new TblKichCo();
                    kichCo.TenKichCo = ten;
                    kichCo.TrangThai = HoatDong;
                    db.TblKichCos.Add(kichCo);
                }
                await db.SaveChangesAsync();
            }
        }

        // Sửa tên (và nhà cung cấp nếu là thương hiệu). Không tìm thấy thì báo lỗi.
        public async Task SuaAsync(LoaiDanhMuc loai, int ma, string ten, int? maNcc = null)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                if (loai == LoaiDanhMuc.ThuongHieu)
                {
                    TblThuongHieu? thuongHieu = await db.TblThuongHieus.FindAsync(ma);
                    if (thuongHieu == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy thương hiệu.");
                    }
                    thuongHieu.TenThuongHieu = ten;
                    thuongHieu.MaNhaCungCap = maNcc;
                }
                else if (loai == LoaiDanhMuc.MauSac)
                {
                    TblMauSac? mauSac = await db.TblMauSacs.FindAsync(ma);
                    if (mauSac == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy màu sắc.");
                    }
                    mauSac.TenMauSac = ten;
                }
                else
                {
                    TblKichCo? kichCo = await db.TblKichCos.FindAsync(ma);
                    if (kichCo == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy kích cỡ.");
                    }
                    kichCo.TenKichCo = ten;
                }
                await db.SaveChangesAsync();
            }
        }

        // Đổi trạng thái hoạt động / ngừng hoạt động của danh mục theo mã.
        public async Task DoiTrangThaiAsync(LoaiDanhMuc loai, int ma, bool hoatDong)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                string trangThaiMoi;
                if (hoatDong)
                {
                    trangThaiMoi = HoatDong;
                }
                else
                {
                    trangThaiMoi = Ngung;
                }

                if (loai == LoaiDanhMuc.ThuongHieu)
                {
                    TblThuongHieu? thuongHieu = await db.TblThuongHieus.FindAsync(ma);
                    if (thuongHieu == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy thương hiệu.");
                    }
                    thuongHieu.TrangThai = trangThaiMoi;
                }
                else if (loai == LoaiDanhMuc.KichCo)
                {
                    TblKichCo? kichCo = await db.TblKichCos.FindAsync(ma);
                    if (kichCo == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy kích cỡ.");
                    }
                    kichCo.TrangThai = trangThaiMoi;
                }
                else
                {
                    // Các loại còn lại xử lý như màu sắc (giống hành vi cũ)
                    TblMauSac? mauSac = await db.TblMauSacs.FindAsync(ma);
                    if (mauSac == null)
                    {
                        throw new InvalidOperationException("Không tìm thấy màu sắc.");
                    }
                    mauSac.TrangThai = trangThaiMoi;
                }
                await db.SaveChangesAsync();
            }
        }
    }
}
