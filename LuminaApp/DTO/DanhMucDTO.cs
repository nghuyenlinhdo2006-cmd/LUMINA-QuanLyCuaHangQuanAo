namespace LuminaApp.DTO
{
    public enum LoaiDanhMuc { ThuongHieu, MauSac, KichCo }

    public class DanhMucDTO
    {
        public int Ma { get; set; }
        public string Ten { get; set; } = "";
        public int SoSanPham { get; set; }
        public int? MaNhaCungCap { get; set; }          // chỉ dùng cho thương hiệu
        public string TenNhaCungCap { get; set; } = "";
        public bool HoatDong { get; set; } = true;
    }
}
