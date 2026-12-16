using System.Text;

namespace LuminaApp.Common
{
    // Tên vai trò phải khớp đúng với cột TenVaiTro trong bảng tblVaiTro
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string NhanVienKho = "Nhân viên kho";
        public const string NhanVienBanHang = "Nhân viên bán hàng";
        public const string KeToan = "Kế toán";
    }

    // Danh sách chức năng của hệ thống. Thêm chức năng mới thì thêm vào đây
    // rồi khai báo quyền trong PhanQuyen bên dưới.
    public enum ChucNang
    {
        TongQuan,
        QuanLyTaiKhoan,
        QuanLySanPham,
        DanhMuc,
        NhaCungCap,
        NhapKho,
        TonKho,
        BanHang,
        DonHang,
        DoiTra,
        KhachHang,
        BaoCao,
        HuyDon   // quyền hủy đơn Chờ xác nhận (chỉ ghi, không có màn hình riêng)
    }

    public static class PhanQuyen
    {
        // Chuẩn hóa chuỗi tiếng Việt để so sánh không bị lệch dạng Unicode
        public static string ChuanHoa(string? s)
        {
            return (s ?? "").Trim().Normalize(NormalizationForm.FormC);
        }

        // Quyền XEM (được vào chức năng). Quyền GHI (thêm / sửa / xóa / xác nhận) khai báo riêng ở _ghi bên dưới.
        // Theo ma trận phân quyền ở Chương 2 của báo cáo: Admin toàn quyền quản trị, kế toán chỉ xem chứng từ và báo cáo.
        private static readonly Dictionary<string, HashSet<ChucNang>> _quyen =
            new Dictionary<string, HashSet<ChucNang>>(StringComparer.OrdinalIgnoreCase)
            {
                [ChuanHoa(VaiTro.Admin)] = new HashSet<ChucNang>((ChucNang[])Enum.GetValues(typeof(ChucNang))),

                [ChuanHoa(VaiTro.NhanVienKho)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan, ChucNang.QuanLySanPham, ChucNang.DanhMuc, ChucNang.NhaCungCap,
                    ChucNang.NhapKho, ChucNang.TonKho
                },

                [ChuanHoa(VaiTro.NhanVienBanHang)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan, ChucNang.QuanLySanPham, ChucNang.DanhMuc, ChucNang.TonKho,
                    ChucNang.BanHang, ChucNang.DonHang, ChucNang.HuyDon, ChucNang.DoiTra, ChucNang.KhachHang
                },

                [ChuanHoa(VaiTro.KeToan)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan, ChucNang.QuanLySanPham, ChucNang.DanhMuc, ChucNang.NhaCungCap,
                    ChucNang.KhachHang, ChucNang.NhapKho, ChucNang.DonHang, ChucNang.DoiTra,
                    ChucNang.TonKho, ChucNang.BaoCao
                }
            };

        private static readonly Dictionary<string, HashSet<ChucNang>> _ghi =
            new Dictionary<string, HashSet<ChucNang>>(StringComparer.OrdinalIgnoreCase)
            {
                // Admin: quản trị dữ liệu nền và lập hóa đơn; chỉ XEM phiếu nhập, hủy/xác nhận đơn, đổi trả, báo cáo
                [ChuanHoa(VaiTro.Admin)] = new HashSet<ChucNang>
                {
                    ChucNang.QuanLyTaiKhoan, ChucNang.QuanLySanPham, ChucNang.DanhMuc, ChucNang.NhaCungCap,
                    ChucNang.KhachHang, ChucNang.BanHang, ChucNang.DonHang
                },
                [ChuanHoa(VaiTro.NhanVienKho)] = new HashSet<ChucNang>
                {
                    ChucNang.QuanLySanPham, ChucNang.DanhMuc, ChucNang.NhaCungCap, ChucNang.NhapKho, ChucNang.TonKho
                },
                [ChuanHoa(VaiTro.NhanVienBanHang)] = new HashSet<ChucNang>
                {
                    ChucNang.BanHang, ChucNang.DonHang, ChucNang.HuyDon, ChucNang.DoiTra, ChucNang.KhachHang
                },
                [ChuanHoa(VaiTro.KeToan)] = new HashSet<ChucNang>()
            };

        // Có quyền GHI (thêm / sửa / xóa / xác nhận chứng từ) trên chức năng này
        public static bool CoQuyenGhi(string? tenVaiTro, ChucNang chucNang)
        {
            return _ghi.TryGetValue(ChuanHoa(tenVaiTro), out var ds) && ds.Contains(chucNang);
        }

        public static bool CoQuyen(string? tenVaiTro, ChucNang chucNang)
        {
            return _quyen.TryGetValue(ChuanHoa(tenVaiTro), out var ds) && ds.Contains(chucNang);
        }

        public static bool VaiTroHopLe(string? tenVaiTro)
        {
            return _quyen.ContainsKey(ChuanHoa(tenVaiTro));
        }

        public static IEnumerable<ChucNang> LayDanhSach(string? tenVaiTro)
        {
            if (_quyen.TryGetValue(ChuanHoa(tenVaiTro), out var ds))
            {
                foreach (ChucNang cn in Enum.GetValues(typeof(ChucNang)))
                {
                    if (ds.Contains(cn)) yield return cn;
                }
            }
        }

        public static string TenHienThi(ChucNang chucNang)
        {
            switch (chucNang)
            {
                case ChucNang.TongQuan: return "Tổng quan";
                case ChucNang.QuanLyTaiKhoan: return "Quản lý người dùng";
                case ChucNang.QuanLySanPham: return "Sản phẩm";
                case ChucNang.DanhMuc: return "Danh mục";
                case ChucNang.NhaCungCap: return "Nhà cung cấp";
                case ChucNang.NhapKho: return "Nhập kho";
                case ChucNang.TonKho: return "Tồn kho";
                case ChucNang.BanHang: return "Bán hàng";
                case ChucNang.DonHang: return "Đơn hàng";
                case ChucNang.DoiTra: return "Đổi hàng";
                case ChucNang.KhachHang: return "Khách hàng";
                case ChucNang.BaoCao: return "Báo cáo / thống kê";
                default: return chucNang.ToString();
            }
        }
    }
}
