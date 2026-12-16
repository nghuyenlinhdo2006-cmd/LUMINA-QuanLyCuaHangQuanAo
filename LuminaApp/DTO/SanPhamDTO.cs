namespace LuminaApp.DTO
{
    public class SanPhamQLDTO
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public int MaThuongHieu { get; set; }
        public string TenThuongHieu { get; set; } = "";
        public decimal? GiaBan { get; set; }          // giá bán thấp nhất của các biến thể (null nếu chưa có biến thể)
        public bool DangBan { get; set; }
        public int SoBienThe { get; set; }
        public string MaHienThi => "SP-" + MaSanPham.ToString("D3");
    }

    public class BienTheQLDTO
    {
        public int MaBienThe { get; set; }
        public string MauSac { get; set; } = "";
        public string KichCo { get; set; } = "";
        public int SoLuongTon { get; set; }
        public int MaMauSac { get; set; }
        public int MaKichCo { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
    }

    public class LuaChonDTO
    {
        public int Ma { get; set; }
        public string Ten { get; set; } = "";
        public override string ToString() => Ten;
    }
}
