using LuminaApp.Common;
using LuminaApp.DAL.Entities;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Kết quả của một lần đăng nhập: thành công kèm tài khoản, hoặc thất bại kèm thông báo.
    public class KetQuaDangNhap
    {
        public bool ThanhCong { get; private set; }
        public string ThongBao { get; private set; } = "";
        public TaiKhoanDTO? TaiKhoan { get; private set; }

        // Tạo kết quả đăng nhập thành công.
        public static KetQuaDangNhap Ok(TaiKhoanDTO tk)
        {
            return new KetQuaDangNhap { ThanhCong = true, TaiKhoan = tk };
        }

        // Tạo kết quả đăng nhập thất bại với thông báo lỗi.
        public static KetQuaDangNhap That(string thongBao)
        {
            return new KetQuaDangNhap { ThanhCong = false, ThongBao = thongBao };
        }
    }

    public class AuthService
    {
        // Mật khẩu tạm cho các tài khoản mẫu trong LuminaData.sql.
        // Mọi người phải đổi sau khi đăng nhập lần đầu.
        public const string MatKhauMacDinh = "Lumina@123";

        private const string TrangThaiHoatDong = "Đang hoạt động";

        private readonly TaiKhoanRepository _taiKhoanRepository;

        public AuthService(TaiKhoanRepository taiKhoanRepository)
        {
            _taiKhoanRepository = taiKhoanRepository;
        }

        // Gọi 1 lần khi khởi động: tài khoản mẫu còn mật khẩu giữ chỗ
        // sẽ được gán mật khẩu mặc định (đã băm).
        public async Task ThietLapMatKhauMacDinhAsync()
        {
            List<TblTaiKhoan> danhSach = await _taiKhoanRepository
                .GetChuaThietLapMatKhauAsync(MatKhauHelper.MatKhauChuaThietLap);

            if (danhSach.Count == 0)
            {
                return;
            }

            foreach (TblTaiKhoan taiKhoan in danhSach)
            {
                taiKhoan.MatKhau = MatKhauHelper.BamMatKhau(MatKhauMacDinh);
            }

            await _taiKhoanRepository.SaveChangesAsync();
        }

        // Đăng nhập: kiểm tra tên đăng nhập, mật khẩu, trạng thái và vai trò của tài khoản.
        // Trả về KetQuaDangNhap (thành công kèm TaiKhoanDTO, hoặc thất bại kèm thông báo).
        public async Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            const string sai = "Sai tên đăng nhập hoặc mật khẩu.";

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                return KetQuaDangNhap.That(sai);
            }

            TblTaiKhoan? taiKhoan = await _taiKhoanRepository.GetByTenDangNhapAsync(tenDangNhap.Trim());

            // Không tiết lộ là sai tên hay sai mật khẩu
            if (taiKhoan == null)
            {
                return KetQuaDangNhap.That(sai);
            }
            if (!MatKhauHelper.KiemTra(matKhau, taiKhoan.MatKhau))
            {
                return KetQuaDangNhap.That(sai);
            }

            // Tài khoản phải đang hoạt động (so sánh sau khi chuẩn hóa chuỗi)
            string trangThaiHienTai = PhanQuyen.ChuanHoa(taiKhoan.TrangThai);
            string trangThaiYeuCau = PhanQuyen.ChuanHoa(TrangThaiHoatDong);
            if (trangThaiHienTai != trangThaiYeuCau)
            {
                return KetQuaDangNhap.That("Tài khoản đang bị khóa hoặc ngừng hoạt động.");
            }

            // Vai trò phải có trong bảng phân quyền
            string tenVaiTro = taiKhoan.MaVaiTroNavigation.TenVaiTro;
            if (!PhanQuyen.VaiTroHopLe(tenVaiTro))
            {
                return KetQuaDangNhap.That("Vai trò của tài khoản chưa được phân quyền trong hệ thống.");
            }

            TaiKhoanDTO dto = new TaiKhoanDTO();
            dto.MaTaiKhoan = taiKhoan.MaTaiKhoan;
            dto.TenDangNhap = taiKhoan.TenDangNhap;
            dto.HoTen = taiKhoan.HoTen;
            dto.MaVaiTro = taiKhoan.MaVaiTro;
            dto.TenVaiTro = tenVaiTro;
            return KetQuaDangNhap.Ok(dto);
        }
    }
}
