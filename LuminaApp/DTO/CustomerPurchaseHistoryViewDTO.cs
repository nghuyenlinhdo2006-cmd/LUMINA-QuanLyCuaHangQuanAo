using System;
using System.Collections.Generic;

namespace LuminaApp.DTO
{
    public class CustomerOrderHistoryItemDTO
    {
        public int MaHoaDon { get; set; }
        public string MaHoaDonCode => $"HD{MaHoaDon:D5}";
        public DateTime NgayLap { get; set; }
        public string MoTaSanPham { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    public class CustomerPurchaseHistoryViewDTO
    {
        public int MaKhachHang { get; set; }
        public string MaKhachHangCode => $"KH{MaKhachHang:D3}";
        public string TenKhachHang { get; set; } = string.Empty;
        public string? TrangThaiKhachHang { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }

        public int TongDon { get; set; }
        public decimal TongChiTieu { get; set; }
        public int SoLanDoiTra { get; set; }

        public List<CustomerOrderHistoryItemDTO> DonHangs { get; set; } = new();
    }
}