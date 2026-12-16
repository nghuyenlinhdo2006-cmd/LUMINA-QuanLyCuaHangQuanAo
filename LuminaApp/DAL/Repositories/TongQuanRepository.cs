using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class TongQuanRepository
    {
        public const int DinhMucTon = 5;

        private readonly DbContextOptions<AppDbContext> _options;

        public TongQuanRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Hóa đơn rút gọn (chỉ các cột cần để tính doanh thu theo kỳ).
        private class HoaDonRutGon
        {
            public DateTime NgayLap { get; set; }
            public decimal TongTien { get; set; }
            public string TrangThai { get; set; } = "";
        }

        // Lấy toàn bộ số liệu màn hình Tổng quan.
        // soNgay: số ngày của kỳ báo cáo (mặc định 7).
        public async Task<TongQuanDTO> LayAsync(int soNgay = 7)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                DateTime homNay = DateTime.Today;
                DateTime ngayMai = homNay.AddDays(1);

                // Doanh thu hôm nay = hóa đơn hoàn tất + điều chỉnh từ đổi/trả hoàn tất
                decimal doanhThuHoaDon = 0;
                IQueryable<TblHoaDon> hoaDonHomNay = db.TblHoaDons.Where(hd => hd.TrangThai == "DaHoanTat");
                hoaDonHomNay = hoaDonHomNay.Where(hd => hd.NgayLap >= homNay && hd.NgayLap < ngayMai);
                decimal? tongHoaDon = await hoaDonHomNay.SumAsync(hd => (decimal?)hd.TongTien);
                if (tongHoaDon != null)
                {
                    doanhThuHoaDon = tongHoaDon.Value;
                }

                decimal dieuChinhDoiTra = 0;
                IQueryable<TblChiTietDoiTra> chiTietDoiTraHomNay = db.TblChiTietDoiTras
                    .Where(ct => ct.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat");
                chiTietDoiTraHomNay = chiTietDoiTraHomNay
                    .Where(ct => ct.MaPhieuDoiTraNavigation.NgayDoiTra >= homNay && ct.MaPhieuDoiTraNavigation.NgayDoiTra < ngayMai);
                decimal? tongDieuChinh = await chiTietDoiTraHomNay
                    .SumAsync(ct => (decimal?)(ct.DonGiaDoi * ct.SoLuongDoi - ct.DonGiaHoan * ct.SoLuongTra));
                if (tongDieuChinh != null)
                {
                    dieuChinhDoiTra = tongDieuChinh.Value;
                }

                // Biến thể còn kinh doanh và tồn <= định mức (trạng thái ngừng đều bắt đầu bằng "Ng")
                IQueryable<TblBienThe> bienTheTonThap = db.TblBienThes.Where(bt => !bt.TrangThai.StartsWith("Ng"));
                bienTheTonThap = bienTheTonThap.Where(bt => bt.SoLuongTon > 0 && bt.SoLuongTon <= DinhMucTon);

                TongQuanDTO ketQua = new TongQuanDTO();
                ketQua.DoanhThuHomNay = doanhThuHoaDon + dieuChinhDoiTra;
                ketQua.DonChoXacNhan = await db.TblHoaDons.CountAsync(hd => hd.TrangThai == "ChoXacNhan");
                ketQua.PhieuDoiTraHomNay = await db.TblPhieuDoiTras.CountAsync(p => p.NgayDoiTra >= homNay && p.NgayDoiTra < ngayMai);
                ketQua.BienTheDuoiDinhMuc = await bienTheTonThap.CountAsync();

                // 10 đơn chờ xác nhận cũ nhất (khách lẻ nếu không có khách hàng)
                List<DonCanXuLyDTO> donCanXuLy = await (
                    from hd in db.TblHoaDons.Where(h => h.TrangThai == "ChoXacNhan")
                    join kh in db.TblKhachHangs on hd.MaKhachHang equals kh.MaKhachHang into nhomKhach
                    from khach in nhomKhach.DefaultIfEmpty()
                    orderby hd.NgayLap
                    select new DonCanXuLyDTO(hd.MaHoaDon, khach != null ? khach.TenKhachHang : "Khách lẻ", hd.NgayLap, hd.TongTien, hd.LoaiHoaDon))
                    .Take(10)
                    .ToListAsync();
                ketQua.DonCanXuLy = donCanXuLy;

                // 10 biến thể tồn thấp nhất
                List<TonThapDTO> tonThap = await (
                    from bt in bienTheTonThap
                    join sp in db.TblSanPhams on bt.MaSanPham equals sp.MaSanPham
                    join mau in db.TblMauSacs on bt.MaMauSac equals mau.MaMauSac
                    join co in db.TblKichCos on bt.MaKichCo equals co.MaKichCo
                    orderby bt.SoLuongTon, sp.TenSanPham
                    select new TonThapDTO(bt.MaBienThe, sp.TenSanPham, mau.TenMauSac, co.TenKichCo, bt.SoLuongTon))
                    .Take(10)
                    .ToListAsync();
                ketQua.TonThap = tonThap;

                // 10 hoạt động kho gần đây nhất
                List<HoatDongDTO> hoatDong = await (
                    from ls in db.TblLichSuKhos
                    join tk in db.TblTaiKhoans on ls.MaTaiKhoan equals tk.MaTaiKhoan
                    join bt in db.TblBienThes on ls.MaBienThe equals bt.MaBienThe
                    join sp in db.TblSanPhams on bt.MaSanPham equals sp.MaSanPham
                    orderby ls.NgayGiaoDich descending, ls.MaLichSuKho descending
                    select new HoatDongDTO(ls.NgayGiaoDich, tk.HoTen, ls.LoaiGiaoDich, sp.TenSanPham, ls.SoLuongThayDoi))
                    .Take(10)
                    .ToListAsync();
                ketQua.HoatDongGanDay = hoatDong;

                await DienSoLieuKyAsync(db, ketQua, soNgay);
                return ketQua;
            }
        }

        // Số liệu theo kỳ báo cáo: soNgay <= 31 thì tính theo ngày, lớn hơn thì 12 tháng gần nhất.
        // Điền doanh thu kỳ này/kỳ trước, số đơn, điểm biểu đồ, bán chạy, đơn gần đây vào ketQua.
        private static async Task DienSoLieuKyAsync(AppDbContext db, TongQuanDTO ketQua, int soNgay)
        {
            DateTime homNay = DateTime.Today;
            DateTime den = homNay.AddDays(1);                       // mốc kết thúc (không gồm)
            bool theoThang = soNgay > 31;

            DateTime tu;
            DateTime tuKyTruoc;
            if (theoThang)
            {
                tu = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-11);
                tuKyTruoc = tu.AddMonths(-12);
            }
            else
            {
                tu = den.AddDays(-soNgay);
                tuKyTruoc = tu.AddDays(-soNgay);
            }

            ketQua.TheoThang = theoThang;
            ketQua.TuNgay = tu;
            ketQua.DenNgay = homNay;

            // Lấy hóa đơn của cả kỳ này và kỳ trước (chỉ vài cột) để so sánh
            List<HoaDonRutGon> danhSachHoaDon = await db.TblHoaDons
                .Where(hd => hd.NgayLap >= tuKyTruoc && hd.NgayLap < den)
                .Select(hd => new HoaDonRutGon { NgayLap = hd.NgayLap, TongTien = hd.TongTien, TrangThai = hd.TrangThai })
                .ToListAsync();

            decimal doanhThuKy = 0;
            decimal doanhThuKyTruoc = 0;
            int soDonKy = 0;
            int soDonKyTruoc = 0;
            List<HoaDonRutGon> hoaDonHoanTat = new List<HoaDonRutGon>();
            foreach (HoaDonRutGon hoaDon in danhSachHoaDon)
            {
                if (hoaDon.NgayLap >= tu)
                {
                    soDonKy++;
                }
                else
                {
                    soDonKyTruoc++;
                }

                if (hoaDon.TrangThai == "DaHoanTat")
                {
                    hoaDonHoanTat.Add(hoaDon);
                    if (hoaDon.NgayLap >= tu)
                    {
                        doanhThuKy += hoaDon.TongTien;
                    }
                    else
                    {
                        doanhThuKyTruoc += hoaDon.TongTien;
                    }
                }
            }
            ketQua.DoanhThuKy = doanhThuKy;
            ketQua.DoanhThuKyTruoc = doanhThuKyTruoc;
            ketQua.SoDonKy = soDonKy;
            ketQua.SoDonKyTruoc = soDonKyTruoc;

            // Điểm biểu đồ: luôn đủ mọi ngày/tháng của kỳ, kể cả khi doanh thu bằng 0
            if (theoThang)
            {
                for (int i = 0; i < 12; i++)
                {
                    DateTime thang = tu.AddMonths(i);
                    decimal tongThang = 0;
                    foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
                    {
                        if (hoaDon.NgayLap.Year == thang.Year && hoaDon.NgayLap.Month == thang.Month)
                        {
                            tongThang += hoaDon.TongTien;
                        }
                    }
                    ketQua.BieuDo.Add(new DiemBieuDoDTO(thang.ToString("MM/yy"), tongThang));
                }
            }
            else
            {
                for (int i = 0; i < soNgay; i++)
                {
                    DateTime ngay = tu.AddDays(i);
                    decimal tongNgay = 0;
                    foreach (HoaDonRutGon hoaDon in hoaDonHoanTat)
                    {
                        if (hoaDon.NgayLap.Date == ngay.Date)
                        {
                            tongNgay += hoaDon.TongTien;
                        }
                    }
                    ketQua.BieuDo.Add(new DiemBieuDoDTO(ngay.ToString("dd/MM"), tongNgay));
                }
            }

            ketQua.SoSanPham = await db.TblSanPhams.CountAsync(sp => !sp.TrangThai.StartsWith("Ng"));
            ketQua.SoThuongHieu = await db.TblThuongHieus.CountAsync(th => !th.TrangThai.StartsWith("Ng"));

            // Top 3 sản phẩm bán chạy trong kỳ (chỉ hóa đơn hoàn tất)
            List<BanChayDTO> banChay = await (
                from ct in db.TblChiTietBans
                join hd in db.TblHoaDons on ct.MaHoaDon equals hd.MaHoaDon
                join bt in db.TblBienThes on ct.MaBienThe equals bt.MaBienThe
                join sp in db.TblSanPhams on bt.MaSanPham equals sp.MaSanPham
                join th in db.TblThuongHieus on sp.MaThuongHieu equals th.MaThuongHieu
                where hd.TrangThai == "DaHoanTat" && hd.NgayLap >= tu && hd.NgayLap < den
                group ct by new { sp.MaSanPham, sp.TenSanPham, th.TenThuongHieu } into nhom
                orderby nhom.Sum(chiTiet => chiTiet.SoLuong) descending
                select new BanChayDTO(nhom.Key.MaSanPham, nhom.Key.TenSanPham, nhom.Key.TenThuongHieu, nhom.Sum(chiTiet => chiTiet.SoLuong)))
                .Take(3)
                .ToListAsync();
            ketQua.BanChay = banChay;

            // 5 đơn gần đây nhất (khách lẻ nếu không có khách hàng)
            List<DonGanDayDTO> donGanDay = await (
                from hd in db.TblHoaDons
                join kh in db.TblKhachHangs on hd.MaKhachHang equals kh.MaKhachHang into nhomKhach
                from khach in nhomKhach.DefaultIfEmpty()
                orderby hd.NgayLap descending, hd.MaHoaDon descending
                select new DonGanDayDTO(hd.MaHoaDon, khach != null ? khach.TenKhachHang : "Khách lẻ", hd.NgayLap, hd.TongTien, hd.TrangThai))
                .Take(5)
                .ToListAsync();
            ketQua.DonGanDay = donGanDay;
        }
    }
}
