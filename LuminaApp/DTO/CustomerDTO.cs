using System;
using System.Collections.Generic;
using System.Text;

namespace LuminaApp.DTO
{
    public class CustomerDTO
    {
        public int MaKhachHang { get; set; }

        public string TenKhachHang { get; set; } = string.Empty;

        public string SDT { get; set; }

        public string DiaChi { get; set; }

        public string Email { get; set; }

        public string TrangThai { get; set; } = "Hoạt động";
    }
}
