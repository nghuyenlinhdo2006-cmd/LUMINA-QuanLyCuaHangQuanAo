using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class BanHangService
    {
        public const string TienMat = "TienMat";
        public const string ChuyenKhoan = "ChuyenKhoan";
        public const string The = "The";

        private readonly BanHangRepository _repo;

        public BanHangService(BanHangRepository repo)
        {
            _repo = repo;
        }

        // Tìm sản phẩm còn bán theo tên hoặc mã
        public Task<List<SanPhamBanDTO>> TimSanPhamAsync(string? tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.TimSanPhamAsync(tuKhoa);
        }

        // Lấy các biến thể (màu - cỡ) còn bán của một sản phẩm
        public Task<List<BienTheBanDTO>> LayBienTheAsync(int maSanPham)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.LayBienTheAsync(maSanPham);
        }

        // Lấy danh sách khách hàng để chọn khi bán
        public Task<List<KhachBanDTO>> LayKhachHangAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.LayKhachHangAsync();
        }

        // Lưu đơn bán. hoanTat = true: bán xong và trừ kho; false: lưu đơn chờ xác nhận.
        // Trả về mã hóa đơn vừa tạo
        public Task<int> LuuDonAsync(int? maKhachHang, IReadOnlyList<DongGioDTO> gio, decimal giamGia, string phuongThuc, bool hoanTat)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.BanHang);

            if (gio == null || gio.Count == 0)
            {
                throw new InvalidOperationException("Giỏ hàng đang trống.");
            }
            if (phuongThuc != TienMat && phuongThuc != ChuyenKhoan && phuongThuc != The)
            {
                throw new InvalidOperationException("Phương thức thanh toán không hợp lệ.");
            }
            if (giamGia < 0)
            {
                throw new InvalidOperationException("Giảm giá không hợp lệ.");
            }

            // Nhân viên đang đăng nhập là người lập đơn
            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.LuuDonAsync(maTaiKhoan, maKhachHang, gio, giamGia, phuongThuc, hoanTat);
        }
    }
}
