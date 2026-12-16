using System.Text.RegularExpressions;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Nghiệp vụ người dùng. Lỗi nghiệp vụ -> InvalidOperationException (thông báo hiển thị được),
    // thiếu quyền -> UnauthorizedAccessException.
    public class NguoiDungService
    {
        public const string HoatDong = "Đang hoạt động";
        public const string Khoa = "Ngừng hoạt động";

        private readonly NguoiDungRepository _repo;

        public NguoiDungService(NguoiDungRepository repo)
        {
            _repo = repo;
        }

        // Lấy danh sách vai trò (không yêu cầu quyền đặc biệt).
        public Task<List<VaiTroDTO>> GetVaiTroAsync()
        {
            return _repo.GetVaiTroAsync();
        }

        // Tìm kiếm tài khoản theo từ khóa, vai trò, trạng thái. Cần quyền quản lý tài khoản.
        public Task<List<TaiKhoanDTO>> TimKiemAsync(string? tuKhoa, int? maVaiTro, string? trangThai)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            return _repo.TimKiemAsync(tuKhoa, maVaiTro, trangThai);
        }

        // Mật khẩu phải có ít nhất 6 ký tự.
        public static void KiemTraMatKhau(string matKhau)
        {
            if (matKhau == null || matKhau.Length < 6)
            {
                throw new InvalidOperationException("Mật khẩu phải có ít nhất 6 ký tự.");
            }
        }

        // Kiểm tra thông tin tài khoản: họ tên, vai trò, sđt, email (định dạng và trùng).
        // boQua: mã tài khoản đang sửa (null khi thêm mới) để bỏ qua khi kiểm tra trùng email.
        private async Task KiemTraAsync(TaiKhoanDTO u, int? boQua)
        {
            if (string.IsNullOrWhiteSpace(u.HoTen))
            {
                throw new InvalidOperationException("Họ tên không được để trống.");
            }

            if (u.MaVaiTro <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn vai trò.");
            }

            // Số điện thoại (nếu có): bắt đầu bằng 0, tổng 10-11 số
            if (!string.IsNullOrWhiteSpace(u.Sdt))
            {
                bool sdtHopLe = Regex.IsMatch(u.Sdt.Trim(), @"^0\d{9,10}$");
                if (!sdtHopLe)
                {
                    throw new InvalidOperationException("Số điện thoại không hợp lệ (10-11 số, bắt đầu bằng 0).");
                }
            }

            // Email (nếu có): đúng định dạng và chưa dùng cho tài khoản khác
            if (!string.IsNullOrWhiteSpace(u.Email))
            {
                string emailDaCat = u.Email.Trim();
                bool emailHopLe = Regex.IsMatch(emailDaCat, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailHopLe)
                {
                    throw new InvalidOperationException("Email không hợp lệ.");
                }

                bool emailDaTonTai = await _repo.EmailTonTaiAsync(emailDaCat, boQua);
                if (emailDaTonTai)
                {
                    throw new InvalidOperationException("Email đã được dùng cho tài khoản khác.");
                }
            }
        }

        // Cắt khoảng trắng; email / sđt rỗng thì chuyển thành null.
        private static void ChuanHoa(TaiKhoanDTO u)
        {
            u.HoTen = u.HoTen.Trim();

            if (string.IsNullOrWhiteSpace(u.Email))
            {
                u.Email = null;
            }
            else
            {
                u.Email = u.Email.Trim();
            }

            if (string.IsNullOrWhiteSpace(u.Sdt))
            {
                u.Sdt = null;
            }
            else
            {
                u.Sdt = u.Sdt.Trim();
            }
        }

        // Thêm tài khoản mới (mật khẩu được băm trước khi lưu). Trả về mã tài khoản mới.
        public async Task<int> ThemAsync(TaiKhoanDTO u, string matKhau)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);

            string tenDangNhap = "";
            if (u.TenDangNhap != null)
            {
                tenDangNhap = u.TenDangNhap.Trim();
            }
            u.TenDangNhap = tenDangNhap;

            bool tenHopLe = Regex.IsMatch(u.TenDangNhap, @"^[A-Za-z0-9_.]{3,50}$");
            if (!tenHopLe)
            {
                throw new InvalidOperationException("Tên đăng nhập 3-50 ký tự, chỉ gồm chữ không dấu, số, '_' hoặc '.'.");
            }

            bool tenDaTonTai = await _repo.TenDangNhapTonTaiAsync(u.TenDangNhap);
            if (tenDaTonTai)
            {
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            }

            KiemTraMatKhau(matKhau);
            await KiemTraAsync(u, null);
            ChuanHoa(u);
            u.TrangThai = HoatDong;

            string matKhauDaBam = MatKhauHelper.BamMatKhau(matKhau);
            int maMoi = await _repo.ThemAsync(u, matKhauDaBam);
            return maMoi;
        }

        // Sửa thông tin tài khoản. Không cho đổi vai trò của Admin duy nhất đang hoạt động.
        public async Task SuaAsync(TaiKhoanDTO u)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);

            TaiKhoanDTO? taiKhoanCu = await _repo.GetByIdAsync(u.MaTaiKhoan);
            if (taiKhoanCu == null)
            {
                throw new InvalidOperationException("Không tìm thấy tài khoản.");
            }

            await KiemTraAsync(u, u.MaTaiKhoan);
            ChuanHoa(u);

            // Chặn đổi vai trò nếu đây là Admin hoạt động cuối cùng
            bool laAdminHoatDong = (taiKhoanCu.TenVaiTro == VaiTro.Admin && taiKhoanCu.DangHoatDong);
            bool doiVaiTro = (taiKhoanCu.MaVaiTro != u.MaVaiTro);
            if (laAdminHoatDong && doiVaiTro)
            {
                int soAdminKhac = await _repo.DemAdminHoatDongAsync(u.MaTaiKhoan);
                if (soAdminKhac == 0)
                {
                    throw new InvalidOperationException("Không thể đổi vai trò của Admin duy nhất đang hoạt động.");
                }
            }

            await _repo.SuaAsync(u);
        }

        // Đặt lại mật khẩu cho tài khoản (mật khẩu mới được băm trước khi lưu).
        public async Task DatLaiMatKhauAsync(int id, string matKhauMoi)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            KiemTraMatKhau(matKhauMoi);
            string matKhauDaBam = MatKhauHelper.BamMatKhau(matKhauMoi);
            await _repo.DatMatKhauAsync(id, matKhauDaBam);
        }

        // Khóa (khoa = true) hoặc mở khóa (khoa = false) tài khoản.
        // Không được khóa chính mình hoặc Admin duy nhất đang hoạt động.
        public async Task DatKhoaAsync(int id, bool khoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);

            TaiKhoanDTO? taiKhoan = await _repo.GetByIdAsync(id);
            if (taiKhoan == null)
            {
                throw new InvalidOperationException("Không tìm thấy tài khoản.");
            }

            if (khoa)
            {
                if (LaTaiKhoanDangDangNhap(id))
                {
                    throw new InvalidOperationException("Không thể khóa chính tài khoản đang đăng nhập.");
                }

                if (taiKhoan.TenVaiTro == VaiTro.Admin && taiKhoan.DangHoatDong)
                {
                    int soAdminKhac = await _repo.DemAdminHoatDongAsync(id);
                    if (soAdminKhac == 0)
                    {
                        throw new InvalidOperationException("Không thể khóa Admin duy nhất đang hoạt động.");
                    }
                }
            }

            string trangThaiMoi;
            if (khoa)
            {
                trangThaiMoi = Khoa;
            }
            else
            {
                trangThaiMoi = HoatDong;
            }
            await _repo.DatTrangThaiAsync(id, trangThaiMoi);
        }

        // Chưa có giao dịch -> xóa hẳn; đã có -> chuyển Ngừng hoạt động (BR04). Trả về true nếu xóa thật.
        public async Task<bool> XoaHoacNgungAsync(int id)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);

            if (LaTaiKhoanDangDangNhap(id))
            {
                throw new InvalidOperationException("Không thể xóa chính tài khoản đang đăng nhập.");
            }

            TaiKhoanDTO? taiKhoan = await _repo.GetByIdAsync(id);
            if (taiKhoan == null)
            {
                throw new InvalidOperationException("Không tìm thấy tài khoản.");
            }

            // Không xóa Admin hoạt động cuối cùng
            if (taiKhoan.TenVaiTro == VaiTro.Admin && taiKhoan.DangHoatDong)
            {
                int soAdminKhac = await _repo.DemAdminHoatDongAsync(id);
                if (soAdminKhac == 0)
                {
                    throw new InvalidOperationException("Không thể xóa Admin duy nhất đang hoạt động.");
                }
            }

            bool daCoGiaoDich = await _repo.DaPhatSinhGiaoDichAsync(id);
            if (daCoGiaoDich)
            {
                await _repo.DatTrangThaiAsync(id, Khoa);
                return false;
            }

            await _repo.XoaAsync(id);
            return true;
        }

        // Mọi vai trò đều đổi được mật khẩu của chính mình.
        // Cần nhập đủ mật khẩu, xác nhận khớp, mật khẩu cũ đúng.
        public async Task DoiMatKhauAsync(string? matKhauCu, string? matKhauMoi, string? xacNhan)
        {
            TaiKhoanDTO? toi = PhienDangNhap.NguoiDung;
            if (toi == null)
            {
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
            }

            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
            {
                throw new InvalidOperationException("Vui lòng nhập đầy đủ mật khẩu.");
            }

            if (matKhauMoi != xacNhan)
            {
                throw new InvalidOperationException("Mật khẩu xác nhận không khớp.");
            }

            KiemTraMatKhau(matKhauMoi);

            // So sánh mật khẩu cũ với chuỗi băm đang lưu
            string? hashDaLuu = await _repo.GetMatKhauAsync(toi.MaTaiKhoan);
            if (hashDaLuu == null || !MatKhauHelper.KiemTra(matKhauCu, hashDaLuu))
            {
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            }

            string matKhauMoiDaBam = MatKhauHelper.BamMatKhau(matKhauMoi);
            await _repo.DatMatKhauAsync(toi.MaTaiKhoan, matKhauMoiDaBam);
        }

        // Kiểm tra mã tài khoản có phải của người đang đăng nhập không.
        private static bool LaTaiKhoanDangDangNhap(int id)
        {
            TaiKhoanDTO? nguoiDangNhap = PhienDangNhap.NguoiDung;
            if (nguoiDangNhap == null)
            {
                return false;
            }
            return nguoiDangNhap.MaTaiKhoan == id;
        }
    }
}
