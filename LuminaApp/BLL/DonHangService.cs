using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class DonHangService
    {
        private readonly DonHangRepository _repo;

        public DonHangService(DonHangRepository repo)
        {
            _repo = repo;
        }

        // Tìm đơn hàng theo từ khóa (mã đơn / tên khách), ngày lập, trạng thái
        public Task<List<DonHangDTO>> TimAsync(string? tuKhoa, DateTime? ngay, string? trangThai)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DonHang);
            return _repo.TimAsync(tuKhoa, ngay, trangThai);
        }

        // Lấy các dòng chi tiết của một đơn
        public Task<List<DongDonHangDTO>> LayChiTietAsync(int maHoaDon)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DonHang);
            return _repo.LayChiTietAsync(maHoaDon);
        }

        // Hủy đơn chưa thanh toán; bắt buộc nhập lý do
        public Task HuyAsync(int maHoaDon, string? lyDo)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.HuyDon);
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                throw new InvalidOperationException("Vui lòng nhập lý do hủy đơn.");
            }
            return _repo.HuyAsync(maHoaDon, lyDo.Trim());
        }

        // Xác nhận hoàn thành đơn đang chờ (trừ kho trong repository)
        public Task XacNhanAsync(int maHoaDon)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DonHang);
            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.XacNhanAsync(maHoaDon, maTaiKhoan);
        }
    }
}
