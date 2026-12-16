namespace LuminaApp.DTO
{
    public class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; } = "";
        public string HoTen { get; set; } = "";
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = "";
        public string? Email { get; set; }
        public string? Sdt { get; set; }
        public string TrangThai { get; set; } = "";

        public bool DangHoatDong => TrangThai == "Đang hoạt động";
    }

    public class VaiTroDTO
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = "";
        public override string ToString() => TenVaiTro;
    }
}
