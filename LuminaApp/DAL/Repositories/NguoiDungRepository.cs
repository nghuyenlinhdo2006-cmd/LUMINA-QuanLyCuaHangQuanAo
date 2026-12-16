using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Quản lý tài khoản & vai trò (màn hình Người dùng). Mỗi thao tác dùng DbContext riêng.
    public class NguoiDungRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public NguoiDungRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tạo DbContext mới cho mỗi thao tác.
        private AppDbContext Tao()
        {
            return new AppDbContext(_options);
        }

        // Chuyển entity tài khoản sang DTO (tên vai trò rỗng nếu không có vai trò).
        private static TaiKhoanDTO ToDto(TblTaiKhoan taiKhoan)
        {
            TaiKhoanDTO dto = new TaiKhoanDTO();
            dto.MaTaiKhoan = taiKhoan.MaTaiKhoan;
            dto.MaVaiTro = taiKhoan.MaVaiTro;
            if (taiKhoan.MaVaiTroNavigation != null)
            {
                dto.TenVaiTro = taiKhoan.MaVaiTroNavigation.TenVaiTro;
            }
            else
            {
                dto.TenVaiTro = "";
            }
            dto.TenDangNhap = taiKhoan.TenDangNhap;
            dto.HoTen = taiKhoan.HoTen;
            dto.Email = taiKhoan.Email;
            dto.Sdt = taiKhoan.Sdt;
            dto.TrangThai = taiKhoan.TrangThai;
            return dto;
        }

        // Lấy danh sách vai trò, sắp theo mã vai trò.
        public async Task<List<VaiTroDTO>> GetVaiTroAsync()
        {
            using (AppDbContext db = Tao())
            {
                List<TblVaiTro> dsVaiTro = await db.TblVaiTros.AsNoTracking().OrderBy(vaiTro => vaiTro.MaVaiTro).ToListAsync();

                List<VaiTroDTO> ketQua = new List<VaiTroDTO>();
                foreach (TblVaiTro vaiTro in dsVaiTro)
                {
                    VaiTroDTO dto = new VaiTroDTO();
                    dto.MaVaiTro = vaiTro.MaVaiTro;
                    dto.TenVaiTro = vaiTro.TenVaiTro;
                    ketQua.Add(dto);
                }
                return ketQua;
            }
        }

        // Tìm tài khoản theo từ khóa (tên đăng nhập, họ tên, email, sđt - không phân biệt dấu),
        // vai trò và trạng thái (đều có thể bỏ trống). Kết quả sắp theo mã tài khoản.
        public async Task<List<TaiKhoanDTO>> TimKiemAsync(string? tuKhoa, int? maVaiTro, string? trangThai)
        {
            using (AppDbContext db = Tao())
            {
                IQueryable<TblTaiKhoan> truyVan = db.TblTaiKhoans.AsNoTracking().Include(taiKhoan => taiKhoan.MaVaiTroNavigation);

                // Lọc theo từ khóa: so khớp không phân biệt dấu nên làm trong bộ nhớ, rồi lọc theo danh sách mã
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    string tuKhoaDaCat = tuKhoa.Trim();
                    List<TblTaiKhoan> tatCaTaiKhoan = await db.TblTaiKhoans.AsNoTracking().ToListAsync();

                    List<int> dsMaKhop = new List<int>();
                    foreach (TblTaiKhoan taiKhoan in tatCaTaiKhoan)
                    {
                        bool khop = VanBan.Khop(taiKhoan.TenDangNhap, tuKhoaDaCat)
                            || VanBan.Khop(taiKhoan.HoTen, tuKhoaDaCat)
                            || VanBan.Khop(taiKhoan.Email, tuKhoaDaCat)
                            || VanBan.Khop(taiKhoan.Sdt, tuKhoaDaCat);
                        if (khop)
                        {
                            dsMaKhop.Add(taiKhoan.MaTaiKhoan);
                        }
                    }
                    truyVan = truyVan.Where(taiKhoan => dsMaKhop.Contains(taiKhoan.MaTaiKhoan));
                }

                // Lọc theo vai trò
                if (maVaiTro.HasValue)
                {
                    truyVan = truyVan.Where(taiKhoan => taiKhoan.MaVaiTro == maVaiTro.Value);
                }

                // Lọc theo trạng thái
                if (!string.IsNullOrEmpty(trangThai))
                {
                    truyVan = truyVan.Where(taiKhoan => taiKhoan.TrangThai == trangThai);
                }

                List<TblTaiKhoan> dsTaiKhoan = await truyVan.OrderBy(taiKhoan => taiKhoan.MaTaiKhoan).ToListAsync();

                List<TaiKhoanDTO> ketQua = new List<TaiKhoanDTO>();
                foreach (TblTaiKhoan taiKhoan in dsTaiKhoan)
                {
                    ketQua.Add(ToDto(taiKhoan));
                }
                return ketQua;
            }
        }

        // Lấy một tài khoản theo mã; không có thì trả về null.
        public async Task<TaiKhoanDTO?> GetByIdAsync(int id)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan? taiKhoan = await db.TblTaiKhoans.AsNoTracking()
                    .Include(x => x.MaVaiTroNavigation)
                    .FirstOrDefaultAsync(x => x.MaTaiKhoan == id);

                if (taiKhoan == null)
                {
                    return null;
                }
                return ToDto(taiKhoan);
            }
        }

        // Lấy chuỗi mật khẩu đã băm của tài khoản; không có thì trả về null.
        public async Task<string?> GetMatKhauAsync(int id)
        {
            using (AppDbContext db = Tao())
            {
                string? matKhau = await db.TblTaiKhoans
                    .Where(x => x.MaTaiKhoan == id)
                    .Select(x => x.MatKhau)
                    .FirstOrDefaultAsync();
                return matKhau;
            }
        }

        // Kiểm tra tên đăng nhập đã tồn tại (bỏ qua tài khoản có mã boQua).
        public async Task<bool> TenDangNhapTonTaiAsync(string ten, int? boQua = null)
        {
            using (AppDbContext db = Tao())
            {
                return await db.TblTaiKhoans.AnyAsync(t => t.TenDangNhap == ten && t.MaTaiKhoan != boQua);
            }
        }

        // Kiểm tra email đã tồn tại (bỏ qua tài khoản có mã boQua).
        public async Task<bool> EmailTonTaiAsync(string email, int? boQua = null)
        {
            using (AppDbContext db = Tao())
            {
                return await db.TblTaiKhoans.AnyAsync(t => t.Email == email && t.MaTaiKhoan != boQua);
            }
        }

        // Thêm tài khoản mới với mật khẩu đã băm. Trả về mã tài khoản vừa tạo.
        public async Task<int> ThemAsync(TaiKhoanDTO u, string matKhauDaBam)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan taiKhoan = new TblTaiKhoan();
                taiKhoan.MaVaiTro = u.MaVaiTro;
                taiKhoan.TenDangNhap = u.TenDangNhap;
                taiKhoan.MatKhau = matKhauDaBam;
                taiKhoan.HoTen = u.HoTen;
                taiKhoan.Email = u.Email;
                taiKhoan.Sdt = u.Sdt;
                taiKhoan.TrangThai = u.TrangThai;

                db.TblTaiKhoans.Add(taiKhoan);
                await db.SaveChangesAsync();
                return taiKhoan.MaTaiKhoan;
            }
        }

        // Cập nhật vai trò, họ tên, email, sđt của tài khoản. Không tìm thấy thì báo lỗi.
        public async Task SuaAsync(TaiKhoanDTO u)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan? taiKhoan = await db.TblTaiKhoans.FindAsync(u.MaTaiKhoan);
                if (taiKhoan == null)
                {
                    throw new InvalidOperationException("Không tìm thấy tài khoản.");
                }
                taiKhoan.MaVaiTro = u.MaVaiTro;
                taiKhoan.HoTen = u.HoTen;
                taiKhoan.Email = u.Email;
                taiKhoan.Sdt = u.Sdt;
                await db.SaveChangesAsync();
            }
        }

        // Đặt mật khẩu (đã băm) cho tài khoản. Không tìm thấy thì báo lỗi.
        public async Task DatMatKhauAsync(int id, string matKhauDaBam)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan? taiKhoan = await db.TblTaiKhoans.FindAsync(id);
                if (taiKhoan == null)
                {
                    throw new InvalidOperationException("Không tìm thấy tài khoản.");
                }
                taiKhoan.MatKhau = matKhauDaBam;
                await db.SaveChangesAsync();
            }
        }

        // Đặt trạng thái (hoạt động / ngừng hoạt động) cho tài khoản. Không tìm thấy thì báo lỗi.
        public async Task DatTrangThaiAsync(int id, string trangThai)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan? taiKhoan = await db.TblTaiKhoans.FindAsync(id);
                if (taiKhoan == null)
                {
                    throw new InvalidOperationException("Không tìm thấy tài khoản.");
                }
                taiKhoan.TrangThai = trangThai;
                await db.SaveChangesAsync();
            }
        }

        // Đếm số Admin đang hoạt động (bỏ qua tài khoản có mã boQua).
        public async Task<int> DemAdminHoatDongAsync(int? boQua = null)
        {
            using (AppDbContext db = Tao())
            {
                return await db.TblTaiKhoans.CountAsync(t => t.MaVaiTroNavigation.TenVaiTro == "Admin"
                    && t.TrangThai == "Đang hoạt động" && t.MaTaiKhoan != boQua);
            }
        }

        // Tài khoản đã phát sinh chứng từ thì không xóa cứng (BR04).
        // Trả về true nếu có hóa đơn, phiếu nhập, phiếu đổi trả hoặc lịch sử kho của tài khoản này.
        public async Task<bool> DaPhatSinhGiaoDichAsync(int id)
        {
            using (AppDbContext db = Tao())
            {
                bool coHoaDon = await db.TblHoaDons.AnyAsync(x => x.MaTaiKhoan == id);
                if (coHoaDon)
                {
                    return true;
                }

                bool coPhieuNhap = await db.TblPhieuNhaps.AnyAsync(x => x.MaTaiKhoan == id);
                if (coPhieuNhap)
                {
                    return true;
                }

                bool coPhieuDoiTra = await db.TblPhieuDoiTras.AnyAsync(x => x.MaTaiKhoan == id);
                if (coPhieuDoiTra)
                {
                    return true;
                }

                bool coLichSuKho = await db.TblLichSuKhos.AnyAsync(x => x.MaTaiKhoan == id);
                return coLichSuKho;
            }
        }

        // Xóa cứng tài khoản theo mã (không có thì bỏ qua).
        public async Task XoaAsync(int id)
        {
            using (AppDbContext db = Tao())
            {
                TblTaiKhoan? taiKhoan = await db.TblTaiKhoans.FindAsync(id);
                if (taiKhoan == null)
                {
                    return;
                }
                db.TblTaiKhoans.Remove(taiKhoan);
                await db.SaveChangesAsync();
            }
        }
    }
}
