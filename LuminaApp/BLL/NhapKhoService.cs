using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class NhapKhoService
    {
        private readonly NhapKhoRepository _repo;

        public NhapKhoService(NhapKhoRepository repo)
        {
            _repo = repo;
        }

        // Lấy danh sách nhà cung cấp (cần quyền xem Nhập kho).
        public Task<List<NccNhapDTO>> LayNhaCungCapAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.LayNhaCungCapAsync();
        }

        // Lấy sản phẩm có thể nhập, lọc theo nhà cung cấp nếu có maNcc.
        public Task<List<LuaChonDTO>> LaySanPhamAsync(int? maNcc = null)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.LaySanPhamAsync(maNcc);
        }

        // Lấy các biến thể (màu/cỡ) của một sản phẩm.
        public Task<List<BienTheNhapDTO>> LayBienTheAsync(int maSanPham)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.LayBienTheAsync(maSanPham);
        }

        // Lấy mã phiếu nhập dự kiến tiếp theo.
        public Task<int> MaDuKienAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.MaDuKienAsync();
        }

        // Lấy danh sách phiếu nhập.
        public Task<List<PhieuNhapDTO>> LayDanhSachAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.LayDanhSachAsync();
        }

        // Kiểm tra dữ liệu rồi lưu phiếu nhập (cần quyền ghi).
        // maNcc: nhà cung cấp; dong: các dòng nhập; xacNhan: true thì nhập kho ngay, false thì lưu nháp.
        // Trả về mã phiếu vừa tạo.
        public Task<int> LuuAsync(int? maNcc, DateTime ngay, List<DongNhapDTO> dong, bool xacNhan, string? ghiChu = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhapKho);

            if (maNcc == null)
            {
                throw new InvalidOperationException("Vui lòng chọn nhà cung cấp.");
            }
            if (dong.Count == 0)
            {
                throw new InvalidOperationException("Phiếu nhập chưa có sản phẩm nào.");
            }

            foreach (DongNhapDTO dongNhap in dong)
            {
                if (dongNhap.SoLuong <= 0)
                {
                    throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0.");
                }
            }
            foreach (DongNhapDTO dongNhap in dong)
            {
                if (dongNhap.DonGia <= 0)
                {
                    throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
                }
            }

            // Ngày chọn + giờ hiện tại để phiếu cùng ngày sắp xếp đúng thứ tự
            DateTime thoiDiem = ngay.Date;
            if (ngay.Date == DateTime.Today)
            {
                thoiDiem = DateTime.Now;
            }

            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.LuuAsync(maTaiKhoan, maNcc.Value, thoiDiem, dong, xacNhan, ghiChu);
        }

        // Xác nhận một phiếu đang chờ để nhập kho (cần quyền ghi).
        public Task XacNhanPhieuAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhapKho);
            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.XacNhanPhieuAsync(maTaiKhoan, maPhieu);
        }
    }
}
