namespace LuminaApp.DTO
{
    public class DonHangDTO
    {
        public int MaHoaDon { get; set; }
        public string TenKhach { get; set; } = "Khách lẻ";
        public DateTime NgayLap { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "";   // DaHoanTat / ChoXacNhan / DaHuy
        public string NhanVien { get; set; } = "";
        public string PhuongThuc { get; set; } = "";
        public string LoaiHoaDon { get; set; } = "";   // BanHang (tại quầy) / DatHang (đặt trước)
        public DateTime? NgayXacNhan { get; set; }
        public string? GhiChu { get; set; }
        public int SoLanDoi { get; set; }               // số phiếu đổi hàng đã hoàn tất của hóa đơn này
        public string MaHienThi => "DH-" + MaHoaDon.ToString("D4");
    }

    public class DongDonHangDTO
    {
        public string MatHang { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
