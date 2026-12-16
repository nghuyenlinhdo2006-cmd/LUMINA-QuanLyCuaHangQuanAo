using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Lấy dữ liệu để in chứng từ; kiểm tra quyền XEM chức năng tương ứng (BR05)
    public class InChungTuService
    {
        private readonly ChungTuInRepository _repo;

        public InChungTuService(ChungTuInRepository repo)
        {
            _repo = repo;
        }

        // Lấy dữ liệu in hóa đơn: cần quyền xem Đơn hàng hoặc Bán hàng.
        public async Task<ChungTuInDTO> HoaDonAsync(int maHoaDon)
        {
            if (!PhienDangNhap.CoQuyen(ChucNang.DonHang))
            {
                PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            }

            ChungTuInDTO chungTu = await _repo.HoaDonAsync(maHoaDon);
            chungTu.KhoK80 = true;   // hóa đơn đưa khách in trên giấy bill 80 mm
            return chungTu;
        }

        // Lấy dữ liệu in phiếu nhập: cần quyền xem Nhập kho.
        public Task<ChungTuInDTO> PhieuNhapAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.PhieuNhapAsync(maPhieu);
        }

        // Lấy dữ liệu in phiếu đổi/trả: cần quyền xem Đổi trả.
        public Task<ChungTuInDTO> PhieuDoiTraAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            return _repo.PhieuDoiTraAsync(maPhieu);
        }
    }
}
