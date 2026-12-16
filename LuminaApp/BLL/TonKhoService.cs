using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class TonKhoService
    {
        private readonly TonKhoRepository _repo;

        public TonKhoService(TonKhoRepository repo)
        {
            _repo = repo;
        }

        // Định mức tồn: tồn <= định mức được coi là sắp hết.
        public int DinhMucTon
        {
            get { return TonKhoRepository.DinhMucTon; }
        }

        // Thống kê tổng hợp tồn kho (cần quyền xem Tồn kho).
        public Task<TonKhoTongDTO> TongHopAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TonKho);
            return _repo.TongHopAsync();
        }

        // Lấy dữ liệu cho các ô lọc (thương hiệu, màu, cỡ).
        public Task<LocTonKhoDTO> LayBoLocAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TonKho);
            return _repo.LayBoLocAsync();
        }

        // Tìm tồn kho theo từ khóa và các bộ lọc; trangThai: 0 hết hàng, 1 sắp hết, 2 đủ hàng.
        public Task<List<DongTonKhoDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, int? maMau, int? maCo, int? trangThai = null)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TonKho);
            return _repo.TimAsync(tuKhoa, maThuongHieu, maMau, maCo, trangThai);
        }

        // Kiểm kê một biến thể: đặt tồn bằng số thực tế (cần quyền ghi). Trả về chênh lệch.
        public Task<int> KiemKeAsync(int maBienThe, int soThucTe, string? ghiChu)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.TonKho);
            if (soThucTe < 0)
            {
                throw new InvalidOperationException("Số lượng thực tế không được âm.");
            }
            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.KiemKeAsync(maBienThe, soThucTe, maTaiKhoan, ghiChu);
        }

        // Xem lịch sử giao dịch kho gần đây của một biến thể.
        public Task<List<LichSuTonDTO>> LichSuAsync(int maBienThe)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TonKho);
            return _repo.LichSuAsync(maBienThe);
        }
    }
}
