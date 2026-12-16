namespace LuminaApp.DTO
{
    public class DonGocDTO
    {
        public int MaHoaDon { get; set; }
        public string TenKhach { get; set; } = "Khách lẻ";
        public DateTime NgayLap { get; set; }
        public List<DongDonGocDTO> Dong { get; set; } = new();
        public bool DaDoi { get; set; }                 // hóa đơn đã có phiếu đổi hàng hoàn tất: mỗi hóa đơn chỉ đổi 1 lần
        public string MaHienThi => "DH-" + MaHoaDon.ToString("D4");
    }

    public class DongDonGocDTO
    {
        public int MaChiTietBan { get; set; }
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public string MauSac { get; set; } = "";
        public string KichCo { get; set; } = "";
        public int SoLuongMua { get; set; }
        public int DaTra { get; set; }
        public decimal DonGia { get; set; }
        public int Con => SoLuongMua - DaTra;
        public string BienThe => MauSac + " / " + KichCo;
        public string MaHienThiSP => "SP-" + MaSanPham.ToString("D3");
    }

    public class BienTheDoiDTO
    {
        public int MaBienThe { get; set; }
        public string Ten { get; set; } = "";     // "Trắng kem / M"
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public override string ToString() => Ten + "  ·  " + GiaBan.ToString("N0") + " ₫  (còn " + SoLuongTon + ")";
    }

    public class KetQuaDoiTraDTO
    {
        public int MaPhieu { get; set; }
        public decimal ChenhLech { get; set; }   // > 0: thu thêm khách; < 0: hoàn lại khách
    }
}
