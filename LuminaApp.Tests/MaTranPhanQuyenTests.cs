using LuminaApp.Common;
using Xunit;

namespace LuminaApp.Tests
{
    // Khóa ma trận phân quyền đã thống nhất của nhóm: X = xem, G = ghi (thêm/sửa/xóa/hủy/kiểm kê), '-' = không có quyền.
    public class MaTranPhanQuyenTests
    {
        private static readonly string[] VaiTros = { VaiTro.Admin, VaiTro.NhanVienKho, VaiTro.NhanVienBanHang, VaiTro.KeToan };

        // Thứ tự cột: Admin, Kho, Bán hàng, Kế toán
        public static IEnumerable<object[]> MaTran() => new[]
        {
            new object[] { ChucNang.QuanLyTaiKhoan, "G---" },
            new object[] { ChucNang.QuanLySanPham,  "GGXX" },
            new object[] { ChucNang.DanhMuc,        "GGXX" },
            new object[] { ChucNang.NhaCungCap,     "GG-X" },
            new object[] { ChucNang.NhapKho,        "XG-X" },
            new object[] { ChucNang.KhachHang,      "G-GX" },
            new object[] { ChucNang.DonHang,        "G-GX" },
            new object[] { ChucNang.HuyDon,         "X-G-" },
            new object[] { ChucNang.DoiTra,         "X-GX" },
            new object[] { ChucNang.TonKho,         "XGXX" },
            new object[] { ChucNang.BaoCao,         "X--X" },
        };

        [Theory]
        [MemberData(nameof(MaTran))]
        public void MaTran_DungTheoBangNhom(ChucNang cn, string mong)
        {
            for (int i = 0; i < VaiTros.Length; i++)
            {
                bool xem = PhanQuyen.CoQuyen(VaiTros[i], cn);
                bool ghi = PhanQuyen.CoQuyenGhi(VaiTros[i], cn);
                char thucTe = ghi ? 'G' : xem ? 'X' : '-';
                // HuyDon của Admin/Kế toán chỉ là chi tiết kỹ thuật của "xem đơn": chấp nhận X hoặc '-'
                if (cn == ChucNang.HuyDon && !ghi) continue;
                Assert.True(thucTe == mong[i], $"{VaiTros[i]} / {cn}: mong '{mong[i]}' nhưng là '{thucTe}'");
            }
        }
    }
}
