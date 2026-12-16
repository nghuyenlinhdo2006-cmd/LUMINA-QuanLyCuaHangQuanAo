using System.Globalization;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Lấy dữ liệu chứng từ để in. Chỉ đọc, không thay đổi dữ liệu.
    public class ChungTuInRepository
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        private readonly DbContextOptions<AppDbContext> _options;

        public ChungTuInRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Định dạng số tiền kiểu Việt Nam, ví dụ "1.250.000 ₫".
        private static string Tien(decimal soTien)
        {
            return soTien.ToString("N0", Vi) + " ₫";
        }

        // Tên hiển thị của biến thể: "Tên sản phẩm (Màu/Cỡ)".
        private static string BienThe(TblBienThe bienThe)
        {
            return bienThe.MaSanPhamNavigation.TenSanPham + " (" + bienThe.MaMauSacNavigation.TenMauSac + "/" + bienThe.MaKichCoNavigation.TenKichCo + ")";
        }

        // Dữ liệu in hóa đơn bán hàng, kèm ghi chú các lần đổi hàng (nếu có).
        // Ném lỗi nếu không tìm thấy hóa đơn.
        public async Task<ChungTuInDTO> HoaDonAsync(int maHoaDon)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblHoaDon? hoaDon = await db.TblHoaDons.AsNoTracking()
                    .Include(hd => hd.MaKhachHangNavigation)
                    .Include(hd => hd.MaTaiKhoanNavigation)
                    .FirstOrDefaultAsync(hd => hd.MaHoaDon == maHoaDon);
                if (hoaDon == null)
                {
                    throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                }

                List<TblChiTietBan> danhSachChiTiet = await db.TblChiTietBans.AsNoTracking()
                    .Where(ct => ct.MaHoaDon == maHoaDon)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaSanPhamNavigation)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaMauSacNavigation)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaKichCoNavigation)
                    .ToListAsync();

                string trangThai;
                if (hoaDon.TrangThai == "DaHoanTat")
                {
                    trangThai = "Hoàn thành";
                }
                else if (hoaDon.TrangThai == "DaHuy")
                {
                    trangThai = "Đã hủy";
                }
                else
                {
                    trangThai = "Chờ xác nhận";
                }

                string tenKhachHang = "Khách lẻ";
                if (hoaDon.MaKhachHangNavigation != null)
                {
                    tenKhachHang = hoaDon.MaKhachHangNavigation.TenKhachHang;
                }

                ChungTuInDTO chungTu = new ChungTuInDTO
                {
                    TieuDe = "HÓA ĐƠN BÁN HÀNG",
                    MaChungTu = "DH-" + hoaDon.MaHoaDon.ToString("D4"),
                    Cot = new string[] { "STT", "Sản phẩm (màu/cỡ)", "SL", "Đơn giá", "Thành tiền" },
                    TyLeCot = new float[] { 0.07f, 0.45f, 0.08f, 0.19f, 0.21f },
                    CanPhai = new bool[] { false, false, true, true, true },
                    GhiChu = hoaDon.GhiChu
                };
                chungTu.ThongTin.Add(("Mã hóa đơn", chungTu.MaChungTu));
                chungTu.ThongTin.Add(("Ngày lập", hoaDon.NgayLap.ToString("dd/MM/yyyy HH:mm")));
                chungTu.ThongTin.Add(("Khách hàng", tenKhachHang));
                chungTu.ThongTin.Add(("Nhân viên bán", hoaDon.MaTaiKhoanNavigation.HoTen));
                chungTu.ThongTin.Add(("Trạng thái", trangThai));

                // Các dòng sản phẩm và tạm tính
                int soThuTu = 0;
                decimal tamTinh = 0;
                foreach (TblChiTietBan chiTiet in danhSachChiTiet)
                {
                    decimal thanhTien = chiTiet.SoLuong * chiTiet.DonGiaBan;
                    tamTinh += thanhTien;
                    soThuTu++;
                    chungTu.Dong.Add(new string[]
                    {
                        soThuTu.ToString(),
                        BienThe(chiTiet.MaBienTheNavigation),
                        chiTiet.SoLuong.ToString(),
                        Tien(chiTiet.DonGiaBan),
                        Tien(thanhTien)
                    });
                }
                chungTu.Tong.Add(("Tạm tính", Tien(tamTinh), false));
                if (hoaDon.GiamGia > 0)
                {
                    chungTu.Tong.Add(("Giảm giá", "-" + Tien(hoaDon.GiamGia), false));
                }
                chungTu.Tong.Add(("TỔNG THANH TOÁN", Tien(hoaDon.TongTien), true));

                // Hóa đơn gốc đã đổi hàng: ghi rõ đã đổi sản phẩm nào lấy sản phẩm nào
                List<TblPhieuDoiTra> danhSachPhieuDoi = await db.TblPhieuDoiTras.AsNoTracking()
                    .Where(p => p.MaHoaDon == maHoaDon && p.TrangThai == "DaHoanTat")
                    .OrderBy(p => p.NgayDoiTra)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaSanPhamNavigation)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaMauSacNavigation)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaKichCoNavigation)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaSanPhamNavigation)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaMauSacNavigation)
                    .Include(p => p.TblChiTietDoiTras).ThenInclude(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaKichCoNavigation)
                    .ToListAsync();

                foreach (TblPhieuDoiTra phieuDoi in danhSachPhieuDoi)
                {
                    string maPhieuDoi = "PD-" + phieuDoi.MaPhieuDoiTra.ToString("D4");
                    chungTu.GhiChuDoiHang.Add("Đã đổi hàng (" + maPhieuDoi + ", " + phieuDoi.NgayDoiTra.ToString("dd/MM/yyyy") + "):");

                    foreach (TblChiTietDoiTra chiTietDoi in phieuDoi.TblChiTietDoiTras)
                    {
                        string hangCu = chiTietDoi.SoLuongTra + " x " + BienThe(chiTietDoi.MaBienTheTraNavigation);
                        string hangMoi = "(không có)";
                        if (chiTietDoi.MaBienTheDoiNavigation != null)
                        {
                            hangMoi = chiTietDoi.SoLuongDoi + " x " + BienThe(chiTietDoi.MaBienTheDoiNavigation);
                        }
                        chungTu.GhiChuDoiHang.Add("Đổi " + hangCu + "  →  lấy " + hangMoi);
                    }

                    if (phieuDoi.TongTienHoan != 0)
                    {
                        if (phieuDoi.TongTienHoan > 0)
                        {
                            chungTu.GhiChuDoiHang.Add("Hoàn lại khách: " + Tien(phieuDoi.TongTienHoan));
                        }
                        else
                        {
                            chungTu.GhiChuDoiHang.Add("Khách trả thêm: " + Tien(-phieuDoi.TongTienHoan));
                        }
                    }
                }

                return chungTu;
            }
        }

        // Dữ liệu in phiếu nhập kho. Ném lỗi nếu không tìm thấy phiếu.
        public async Task<ChungTuInDTO> PhieuNhapAsync(int maPhieu)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblPhieuNhap? phieu = await db.TblPhieuNhaps.AsNoTracking()
                    .Include(p => p.MaNhaCungCapNavigation)
                    .Include(p => p.MaTaiKhoanNavigation)
                    .FirstOrDefaultAsync(p => p.MaPhieuNhap == maPhieu);
                if (phieu == null)
                {
                    throw new InvalidOperationException("Không tìm thấy phiếu nhập.");
                }

                List<TblChiTietPhieuNhap> danhSachChiTiet = await db.TblChiTietPhieuNhaps.AsNoTracking()
                    .Where(ct => ct.MaPhieuNhap == maPhieu)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaSanPhamNavigation)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaMauSacNavigation)
                    .Include(ct => ct.MaBienTheNavigation).ThenInclude(bt => bt.MaKichCoNavigation)
                    .ToListAsync();

                ChungTuInDTO chungTu = new ChungTuInDTO
                {
                    TieuDe = "PHIẾU NHẬP KHO",
                    MaChungTu = "PN-" + phieu.MaPhieuNhap.ToString("D4"),
                    Cot = new string[] { "STT", "Sản phẩm (màu/cỡ)", "SL nhập", "Đơn giá nhập", "Thành tiền" },
                    TyLeCot = new float[] { 0.07f, 0.42f, 0.10f, 0.20f, 0.21f },
                    CanPhai = new bool[] { false, false, true, true, true },
                    GhiChu = phieu.GhiChu
                };

                string trangThai = "Chờ xác nhận";
                if (phieu.TrangThai == "DaNhapKho")
                {
                    trangThai = "Hoàn thành (đã nhập kho)";
                }

                chungTu.ThongTin.Add(("Mã phiếu", chungTu.MaChungTu));
                chungTu.ThongTin.Add(("Ngày nhập", phieu.NgayNhap.ToString("dd/MM/yyyy")));
                chungTu.ThongTin.Add(("Nhà cung cấp", phieu.MaNhaCungCapNavigation.TenNhaCungCap));
                chungTu.ThongTin.Add(("Nhân viên lập", phieu.MaTaiKhoanNavigation.HoTen));
                chungTu.ThongTin.Add(("Trạng thái", trangThai));

                int soThuTu = 0;
                int tongSoLuong = 0;
                foreach (TblChiTietPhieuNhap chiTiet in danhSachChiTiet)
                {
                    tongSoLuong += chiTiet.SoLuongNhap;
                    soThuTu++;
                    chungTu.Dong.Add(new string[]
                    {
                        soThuTu.ToString(),
                        BienThe(chiTiet.MaBienTheNavigation),
                        chiTiet.SoLuongNhap.ToString(),
                        Tien(chiTiet.DonGiaNhap),
                        Tien(chiTiet.SoLuongNhap * chiTiet.DonGiaNhap)
                    });
                }
                chungTu.Tong.Add(("Tổng số lượng", tongSoLuong.ToString(), false));
                chungTu.Tong.Add(("TỔNG TIỀN NHẬP", Tien(phieu.TongTien), true));
                return chungTu;
            }
        }

        // Dữ liệu in phiếu đổi/trả hàng. Ném lỗi nếu không tìm thấy phiếu.
        public async Task<ChungTuInDTO> PhieuDoiTraAsync(int maPhieu)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblPhieuDoiTra? phieu = await db.TblPhieuDoiTras.AsNoTracking()
                    .Include(p => p.MaTaiKhoanNavigation)
                    .Include(p => p.MaHoaDonNavigation).ThenInclude(hd => hd.MaKhachHangNavigation)
                    .FirstOrDefaultAsync(p => p.MaPhieuDoiTra == maPhieu);
                if (phieu == null)
                {
                    throw new InvalidOperationException("Không tìm thấy phiếu đổi/trả.");
                }

                List<TblChiTietDoiTra> danhSachChiTiet = await db.TblChiTietDoiTras.AsNoTracking()
                    .Where(ct => ct.MaPhieuDoiTra == maPhieu)
                    .Include(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaSanPhamNavigation)
                    .Include(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaMauSacNavigation)
                    .Include(ct => ct.MaBienTheTraNavigation).ThenInclude(bt => bt.MaKichCoNavigation)
                    .Include(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaSanPhamNavigation)
                    .Include(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaMauSacNavigation)
                    .Include(ct => ct.MaBienTheDoiNavigation).ThenInclude(bt => bt!.MaKichCoNavigation)
                    .ToListAsync();

                string tieuDe = "PHIẾU TRẢ HÀNG";
                if (phieu.LoaiDoiTra == "DoiHang")
                {
                    tieuDe = "PHIẾU ĐỔI HÀNG";
                }

                string tenKhachHang = "Khách lẻ";
                if (phieu.MaHoaDonNavigation.MaKhachHangNavigation != null)
                {
                    tenKhachHang = phieu.MaHoaDonNavigation.MaKhachHangNavigation.TenKhachHang;
                }

                ChungTuInDTO chungTu = new ChungTuInDTO
                {
                    TieuDe = tieuDe,
                    MaChungTu = "PD-" + phieu.MaPhieuDoiTra.ToString("D4"),
                    Cot = new string[] { "Hàng trả lại", "SL", "Hàng đổi", "Chênh lệch" },
                    TyLeCot = new float[] { 0.36f, 0.07f, 0.36f, 0.21f },
                    CanPhai = new bool[] { false, true, false, true },
                    GhiChu = phieu.GhiChu
                };
                chungTu.ThongTin.Add(("Mã phiếu", chungTu.MaChungTu));
                chungTu.ThongTin.Add(("Hóa đơn gốc", "DH-" + phieu.MaHoaDon.ToString("D4")));
                chungTu.ThongTin.Add(("Ngày lập", phieu.NgayDoiTra.ToString("dd/MM/yyyy HH:mm")));
                chungTu.ThongTin.Add(("Khách hàng", tenKhachHang));
                chungTu.ThongTin.Add(("Nhân viên xử lý", phieu.MaTaiKhoanNavigation.HoTen));
                chungTu.ThongTin.Add(("Lý do", phieu.LyDo ?? ""));

                // Mỗi dòng: hàng trả, số lượng, hàng đổi, chênh lệch tiền (+ khách trả thêm, - cửa hàng hoàn)
                decimal tongChenhLech = 0;
                foreach (TblChiTietDoiTra chiTiet in danhSachChiTiet)
                {
                    decimal chenhLech = chiTiet.DonGiaDoi * chiTiet.SoLuongDoi - chiTiet.DonGiaHoan * chiTiet.SoLuongTra;
                    tongChenhLech += chenhLech;

                    string hangTra = "";
                    string soLuongTra = "";
                    if (chiTiet.SoLuongTra != 0)
                    {
                        hangTra = BienThe(chiTiet.MaBienTheTraNavigation);
                        soLuongTra = chiTiet.SoLuongTra.ToString();
                    }

                    string hangDoi = "—";
                    if (chiTiet.MaBienTheDoiNavigation != null)
                    {
                        hangDoi = BienThe(chiTiet.MaBienTheDoiNavigation);
                    }

                    string chenhLechHienThi = Tien(chenhLech);
                    if (chenhLech > 0)
                    {
                        chenhLechHienThi = "+" + chenhLechHienThi;
                    }

                    chungTu.Dong.Add(new string[] { hangTra, soLuongTra, hangDoi, chenhLechHienThi });
                }

                string nhanTong;
                if (tongChenhLech > 0)
                {
                    nhanTong = "KHÁCH THANH TOÁN THÊM";
                }
                else if (tongChenhLech < 0)
                {
                    nhanTong = "CỬA HÀNG HOÀN LẠI KHÁCH";
                }
                else
                {
                    nhanTong = "CHÊNH LỆCH";
                }
                chungTu.Tong.Add((nhanTong, Tien(Math.Abs(tongChenhLech)), true));
                return chungTu;
            }
        }
    }
}
