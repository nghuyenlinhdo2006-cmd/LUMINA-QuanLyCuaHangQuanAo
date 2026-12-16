namespace LuminaApp.DTO
{
    public class TongQuanDTO
    {
        // --- Số liệu trong ngày (giữ lại cho các nơi khác dùng) ---
        public decimal DoanhThuHomNay { get; set; }
        public int DonChoXacNhan { get; set; }
        public int PhieuDoiTraHomNay { get; set; }
        public int BienTheDuoiDinhMuc { get; set; }
        public List<DonCanXuLyDTO> DonCanXuLy { get; set; } = new List<DonCanXuLyDTO>();
        public List<TonThapDTO> TonThap { get; set; } = new List<TonThapDTO>();
        public List<HoatDongDTO> HoatDongGanDay { get; set; } = new List<HoatDongDTO>();

        // --- Số liệu theo kỳ báo cáo (trang Tổng quan) ---
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }          // ngày cuối của kỳ (đã gồm)
        public bool TheoThang { get; set; }            // true: biểu đồ gom theo tháng
        public decimal DoanhThuKy { get; set; }
        public decimal DoanhThuKyTruoc { get; set; }
        public int SoDonKy { get; set; }
        public int SoDonKyTruoc { get; set; }
        public int SoSanPham { get; set; }
        public int SoThuongHieu { get; set; }
        public List<DiemBieuDoDTO> BieuDo { get; set; } = new List<DiemBieuDoDTO>();
        public List<BanChayDTO> BanChay { get; set; } = new List<BanChayDTO>();
        public List<DonGanDayDTO> DonGanDay { get; set; } = new List<DonGanDayDTO>();
    }

    public record DonCanXuLyDTO(int MaHoaDon, string KhachHang, DateTime NgayLap, decimal TongTien, string LoaiHoaDon);
    public record TonThapDTO(int MaBienThe, string SanPham, string MauSac, string KichCo, int SoLuongTon);
    public record HoatDongDTO(DateTime Ngay, string NhanVien, string LoaiGiaoDich, string SanPham, int SoLuongThayDoi);

    public record DiemBieuDoDTO(string Nhan, decimal GiaTri);
    public record BanChayDTO(int MaSanPham, string TenSanPham, string ThuongHieu, int SoLuong);
    public record DonGanDayDTO(int MaHoaDon, string KhachHang, DateTime NgayLap, decimal TongTien, string TrangThai);
}
