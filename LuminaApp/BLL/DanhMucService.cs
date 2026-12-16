using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Nghiệp vụ danh mục (thương hiệu, màu sắc, kích cỡ): kiểm tra quyền, kiểm tra dữ liệu rồi gọi repository.
    public class DanhMucService
    {
        private readonly DanhMucRepository _repo;

        public DanhMucService(DanhMucRepository repo)
        {
            _repo = repo;
        }

        // Liệt kê danh mục theo loại và từ khóa. Cần quyền xem danh mục.
        public Task<List<DanhMucDTO>> LietKeAsync(LoaiDanhMuc loai, string? tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DanhMuc);
            return _repo.LietKeAsync(loai, tuKhoa);
        }

        // Kiểm tra tên: không rỗng, không quá dài, không trùng. Trả về tên đã cắt khoảng trắng.
        // ma: mã đang sửa (null khi thêm mới) để bỏ qua khi kiểm tra trùng.
        private async Task<string> KiemTraTenAsync(LoaiDanhMuc loai, string? ten, int? ma)
        {
            string tenDaCat = "";
            if (ten != null)
            {
                tenDaCat = ten.Trim();
            }

            if (tenDaCat.Length == 0)
            {
                throw new InvalidOperationException("Vui lòng nhập tên.");
            }

            // Độ dài tối đa của tên tùy theo loại danh mục
            int doDaiToiDa;
            if (loai == LoaiDanhMuc.ThuongHieu)
            {
                doDaiToiDa = 100;
            }
            else if (loai == LoaiDanhMuc.MauSac)
            {
                doDaiToiDa = 50;
            }
            else
            {
                doDaiToiDa = 20;
            }

            if (tenDaCat.Length > doDaiToiDa)
            {
                throw new InvalidOperationException("Tên tối đa " + doDaiToiDa + " ký tự.");
            }

            bool biTrung = await _repo.TrungTenAsync(loai, tenDaCat, ma);
            if (biTrung)
            {
                throw new InvalidOperationException("Tên \"" + tenDaCat + "\" đã tồn tại.");
            }
            return tenDaCat;
        }

        // Lấy danh sách nhà cung cấp để chọn cho thương hiệu. Cần quyền xem danh mục.
        public Task<List<LuaChonDTO>> LayNhaCungCapAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DanhMuc);
            return _repo.LayNhaCungCapAsync();
        }

        // Thương hiệu bắt buộc phải chọn nhà cung cấp.
        private static void KiemTraNcc(LoaiDanhMuc loai, int? maNcc)
        {
            if (loai == LoaiDanhMuc.ThuongHieu)
            {
                bool chuaChon = (maNcc == null || maNcc <= 0);
                if (chuaChon)
                {
                    throw new InvalidOperationException("Vui lòng chọn nhà cung cấp của thương hiệu.");
                }
            }
        }

        // Thêm danh mục mới. Cần quyền ghi danh mục.
        public async Task ThemAsync(LoaiDanhMuc loai, string? ten, int? maNcc = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            KiemTraNcc(loai, maNcc);
            string tenHopLe = await KiemTraTenAsync(loai, ten, null);
            await _repo.ThemAsync(loai, tenHopLe, maNcc);
        }

        // Sửa danh mục theo mã. Cần quyền ghi danh mục.
        public async Task SuaAsync(LoaiDanhMuc loai, int ma, string? ten, int? maNcc = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            KiemTraNcc(loai, maNcc);
            string tenHopLe = await KiemTraTenAsync(loai, ten, ma);
            await _repo.SuaAsync(loai, ma, tenHopLe, maNcc);
        }

        // Đổi trạng thái hoạt động / ngừng của danh mục. Cần quyền ghi danh mục.
        public Task DoiTrangThaiAsync(LoaiDanhMuc loai, int ma, bool hoatDong)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            return _repo.DoiTrangThaiAsync(loai, ma, hoatDong);
        }
    }
}
