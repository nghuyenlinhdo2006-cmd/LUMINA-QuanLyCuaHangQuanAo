using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class SanPhamService
    {
        private readonly SanPhamRepository _repo;

        public SanPhamService(SanPhamRepository repo)
        {
            _repo = repo;
        }

        // Yêu cầu quyền xem chức năng Quản lý sản phẩm
        private static void Quyen()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLySanPham);
        }

        // Yêu cầu quyền ghi (thêm/sửa/xóa) chức năng Quản lý sản phẩm
        private static void QuyenGhi()
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.QuanLySanPham);
        }

        // Tìm sản phẩm theo từ khóa, thương hiệu, trạng thái bán
        public Task<List<SanPhamQLDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, bool? dangBan)
        {
            Quyen();
            return _repo.TimAsync(tuKhoa, maThuongHieu, dangBan);
        }

        // Lấy danh sách thương hiệu (chiHoatDong = true: chỉ thương hiệu còn hoạt động)
        public Task<List<LuaChonDTO>> LayThuongHieuAsync(bool chiHoatDong)
        {
            Quyen();
            return _repo.LayThuongHieuAsync(chiHoatDong);
        }

        // Lấy danh sách màu sắc còn hoạt động
        public Task<List<LuaChonDTO>> LayMauAsync()
        {
            Quyen();
            return _repo.LayMauAsync();
        }

        // Lấy danh sách kích cỡ còn hoạt động
        public Task<List<LuaChonDTO>> LayCoAsync()
        {
            Quyen();
            return _repo.LayCoAsync();
        }

        // Lấy các biến thể của một sản phẩm
        public Task<List<BienTheQLDTO>> LayBienTheAsync(int maSanPham)
        {
            Quyen();
            return _repo.LayBienTheAsync(maSanPham);
        }

        // Kiểm tra tên sản phẩm (bắt buộc, tối đa 150 ký tự). Trả về tên đã cắt khoảng trắng
        private static string KiemTraTen(string? ten)
        {
            string tenDaCat = (ten ?? "").Trim();
            if (tenDaCat.Length == 0)
            {
                throw new InvalidOperationException("Vui lòng nhập tên sản phẩm.");
            }
            if (tenDaCat.Length > 150)
            {
                throw new InvalidOperationException("Tên sản phẩm tối đa 150 ký tự.");
            }
            return tenDaCat;
        }

        // Kiểm tra giá bán / giá nhập: giá bán > 0, giá nhập > 0, không vượt 1 tỷ, giá nhập <= giá bán
        private static void KiemTraGia(decimal giaBan, decimal giaNhap)
        {
            if (giaBan <= 0)
            {
                throw new InvalidOperationException("Giá bán phải lớn hơn 0.");
            }
            if (giaBan > 1_000_000_000m || giaNhap > 1_000_000_000m)
            {
                throw new InvalidOperationException("Giá không được vượt quá 1.000.000.000 ₫.");
            }
            if (giaNhap <= 0)
            {
                throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
            }
            if (giaNhap > giaBan)
            {
                throw new InvalidOperationException("Giá nhập không được lớn hơn giá bán.");
            }
        }

        // Thêm sản phẩm mới. Trả về mã sản phẩm vừa tạo
        public Task<int> ThemAsync(string? ten, int maThuongHieu)
        {
            QuyenGhi();
            if (maThuongHieu <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn thương hiệu.");
            }
            string tenDaKiemTra = KiemTraTen(ten);
            return _repo.ThemAsync(tenDaKiemTra, maThuongHieu);
        }

        // Sửa sản phẩm. gia khác null: áp giá bán mới cho mọi biến thể
        public Task SuaAsync(int ma, string? ten, int maThuongHieu, decimal? gia)
        {
            QuyenGhi();
            if (maThuongHieu <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn thương hiệu.");
            }
            if (gia != null && (gia <= 0 || gia > 1_000_000_000m))
            {
                throw new InvalidOperationException("Giá bán phải lớn hơn 0 và không vượt quá 1.000.000.000 ₫.");
            }
            string tenDaKiemTra = KiemTraTen(ten);
            return _repo.SuaAsync(ma, tenDaKiemTra, maThuongHieu, gia);
        }

        // Đổi trạng thái đang bán / ngừng bán
        public Task DoiTrangThaiAsync(int ma, bool dangBan)
        {
            QuyenGhi();
            return _repo.DoiTrangThaiAsync(ma, dangBan);
        }

        // Lấy mã sản phẩm sẽ được cấp tiếp theo
        public Task<int> LayMaTiepTheoAsync()
        {
            Quyen();
            return _repo.LayMaTiepTheoAsync();
        }

        // Xóa sản phẩm (repository chặn nếu đã có giao dịch)
        public Task XoaAsync(int ma)
        {
            QuyenGhi();
            return _repo.XoaAsync(ma);
        }

        // Thêm hàng loạt biến thể (cặp màu - cỡ). Trả về (số đã thêm, số bỏ qua)
        public Task<(int them, int boQua)> ThemNhieuBienTheAsync(int maSanPham, IReadOnlyList<(int maMau, int maCo)> cacCap, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            if (cacCap.Count == 0)
            {
                throw new InvalidOperationException("Vui lòng tick ít nhất một biến thể (màu - cỡ) chưa có.");
            }
            KiemTraGia(giaBan, giaNhap);
            return _repo.ThemNhieuBienTheAsync(maSanPham, cacCap, giaBan, giaNhap);
        }

        // Sửa giá bán + giá nhập của một biến thể
        public Task SuaGiaBienTheAsync(int maBienThe, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            KiemTraGia(giaBan, giaNhap);
            return _repo.SuaGiaBienTheAsync(maBienThe, giaBan, giaNhap);
        }

        // Thêm một biến thể (màu - cỡ) cho sản phẩm
        public Task ThemBienTheAsync(int maSanPham, int maMau, int maCo, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            if (maMau <= 0 || maCo <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn màu sắc và kích cỡ.");
            }
            KiemTraGia(giaBan, giaNhap);
            return _repo.ThemBienTheAsync(maSanPham, maMau, maCo, giaBan, giaNhap);
        }
    }
}
