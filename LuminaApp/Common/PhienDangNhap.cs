using LuminaApp.DTO;

namespace LuminaApp.Common
{
    // Lưu người dùng đang đăng nhập, dùng ở mọi form:
    //   PhienDangNhap.CoQuyen(ChucNang.BanHang)
    public static class PhienDangNhap
    {
        public static TaiKhoanDTO? NguoiDung { get; private set; }

        public static bool DaDangNhap => NguoiDung != null;

        public static void DangNhap(TaiKhoanDTO taiKhoan)
        {
            NguoiDung = taiKhoan;
        }

        public static void DangXuat()
        {
            NguoiDung = null;
        }

        public static bool CoQuyenGhi(ChucNang chucNang)
        {
            return NguoiDung != null && PhanQuyen.CoQuyenGhi(NguoiDung.TenVaiTro, chucNang);
        }

        // Dùng ở BLL cho mọi thao tác làm thay đổi dữ liệu (thêm, sửa, xóa, xác nhận, hủy)
        public static void YeuCauQuyenGhi(ChucNang chucNang)
        {
            if (NguoiDung == null)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
            if (!PhanQuyen.CoQuyenGhi(NguoiDung.TenVaiTro, chucNang))
                throw new UnauthorizedAccessException(
                    "Vai trò \"" + NguoiDung.TenVaiTro + "\" chỉ được xem, không có quyền thêm, sửa hoặc xác nhận ở chức năng này.");
        }

        public static bool CoQuyen(ChucNang chucNang)
        {
            return NguoiDung != null && PhanQuyen.CoQuyen(NguoiDung.TenVaiTro, chucNang);
        }

        // Dùng ở tầng BLL trước mỗi thao tác thêm/sửa/xóa/duyệt (BR05):
        //   PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
        public static void YeuCauQuyen(ChucNang chucNang)
        {
            if (NguoiDung == null)
                throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
            if (!PhanQuyen.CoQuyen(NguoiDung.TenVaiTro, chucNang))
                throw new UnauthorizedAccessException(
                    "Vai trò \"" + NguoiDung.TenVaiTro + "\" không có quyền thực hiện thao tác này.");
        }
    }
}
