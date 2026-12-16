namespace LuminaApp.DTO
{
    public class TonKhoTongDTO
    {
        public int SoSanPham { get; set; }
        public int TongTon { get; set; }
        public int BienTheSapHet { get; set; }
        public int BienTheHetHang { get; set; }
    }

    public class LocTonKhoDTO
    {
        public List<(int Ma, string Ten)> ThuongHieu { get; set; } = new();
        public List<(int Ma, string Ten)> MauSac { get; set; } = new();
        public List<(int Ma, string Ten)> KichCo { get; set; } = new();
    }

    public class DongTonKhoDTO
    {
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = "";
        public string MauSac { get; set; } = "";
        public string KichCo { get; set; } = "";
        public int SoLuongTon { get; set; }
        public string MaHienThi => "SP-" + MaSanPham.ToString("D3");
    }

    public class LichSuTonDTO
    {
        public DateTime Ngay { get; set; }
        public string LoaiGiaoDich { get; set; } = "";
        public int? MaChungTu { get; set; }
        public int SoLuongThayDoi { get; set; }
        public int SoLuongSau { get; set; }

        // "Bán · DH-0182", "Nhập · PN-0058"...
        public string MoTa
        {
            get
            {
                string ten, tien = "";
                switch (LoaiGiaoDich)
                {
                    case "BanHang": ten = "Bán"; tien = "DH-"; break;
                    case "NhapHang": ten = "Nhập"; tien = "PN-"; break;
                    case "TraHang": ten = "Trả"; tien = "DT-"; break;
                    case "DoiHang": ten = "Đổi"; tien = "DT-"; break;
                    case "HuyDon": ten = "Hủy đơn"; tien = "DH-"; break;
                    default: ten = "Điều chỉnh"; break;
                }
                return MaChungTu != null && tien.Length > 0 ? ten + " · " + tien + MaChungTu.Value.ToString("D4") : ten;
            }
        }
    }
}
