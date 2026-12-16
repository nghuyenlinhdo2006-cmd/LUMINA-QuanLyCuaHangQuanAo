namespace LuminaApp.DTO
{
    // Sản phẩm hiển thị ở danh sách chọn trên màn hình bán hàng (giá = giá thấp nhất các biến thể)
    public class SanPhamBanDTO
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public decimal GiaTu { get; set; }
        public string MaHienThi => "SP-" + MaSanPham.ToString("D3");
    }

    // Một biến thể (màu + cỡ) của sản phẩm
    public class BienTheBanDTO
    {
        public int MaBienThe { get; set; }
        public int MaMauSac { get; set; }
        public string TenMauSac { get; set; } = "";
        public int MaKichCo { get; set; }
        public string TenKichCo { get; set; } = "";
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
    }

    public class KhachBanDTO
    {
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; } = "";
        public override string ToString() => TenKhachHang;
    }

    // Một dòng trong giỏ hàng
    public class DongGioDTO
    {
        public int MaBienThe { get; set; }
        public string Ten { get; set; } = "";
        public int SoLuong { get; set; }
        public int TonKho { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }
}
