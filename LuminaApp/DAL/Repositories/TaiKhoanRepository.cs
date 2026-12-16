using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Truy cập tài khoản phục vụ đăng nhập (dùng chung một DbContext được truyền vào).
    public class TaiKhoanRepository
    {
        private readonly AppDbContext _context;

        public TaiKhoanRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tài khoản kèm vai trò theo tên đăng nhập; không có thì trả về null.
        public async Task<TblTaiKhoan?> GetByTenDangNhapAsync(string tenDangNhap)
        {
            TblTaiKhoan? taiKhoan = await _context.TblTaiKhoans
                .Include(t => t.MaVaiTroNavigation)
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
            return taiKhoan;
        }

        // Các tài khoản mẫu còn mật khẩu giữ chỗ (chưa thiết lập).
        // giaTriGiuCho: chuỗi giữ chỗ cần tìm trong cột MatKhau.
        public async Task<List<TblTaiKhoan>> GetChuaThietLapMatKhauAsync(string giaTriGiuCho)
        {
            List<TblTaiKhoan> danhSach = await _context.TblTaiKhoans
                .Where(t => t.MatKhau == giaTriGiuCho)
                .ToListAsync();
            return danhSach;
        }

        // Lưu các thay đổi đang chờ xuống cơ sở dữ liệu.
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
