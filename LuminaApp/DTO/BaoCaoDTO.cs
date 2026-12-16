namespace LuminaApp.DTO
{
    public class BaoCaoDTO
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public decimal TongDoanhThu { get; set; }
        public List<DiemBieuDoDTO> BieuDo { get; set; } = new();
        public List<BanChayBaoCaoDTO> BanChay { get; set; } = new();
        public List<string> KichCo { get; set; } = new();
        public List<TonMauDTO> TonTheoMau { get; set; } = new();
        public int DonHoanTat { get; set; }
        public int DonChoXacNhan { get; set; }
        public int DonDaHuy { get; set; }
        public int TongDon => DonHoanTat + DonChoXacNhan + DonDaHuy;
    }

    public record BanChayBaoCaoDTO(string SanPham, int SoLuong);

    public class TonMauDTO
    {
        public string MauSac { get; set; } = "";
        public Dictionary<string, int> TheoCo { get; set; } = new();
        public int Tong => TheoCo.Values.Sum();
    }
}
