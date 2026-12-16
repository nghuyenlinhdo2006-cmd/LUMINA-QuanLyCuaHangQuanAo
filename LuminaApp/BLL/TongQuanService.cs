using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class TongQuanService
    {
        private readonly TongQuanRepository _repo;

        public TongQuanService(TongQuanRepository repo)
        {
            _repo = repo;
        }

        // Định mức tồn: tồn <= định mức được coi là sắp hết.
        public int DinhMucTon
        {
            get { return TongQuanRepository.DinhMucTon; }
        }

        // Lấy số liệu màn hình Tổng quan (cần quyền xem Tổng quan).
        // soNgay: số ngày của kỳ báo cáo (mặc định 7).
        public Task<TongQuanDTO> LayAsync(int soNgay = 7)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TongQuan);
            return _repo.LayAsync(soNgay);
        }
    }
}
