using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class BaoCaoRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public BaoCaoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Các lớp rút gọn: chỉ chứa những cột cần thiết để tính toán trong bộ nhớ.
        private class HoaDonRutGon
        {
            public DateTime NgayLap { get; set; }
            public decimal TongTien { get; set; }
            public string TrangThai { get; set; } = "";
        }

        private class DieuChinhRutGon
        {
            public DateTime Ngay { get; set; }
            public decimal Tien { get; set; }
        }

        private class DongBanRutGon
        {
            public int MaBienThe { get; set; }
            public int SoLuong { get; set; }
        }

        private class DongDoiTraRutGon
        {
            public int MaBienTheTra { get; set; }
            public int SoLuongTra { get; set; }
            public int? MaBienTheDoi { get; set; }
            public int SoLuongDoi { get; set; }
        }

        private class TenBienTheRutGon
        {
            public int MaBienThe { get; set; }
            public string Ten { get; set; } = "";
        }

        private class TonRutGon
        {
            public string Mau { get; set; } = "";
            public string Co { get; set; } = "";
            public int SoLuongTon { get; set; }
        }

        // Lấy dữ liệu báo cáo trong khoảng ngày.
        // nhom: "Ngay" | "Thang" | "Nam" — cách gom cột biểu đồ doanh thu.
        public async Task<BaoCaoDTO> LayAsync(DateTime tuNgay, DateTime denNgay, string nhom)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                DateTime ngayBatDau = tuNgay.Date;
                DateTime ngayKetThuc = denNgay.Date.AddDays(1);   // mốc kết thúc (không gồm)

                BaoCaoDTO ketQua = new BaoCaoDTO();
                ketQua.TuNgay = ngayBatDau;
                ketQua.DenNgay = ngayKetThuc.AddDays(-1);

                // Hóa đơn trong kỳ
                List<HoaDonRutGon> danhSachHoaDon = await db.TblHoaDons
                    .Where(hd => hd.NgayLap >= ngayBatDau && hd.NgayLap < ngayKetThuc)
                    .Select(hd => new HoaDonRutGon { NgayLap = hd.NgayLap, TongTien = hd.TongTien, TrangThai = hd.TrangThai })
                    .ToListAsync();

                List<HoaDonRutGon> hoaDonHoanTat = new List<HoaDonRutGon>();
                int donHoanTat = 0;
                int donChoXacNhan = 0;
                int donDaHuy = 0;
                foreach (HoaDonRutGon hoaDon in danhSachHoaDon)
                {
                    if (hoaDon.TrangThai == "DaHoanTat")
                    {
                        hoaDonHoanTat.Add(hoaDon);
                        donHoanTat++;
                    }
                    else if (hoaDon.TrangThai == "ChoXacNhan")
                    {
                        donChoXacNhan++;
                    }
                    else if (hoaDon.TrangThai == "DaHuy")
                    {
                        donDaHuy++;
                    }
                }

                // Điều chỉnh từ đổi/trả: + khách trả thêm, - hoàn tiền (doanh thu thuần, Chương 2.1.9)
                List<DieuChinhRutGon> danhSachDieuChinh = await db.TblChiTietDoiTras
                    .Where(ct => ct.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                    .Where(ct => ct.MaPhieuDoiTraNavigation.NgayDoiTra >= ngayBatDau && ct.MaPhieuDoiTraNavigation.NgayDoiTra < ngayKetThuc)
                    .Select(ct => new DieuChinhRutGon
                    {
                        Ngay = ct.MaPhieuDoiTraNavigation.NgayDoiTra,
                        Tien = ct.DonGiaDoi * ct.SoLuongDoi - ct.DonGiaHoan * ct.SoLuongTra
                    })
                    .ToListAsync();

                decimal tongHoaDon = 0;
                foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
                {
                    tongHoaDon += hoaDon.TongTien;
                }
                decimal tongDieuChinh = 0;
                foreach (DieuChinhRutGon dieuChinh in danhSachDieuChinh)
                {
                    tongDieuChinh += dieuChinh.Tien;
                }

                ketQua.TongDoanhThu = tongHoaDon + tongDieuChinh;
                ketQua.DonHoanTat = donHoanTat;
                ketQua.DonChoXacNhan = donChoXacNhan;
                ketQua.DonDaHuy = donDaHuy;

                // Cột biểu đồ: luôn đủ mọi mốc trong kỳ, kể cả mốc không có doanh thu
                if (nhom == "Nam")
                {
                    int namCuoi = ngayKetThuc.AddDays(-1).Year;
                    for (int nam = ngayBatDau.Year; nam <= namCuoi; nam++)
                    {
                        decimal doanhThuNam = TongTheoNam(hoaDonHoanTat, danhSachDieuChinh, nam);
                        ketQua.BieuDo.Add(new DiemBieuDoDTO(nam.ToString(), doanhThuNam));
                    }
                }
                else if (nhom == "Thang")
                {
                    DateTime thang = new DateTime(ngayBatDau.Year, ngayBatDau.Month, 1);
                    while (thang < ngayKetThuc)
                    {
                        decimal doanhThuThang = TongTheoThang(hoaDonHoanTat, danhSachDieuChinh, thang);
                        ketQua.BieuDo.Add(new DiemBieuDoDTO(thang.ToString("MM/yy"), doanhThuThang));
                        thang = thang.AddMonths(1);
                    }
                }
                else
                {
                    DateTime ngay = ngayBatDau;
                    while (ngay < ngayKetThuc)
                    {
                        decimal doanhThuNgay = TongTheoNgay(hoaDonHoanTat, danhSachDieuChinh, ngay);
                        ketQua.BieuDo.Add(new DiemBieuDoDTO(ngay.ToString("dd/MM"), doanhThuNgay));
                        ngay = ngay.AddDays(1);
                    }
                }

                // Biến thể bán chạy = số bán thực tế: bán − đã trả/đổi đi + đổi sang (theo Màu - Cỡ)
                List<DongBanRutGon> danhSachBan = await (
                    from ct in db.TblChiTietBans
                    join hd in db.TblHoaDons on ct.MaHoaDon equals hd.MaHoaDon
                    where hd.TrangThai == "DaHoanTat" && hd.NgayLap >= ngayBatDau && hd.NgayLap < ngayKetThuc
                    select new DongBanRutGon { MaBienThe = ct.MaBienThe, SoLuong = ct.SoLuong })
                    .ToListAsync();

                List<DongDoiTraRutGon> danhSachDoiTra = await db.TblChiTietDoiTras
                    .Where(ct => ct.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                    .Where(ct => ct.MaPhieuDoiTraNavigation.NgayDoiTra >= ngayBatDau && ct.MaPhieuDoiTraNavigation.NgayDoiTra < ngayKetThuc)
                    .Select(ct => new DongDoiTraRutGon
                    {
                        MaBienTheTra = ct.MaBienTheTra,
                        SoLuongTra = ct.SoLuongTra,
                        MaBienTheDoi = ct.MaBienTheDoi,
                        SoLuongDoi = ct.SoLuongDoi
                    })
                    .ToListAsync();

                Dictionary<int, int> soLuongThucBan = new Dictionary<int, int>();
                foreach (DongBanRutGon dongBan in danhSachBan)
                {
                    CongSoLuong(soLuongThucBan, dongBan.MaBienThe, dongBan.SoLuong);
                }
                foreach (DongDoiTraRutGon dongDoiTra in danhSachDoiTra)
                {
                    CongSoLuong(soLuongThucBan, dongDoiTra.MaBienTheTra, -dongDoiTra.SoLuongTra);
                    if (dongDoiTra.MaBienTheDoi != null)
                    {
                        CongSoLuong(soLuongThucBan, dongDoiTra.MaBienTheDoi.Value, dongDoiTra.SoLuongDoi);
                    }
                }

                // Lấy tên "Sản phẩm · Màu / Cỡ" của các biến thể có phát sinh
                List<int> danhSachMaBienThe = soLuongThucBan.Keys.ToList();
                List<TenBienTheRutGon> danhSachTen = await db.TblBienThes
                    .Where(bt => danhSachMaBienThe.Contains(bt.MaBienThe))
                    .Select(bt => new TenBienTheRutGon
                    {
                        MaBienThe = bt.MaBienThe,
                        Ten = bt.MaSanPhamNavigation.TenSanPham + " · " + bt.MaMauSacNavigation.TenMauSac + " / " + bt.MaKichCoNavigation.TenKichCo
                    })
                    .ToListAsync();
                Dictionary<int, string> tenTheoMa = new Dictionary<int, string>();
                foreach (TenBienTheRutGon tenBienThe in danhSachTen)
                {
                    tenTheoMa[tenBienThe.MaBienThe] = tenBienThe.Ten;
                }

                // Chỉ giữ biến thể bán thực tế > 0, sắp theo số lượng giảm dần rồi theo tên, lấy 10
                List<BanChayBaoCaoDTO> danhSachBanChay = new List<BanChayBaoCaoDTO>();
                foreach (KeyValuePair<int, int> muc in soLuongThucBan)
                {
                    if (muc.Value > 0 && tenTheoMa.ContainsKey(muc.Key))
                    {
                        danhSachBanChay.Add(new BanChayBaoCaoDTO(tenTheoMa[muc.Key], muc.Value));
                    }
                }
                IOrderedEnumerable<BanChayBaoCaoDTO> banChayDaSapXep = danhSachBanChay
                    .OrderByDescending(banChay => banChay.SoLuong)
                    .ThenBy(banChay => banChay.SanPham);
                ketQua.BanChay = banChayDaSapXep.Take(10).ToList();

                // Tồn kho theo màu và cỡ (chỉ biến thể còn kinh doanh)
                ketQua.KichCo = await db.TblKichCos.OrderBy(co => co.MaKichCo).Select(co => co.TenKichCo).ToListAsync();

                List<TonRutGon> danhSachTon = await db.TblBienThes
                    .Where(bt => !bt.TrangThai.StartsWith("Ng"))
                    .Select(bt => new TonRutGon
                    {
                        Mau = bt.MaMauSacNavigation.TenMauSac,
                        Co = bt.MaKichCoNavigation.TenKichCo,
                        SoLuongTon = bt.SoLuongTon
                    })
                    .ToListAsync();

                IOrderedEnumerable<IGrouping<string, TonRutGon>> nhomTheoMau = danhSachTon
                    .GroupBy(dong => dong.Mau)
                    .OrderBy(nhomMau => nhomMau.Key);
                List<TonMauDTO> tonTheoMau = new List<TonMauDTO>();
                foreach (IGrouping<string, TonRutGon> nhomMau in nhomTheoMau)
                {
                    TonMauDTO tonMau = new TonMauDTO();
                    tonMau.MauSac = nhomMau.Key;
                    foreach (string tenCo in ketQua.KichCo)
                    {
                        int tongTheoCo = 0;
                        foreach (TonRutGon dong in nhomMau)
                        {
                            if (dong.Co == tenCo)
                            {
                                tongTheoCo += dong.SoLuongTon;
                            }
                        }
                        tonMau.TheoCo[tenCo] = tongTheoCo;
                    }
                    tonTheoMau.Add(tonMau);
                }
                ketQua.TonTheoMau = tonTheoMau;

                return ketQua;
            }
        }

        // Cộng thêm soLuong vào số bán thực tế của một biến thể (có thể là số âm).
        private static void CongSoLuong(Dictionary<int, int> soLuongTheoBienThe, int maBienThe, int soLuong)
        {
            int soLuongHienCo = 0;
            if (soLuongTheoBienThe.ContainsKey(maBienThe))
            {
                soLuongHienCo = soLuongTheoBienThe[maBienThe];
            }
            soLuongTheoBienThe[maBienThe] = soLuongHienCo + soLuong;
        }

        // Doanh thu thuần của một năm = hóa đơn hoàn tất + điều chỉnh đổi/trả.
        private static decimal TongTheoNam(List<HoaDonRutGon> hoaDonHoanTat, List<DieuChinhRutGon> dieuChinh, int nam)
        {
            decimal tong = 0;
            foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
            {
                if (hoaDon.NgayLap.Year == nam)
                {
                    tong += hoaDon.TongTien;
                }
            }
            foreach (DieuChinhRutGon muc in dieuChinh)
            {
                if (muc.Ngay.Year == nam)
                {
                    tong += muc.Tien;
                }
            }
            return tong;
        }

        // Doanh thu thuần của một tháng (thang là ngày mùng 1 của tháng đó).
        private static decimal TongTheoThang(List<HoaDonRutGon> hoaDonHoanTat, List<DieuChinhRutGon> dieuChinh, DateTime thang)
        {
            decimal tong = 0;
            foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
            {
                if (hoaDon.NgayLap.Year == thang.Year && hoaDon.NgayLap.Month == thang.Month)
                {
                    tong += hoaDon.TongTien;
                }
            }
            foreach (DieuChinhRutGon muc in dieuChinh)
            {
                if (muc.Ngay.Year == thang.Year && muc.Ngay.Month == thang.Month)
                {
                    tong += muc.Tien;
                }
            }
            return tong;
        }

        // Doanh thu thuần của một ngày.
        private static decimal TongTheoNgay(List<HoaDonRutGon> hoaDonHoanTat, List<DieuChinhRutGon> dieuChinh, DateTime ngay)
        {
            decimal tong = 0;
            foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
            {
                if (hoaDon.NgayLap.Date == ngay)
                {
                    tong += hoaDon.TongTien;
                }
            }
            foreach (DieuChinhRutGon muc in dieuChinh)
            {
                if (muc.Ngay.Date == ngay)
                {
                    tong += muc.Tien;
                }
            }
            return tong;
        }
    }
}
