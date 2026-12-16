namespace LuminaApp.DTO
{
    // Dữ liệu một chứng từ để in (hóa đơn, phiếu nhập, phiếu đổi/trả)
    public class ChungTuInDTO
    {
        public string TieuDe { get; set; } = "";                       // HÓA ĐƠN BÁN HÀNG...
        public string MaChungTu { get; set; } = "";                    // DH-0001
        public List<(string Nhan, string GiaTri)> ThongTin { get; set; } = new();
        public string[] Cot { get; set; } = Array.Empty<string>();
        public float[] TyLeCot { get; set; } = Array.Empty<float>();   // tổng = 1
        public bool[] CanPhai { get; set; } = Array.Empty<bool>();
        public List<string[]> Dong { get; set; } = new();
        public List<(string Nhan, string GiaTri, bool Dam)> Tong { get; set; } = new();
        public string? GhiChu { get; set; }
        public bool KhoK80 { get; set; }                               // true: in khổ giấy bill 80 mm (hóa đơn bán hàng)
        public List<string> GhiChuDoiHang { get; set; } = new();       // các dòng "Đã đổi: ... → ..." khi hóa đơn có phiếu đổi hàng
    }
}
