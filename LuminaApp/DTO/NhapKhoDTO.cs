namespace LuminaApp.DTO
{
    public class NccNhapDTO
    {
        public int Ma { get; set; }
        public string Ten { get; set; } = "";
        public string? Sdt { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public override string ToString() => Ten;
    }

    public class BienTheNhapDTO
    {
        public int MaBienThe { get; set; }
        public string MauSac { get; set; } = "";
        public string KichCo { get; set; } = "";
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
    }

    public class DongNhapDTO
    {
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public string MauSac { get; set; } = "";
        public string KichCo { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public int TonHienTai { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
        public string MaHienThiSP => "SP-" + MaSanPham.ToString("D3");
    }

    public class PhieuNhapDTO
    {
        public int MaPhieuNhap { get; set; }
        public string NhaCungCap { get; set; } = "";
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public int SoDong { get; set; }
        public string TrangThai { get; set; } = "";
        public string MaHienThi => "PN-" + MaPhieuNhap.ToString("D4");
        public bool ChoXacNhan => TrangThai == "ChoXacNhan";
        public string TenTrangThai => TrangThai switch { "DaNhapKho" => "Đã nhập kho", "ChoXacNhan" => "Chờ xác nhận", "DaHuy" => "Đã hủy", _ => TrangThai };
    }
}
