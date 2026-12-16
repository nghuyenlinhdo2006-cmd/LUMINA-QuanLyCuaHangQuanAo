namespace LuminaApp.DTO
{
    public class DongLichSuDTO
    {
        public string SanPham { get; set; } = "";
        public string MauCo { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class DonLichSuDTO
    {
        public int MaHoaDon { get; set; }
        public string MaHienThi => "DH-" + MaHoaDon.ToString("D4");
        public DateTime NgayLap { get; set; }
        public string TrangThai { get; set; } = "";      // DaHoanTat / ChoXacNhan / DaHuy
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThuc { get; set; } = "";
        public int SoLuong { get; set; }
        public List<DongLichSuDTO> Dong { get; set; } = new();
    }

    // Lịch sử mua hàng của một khách: thông tin, thống kê (chỉ tính đơn hoàn tất), từng đơn kèm các dòng hàng
    public class LichSuKhachDTO
    {
        public int MaKhachHang { get; set; }
        public string MaHienThi => "KH-" + MaKhachHang.ToString("D3");
        public string Ten { get; set; } = "";
        public string TrangThai { get; set; } = "";
        public string? Sdt { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public int TongDonHoanTat { get; set; }
        public decimal TongChiTieu { get; set; }
        public int SoPhieuDoi { get; set; }
        public List<DonLichSuDTO> Don { get; set; } = new();
    }
}
