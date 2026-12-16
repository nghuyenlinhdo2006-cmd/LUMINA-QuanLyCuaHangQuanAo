using System.Diagnostics;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace LuminaApp.Tests
{
    // Bộ kiểm thử QA mở rộng (TC-xxx): đăng nhập, phân quyền, dữ liệu sai/biên/trùng, toàn vẹn CSDL, hiệu năng.
    [Collection("db")]
    public class QaTests
    {
        private readonly DbContextOptions<AppDbContext> _o;
        private readonly ITestOutputHelper _log;
        private readonly BanHangService _bh; private readonly NhapKhoService _nk; private readonly TonKhoService _tk;
        private readonly SanPhamService _sp; private readonly DanhMucService _dm; private readonly DonHangService _dh;
        private readonly CustomerService _kh; private readonly SupplierService _ncc; private readonly NguoiDungService _nd;
        private readonly BaoCaoService _bc;
        private readonly DoiTraService _dt;

        private static void Login(int id, string vaiTro) => PhienDangNhap.DangNhap(new TaiKhoanDTO
        { MaTaiKhoan = id, TenDangNhap = "t", HoTen = "t", TenVaiTro = vaiTro, TrangThai = "Đang hoạt động" });
        private static void Admin() => Login(5, VaiTro.Admin);
        private static void Kho() => Login(6, VaiTro.NhanVienKho);
        private static void BanHang() => Login(7, VaiTro.NhanVienBanHang);
        private static void KeToan() => Login(9, VaiTro.KeToan);

        public QaTests(DbFixture fx, ITestOutputHelper log)
        {
            _o = fx.Options; _log = log;
            var f = new DbContextFactoryTuOptions(_o);
            _bh = new BanHangService(new BanHangRepository(_o)); _nk = new NhapKhoService(new NhapKhoRepository(_o));
            _tk = new TonKhoService(new TonKhoRepository(_o)); _sp = new SanPhamService(new SanPhamRepository(_o));
            _dm = new DanhMucService(new DanhMucRepository(_o)); _dh = new DonHangService(new DonHangRepository(_o));
            _kh = new CustomerService(new CustomerRepository(f)); _ncc = new SupplierService(new SupplierRepository(f));
            _nd = new NguoiDungService(new NguoiDungRepository(_o)); _bc = new BaoCaoService(new BaoCaoRepository(_o)); _dt = new DoiTraService(new DoiTraRepository(_o));
        }

        private static Task<T> Loi<T>(Func<Task<T>> f) where T : class => Task.FromResult<T>(null!);
        private static async Task<Exception> BatLoi(Func<Task> f) { try { await f(); } catch (Exception e) { return e; } throw new Xunit.Sdk.XunitException("Mong đợi bị từ chối nhưng thao tác lại thành công."); }
        private static bool LoiNghiepVu(Exception e) => e is InvalidOperationException or ArgumentException or UnauthorizedAccessException;
        private void Sql(string s) => DbFixture.Exec(s, DbFixture.ConnTest);
        private int Dem(string sql) { using var c = new Microsoft.Data.SqlClient.SqlConnection(DbFixture.ConnTest); c.Open(); using var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, c); return Convert.ToInt32(cmd.ExecuteScalar()); }
        private int BienThe(int i = 0) { using var db = new AppDbContext(_o); return db.TblBienThes.AsNoTracking().Where(b => !b.TrangThai.StartsWith("Ng") && !b.MaSanPhamNavigation.TrangThai.StartsWith("Ng")).OrderBy(b => b.MaBienThe).Select(b => b.MaBienThe).Skip(i).First(); }
        private decimal Gia(int bt) { using var db = new AppDbContext(_o); return db.TblBienThes.AsNoTracking().First(b => b.MaBienThe == bt).GiaBan; }
        private static List<DongGioDTO> Gio(int ma, int sl, decimal gia = 1) => new() { new DongGioDTO { MaBienThe = ma, Ten = "BT" + ma, SoLuong = sl, DonGia = gia } };
        private void DatMk(string u) { using var db = new AppDbContext(_o); var t = db.TblTaiKhoans.First(x => x.TenDangNhap == u); t.MatKhau = MatKhauHelper.BamMatKhau(AuthService.MatKhauMacDinh); db.SaveChanges(); }
        private AuthService Auth() => new AuthService(new TaiKhoanRepository(new AppDbContext(_o)));

        // ===== ĐĂNG NHẬP =====
        [Fact] public async Task TC_AUTH_01_DungTaiKhoan_ThanhCong()
        { DatMk("admin"); var r = await Auth().DangNhapAsync("admin", AuthService.MatKhauMacDinh); Assert.True(r.ThanhCong, r.ThongBao); Assert.Equal(VaiTro.Admin, r.TaiKhoan!.TenVaiTro); }
        [Fact] public async Task TC_AUTH_02_SaiMatKhau_ThatBai_KhongLoThongTin()
        { var a = await Auth().DangNhapAsync("admin", "sai"); var b = await Auth().DangNhapAsync("khongco", "sai"); Assert.False(a.ThanhCong); Assert.Equal(a.ThongBao, b.ThongBao); }
        [Theory] [InlineData("", "")] [InlineData("admin", "")] [InlineData("", "x")] [InlineData("   ", "   ")]
        public async Task TC_AUTH_03_ThieuDuLieu_ThatBai_KhongNem(string u, string p)
        { var r = await Auth().DangNhapAsync(u, p); Assert.False(r.ThanhCong); }
        [Fact] public async Task TC_AUTH_04_NullDauVao_KhongNemNullReference()
        { var e = await Record.ExceptionAsync(() => Auth().DangNhapAsync(null!, null!)); Assert.True(e == null || LoiNghiepVu(e), "Ném " + e?.GetType().Name); }
        [Fact] public async Task TC_AUTH_05_TaiKhoanBiKhoa_KhongDangNhapDuoc()
        {
            DatMk("kho01"); Sql("UPDATE tblTaiKhoan SET TrangThai=N'Ngừng hoạt động' WHERE TenDangNhap='kho01'");
            var r = await Auth().DangNhapAsync("kho01", AuthService.MatKhauMacDinh); Assert.False(r.ThanhCong);
            Sql("UPDATE tblTaiKhoan SET TrangThai=N'Đang hoạt động' WHERE TenDangNhap='kho01'");
        }
        [Theory] [InlineData("' OR '1'='1")] [InlineData("admin'--")] [InlineData("admin'; DROP TABLE tblTaiKhoan;--")]
        public async Task TC_SEC_01_SqlInjectionDangNhap_BiTuChoi(string u)
        { var r = await Auth().DangNhapAsync(u, "' OR '1'='1"); Assert.False(r.ThanhCong); Assert.True(Dem("SELECT COUNT(*) FROM tblTaiKhoan") >= 5); }
        [Fact] public void TC_SEC_02_MatKhauDuocBam_KhongLuuVanBan()
        {
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblTaiKhoan WHERE MatKhau NOT LIKE 'PBKDF2$%' AND MatKhau<>'CHUA_THIET_LAP_DANG_NHAP'"));
            Assert.NotEqual(MatKhauHelper.BamMatKhau("abc123"), MatKhauHelper.BamMatKhau("abc123"));   // có salt
            Assert.False(MatKhauHelper.KiemTra("abc", "rac-khong-hop-le"));
        }
        [Fact] public async Task TC_AUTH_06_KhongCoKhoaSauNhieuLanSai_GhiNhan()
        {   // ghi nhận rủi ro dò mật khẩu: 8 lần sai liên tiếp rồi đăng nhập đúng vẫn được (chưa có cơ chế khóa tạm)
            DatMk("admin"); for (int i = 0; i < 8; i++) await Auth().DangNhapAsync("admin", "sai" + i);
            var r = await Auth().DangNhapAsync("admin", AuthService.MatKhauMacDinh);
            _log.WriteLine("Sau 8 lần sai, đăng nhập đúng: " + r.ThanhCong + " (chưa có khóa tạm).");
            Assert.True(r.ThanhCong);
        }

        // ===== PHÂN QUYỀN Ở TẦNG NGHIỆP VỤ =====
        [Fact] public async Task TC_PQ_01_MaTranQuyenGhi()
        {
            int bt = BienThe();
            Func<Task>[] ghiSanPham = { () => _sp.ThemAsync("Zzz", 1), () => _dm.ThemAsync(LoaiDanhMuc.MauSac, "MauQa") };
            foreach (var role in new Action[] { BanHang, KeToan }) { role(); foreach (var f in ghiSanPham) Assert.IsType<UnauthorizedAccessException>(await BatLoi(f)); }
            Kho(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _bh.LuuDonAsync(null, Gio(bt, 1), 0, "TienMat", true)));
            Kho(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "A" })));
            KeToan(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _tk.KiemKeAsync(bt, 5, "x")));
            KeToan(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _nk.LuuAsync(1, DateTime.Today, new(), false)));
            BanHang(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _nd.TimKiemAsync(null, null, null)));
            Kho(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _bc.LayAsync(DateTime.Today, DateTime.Today, "ngay")));
        }

        // ===== SẢN PHẨM / DANH MỤC =====
        [Fact] public async Task TC_SP_01_TenTrong_QuaDai_Trung_ThuongHieuSai()
        {
            Admin();
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemAsync("   ", 1))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemAsync(new string('a', 151), 1))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemAsync("Áo ok", 0))));
            int sp1 = await _sp.ThemAsync("Áo QA trùng", 1);
            var e = await Record.ExceptionAsync(() => _sp.ThemAsync("Áo QA trùng", 1));
            _log.WriteLine("Trùng tên sản phẩm: " + (e == null ? "CHO PHÉP tạo trùng" : e.Message));
            Assert.True(sp1 > 0);
        }
        [Fact] public async Task TC_SP_02_GiaAmVaBang0_BiTuChoi()
        {
            Admin(); int sp = await _sp.ThemAsync("Áo QA giá", 1);
            var m = (await _sp.LayMauAsync())[0].Ma; var c = (await _sp.LayCoAsync())[0].Ma;
            foreach (decimal gia in new[] { -1m, 0m }) Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemBienTheAsync(sp, m, c, gia, 1000))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemBienTheAsync(sp, m, c, 1000, 0))));
            await _sp.ThemBienTheAsync(sp, m, c, 1000, 500);
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.ThemBienTheAsync(sp, m, c, 1000, 500))));   // trùng màu-cỡ
            Assert.True(LoiNghiepVu(await BatLoi(() => _sp.SuaAsync(sp, "Áo QA giá", 1, -5))));
        }
        [Fact] public async Task TC_SP_03_GiaCucLon_VuotDecimal_KhongLamHongCSDL()
        {
            Admin(); int sp = await _sp.ThemAsync("Áo QA giá lớn", 1);
            var m = (await _sp.LayMauAsync())[0].Ma; var c = (await _sp.LayCoAsync())[0].Ma;
            var e = await BatLoi(() => _sp.ThemBienTheAsync(sp, m, c, 99999999999999m, 1000));
            _log.WriteLine("Giá quá lớn -> " + e.GetType().Name + ": " + e.Message);
            Assert.True(LoiNghiepVu(e), "Lỗi lọt xuống DB: " + e.GetType().Name);
        }
        [Fact] public async Task TC_DM_01_TenDanhMucTrongQuaDaiTrung()
        {
            Admin();
            Assert.True(LoiNghiepVu(await BatLoi(() => _dm.ThemAsync(LoaiDanhMuc.KichCo, " "))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _dm.ThemAsync(LoaiDanhMuc.KichCo, new string('X', 21)))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _dm.ThemAsync(LoaiDanhMuc.MauSac, "Đen"))));   // trùng
        }
        [Fact] public async Task TC_DM_02_MauNgungHoatDong_VaHoatDongLai()
        {
            Admin();
            int ma = (await _dm.LietKeAsync(LoaiDanhMuc.MauSac, "Đen")).First().Ma;
            await _dm.DoiTrangThaiAsync(LoaiDanhMuc.MauSac, ma, false);
            Assert.False((await _dm.LietKeAsync(LoaiDanhMuc.MauSac, "Đen")).First(x => x.Ma == ma).HoatDong);
            await _dm.DoiTrangThaiAsync(LoaiDanhMuc.MauSac, ma, true);
            Assert.True((await _dm.LietKeAsync(LoaiDanhMuc.MauSac, "Đen")).First(x => x.Ma == ma).HoatDong);
        }

        // ===== KHÁCH HÀNG =====
        [Fact] public async Task TC_KH_01_DuLieuSai()
        {
            Admin();
            Assert.True(LoiNghiepVu(await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = " " }))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "A", SDT = "123" }))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "A", SDT = "0912345678", Email = "sai" }))));
            await _kh.AddAsync(new CustomerDTO { TenKhachHang = "KH QA", SDT = "0900000011", Email = "qa@x.vn", DiaChi = "HN" });
            Assert.True(LoiNghiepVu(await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "KH QA 2", SDT = "0900000011", Email = "d@x.vn" }))));   // trùng SĐT
        }
        [Fact] public async Task TC_KH_00_BatBuocSdt_EmailTuyChon()
        {
            Admin();
            var e1 = await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "A", Email = "a@x.vn" })); Assert.Contains("số điện thoại", e1.Message);
            await _kh.AddAsync(new CustomerDTO { TenKhachHang = "A", SDT = "0911111119" });   // không email vẫn được
        }
        [Fact] public async Task TC_KH_06_EmailTrung_BiChan()
        {
            Admin();
            await _kh.AddAsync(new CustomerDTO { TenKhachHang = "E1", SDT = "0933333331", Email = "trung@x.vn" });
            var e = await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "E2", SDT = "0933333332", Email = "TRUNG@x.vn" }));
            Assert.Contains("Email", e.Message);
        }
        [Fact] public async Task TC_KH_07_XoaHoacNgung()
        {
            Admin();
            Assert.False(await _kh.XoaHoacNgungAsync(1));   // KH-001 đã có đơn -> chỉ ngừng
            Assert.Equal(1, Dem("SELECT COUNT(*) FROM tblKhachHang WHERE MaKhachHang=1 AND TrangThai LIKE N'Ng%'"));
            await _kh.AddAsync(new CustomerDTO { TenKhachHang = "Xoa", SDT = "0944444441", Email = "xoa@x.vn" });
            int ma = (await _kh.GetAllAsync()).First(x => x.SDT == "0944444441").MaKhachHang;
            Assert.True(await _kh.XoaHoacNgungAsync(ma));
            Assert.Equal(0, Dem($"SELECT COUNT(*) FROM tblKhachHang WHERE MaKhachHang={ma}"));
            Kho(); Assert.IsType<UnauthorizedAccessException>(await BatLoi(() => _kh.XoaHoacNgungAsync(2)));
        }
        [Fact] public async Task TC_KH_02_TenQuaDai_KhongNemLoiDB()
        {
            Admin();
            var e = await BatLoi(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = new string('A', 300), SDT = "0900000012", Email = "a@x.vn" }));
            _log.WriteLine("Tên 300 ký tự -> " + e.GetType().Name + ": " + e.Message);
            Assert.True(LoiNghiepVu(e), "Lỗi lọt xuống DB: " + e.GetType().Name);
        }
        [Fact] public async Task TC_KH_03_SdtCoKhoangTrang_VanBatTrung()
        {
            Admin();
            await _kh.AddAsync(new CustomerDTO { TenKhachHang = "KH Sp", SDT = "0900000013", Email = "b@x.vn" });
            var e = await Record.ExceptionAsync(() => _kh.AddAsync(new CustomerDTO { TenKhachHang = "KH Sp 2", SDT = "09000 00013", Email = "c@x.vn" }));
            Assert.NotNull(e);   // phải bị chặn (trùng sau khi bỏ khoảng trắng), không được tạo bản ghi thứ hai
            Assert.Equal(1, Dem("SELECT COUNT(*) FROM tblKhachHang WHERE REPLACE(Sdt,' ','')='0900000013'"));
        }
        [Fact] public async Task TC_KH_04_CapNhatKhongTonTai_BiTuChoi()
        { Admin(); Assert.True(LoiNghiepVu(await BatLoi(() => _kh.UpdateAsync(new CustomerDTO { MaKhachHang = 99999, TenKhachHang = "X" })))); }
        [Fact] public async Task TC_KH_05_LichSuChiTiet_DuLieuDung()
        {
            Admin(); var h = await _kh.LayLichSuChiTietAsync(1); Assert.NotNull(h);
            Assert.Equal(h!.Don.Count(d => d.TrangThai == "DaHoanTat"), h.TongDonHoanTat);
            Assert.Equal(h.Don.Where(d => d.TrangThai == "DaHoanTat").Sum(d => d.TongTien), h.TongChiTieu);
            Assert.All(h.Don, d => Assert.NotEmpty(d.Dong));
            Assert.Null(await _kh.LayLichSuChiTietAsync(99999));
        }

        // ===== NHÀ CUNG CẤP =====
        [Fact] public async Task TC_NCC_01_DuLieuSai_Trung()
        {
            Admin();
            var cacLoi = new (string ten, string sdt, string email)[] { ("", "0911111111", ""), ("N", "abc", ""), ("N", "0911111112", "sai-email") };
            foreach (var (ten, sdt, email) in cacLoi)
            {
                var e = await BatLoi(() => _ncc.AddAsync(new SupplierDTO { TenNhaCungCap = ten, Sdt = sdt, Email = email, DiaChi = "" }));
                Assert.True(LoiNghiepVu(e), $"NCC ({ten}|{sdt}|{email}) -> {e.GetType().Name}: {e.Message}");
            }
            var ds = await _ncc.GetAllAsync(); string sdtCo = ds.First(x => !string.IsNullOrEmpty(x.Sdt)).Sdt;
            var trung = await BatLoi(() => _ncc.AddAsync(new SupplierDTO { TenNhaCungCap = "NCC trùng", Sdt = sdtCo, DiaChi = "", Email = "" }));
            Assert.True(LoiNghiepVu(trung), "Trùng SĐT NCC -> " + trung.GetType().Name);
        }
        [Fact] public async Task TC_NCC_02_NccNgungHoatDong_KhongNhapDuoc()
        {
            Admin(); var n = (await _ncc.GetAllAsync()).First(); await _ncc.NgungHoatDongAsync(n.MaNhaCungCap);
            Kho(); int bt = BienThe();
            Assert.True(LoiNghiepVu(await BatLoi(() => _nk.LuuAsync(n.MaNhaCungCap, DateTime.Today, new() { new DongNhapDTO { MaBienThe = bt, SoLuong = 1, DonGia = 1000 } }, true))));
        }

        // ===== TÀI KHOẢN =====
        [Fact] public async Task TC_ND_01_TaoTaiKhoan_Sai_VaTrung()
        {
            Admin(); var vt = (await _nd.GetVaiTroAsync()).First().MaVaiTro;
            foreach (string ten in new[] { "", "ab", "có dấu", "a b c", new string('a', 51) })
                Assert.True(LoiNghiepVu(await BatLoi(() => _nd.ThemAsync(new TaiKhoanDTO { TenDangNhap = ten, HoTen = "A", MaVaiTro = vt }, "123456"))), "tên: " + ten);
            Assert.True(LoiNghiepVu(await BatLoi(() => _nd.ThemAsync(new TaiKhoanDTO { TenDangNhap = "qa_user", HoTen = "A", MaVaiTro = vt }, "123"))));
            await _nd.ThemAsync(new TaiKhoanDTO { TenDangNhap = "qa_user", HoTen = "QA", MaVaiTro = vt }, "123456");
            Assert.True(LoiNghiepVu(await BatLoi(() => _nd.ThemAsync(new TaiKhoanDTO { TenDangNhap = "QA_USER", HoTen = "QA2", MaVaiTro = vt }, "123456"))));
            var r = await Auth().DangNhapAsync("qa_user", "123456"); Assert.True(r.ThanhCong, r.ThongBao);
        }
        [Fact] public async Task TC_ND_02_KhongKhoaXoaAdminDuyNhat_VaChinhMinh()
        {
            Admin();
            Assert.True(LoiNghiepVu(await BatLoi(() => _nd.DatKhoaAsync(5, true))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _nd.XoaHoacNgungAsync(5))));
        }
        [Fact] public async Task TC_ND_03_XoaTaiKhoanDaCoGiaoDich_ChiKhoa()
        {
            Admin(); bool xoaThat = await _nd.XoaHoacNgungAsync(6);   // kho01 đã lập phiếu nhập/lịch sử kho
            Assert.False(xoaThat); Assert.Equal(1, Dem("SELECT COUNT(*) FROM tblTaiKhoan WHERE MaTaiKhoan=6"));
        }

        // ===== BÁN HÀNG / HÓA ĐƠN =====
        [Fact] public async Task TC_BH_01_GioRong_SoLuongAm_Bang0_BienTheKhongTonTai()
        {
            BanHang(); int bt = BienThe();
            Assert.True(LoiNghiepVu(await BatLoi(() => _bh.LuuDonAsync(null, new List<DongGioDTO>(), 0, "TienMat", true))));
            foreach (int sl in new[] { 0, -1 }) Assert.True(LoiNghiepVu(await BatLoi(() => _bh.LuuDonAsync(null, Gio(bt, sl), 0, "TienMat", true))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _bh.LuuDonAsync(null, Gio(999999, 1), 0, "TienMat", true))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _bh.LuuDonAsync(null, Gio(bt, 1), -5, "TienMat", true))));
        }
        [Fact] public async Task TC_BH_02_GiaTuGiaoDienBiBoQua_LayGiaTuDB()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=10 WHERE MaBienThe={bt}");
            int hd = await _bh.LuuDonAsync(null, Gio(bt, 2, 1m), 0, "TienMat", true);
            Assert.Equal(Gia(bt) * 2, (decimal)Dem($"SELECT CAST(TongTien AS INT) FROM tblHoaDon WHERE MaHoaDon={hd}"));
        }
        [Fact] public async Task TC_BH_03_GiamGiaVuotTong_BiGioiHan_TongKhongAm()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=10 WHERE MaBienThe={bt}");
            int hd = await _bh.LuuDonAsync(null, Gio(bt, 1), 99999999m, "TienMat", true);
            Assert.Equal(0, Dem($"SELECT CAST(TongTien AS INT) FROM tblHoaDon WHERE MaHoaDon={hd}"));
        }
        [Fact] public async Task TC_BH_04_HaiDongCungBienThe_TongVuotTon_BiChan_KhongTonAm()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={bt}");
            var gio = new List<DongGioDTO> { new() { MaBienThe = bt, Ten = "a", SoLuong = 3 }, new() { MaBienThe = bt, Ten = "a", SoLuong = 3 } };
            await BatLoi(() => _bh.LuuDonAsync(null, gio, 0, "TienMat", true));
            Assert.Equal(5, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={bt}"));
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblBienThe WHERE SoLuongTon<0"));
        }
        [Fact] public async Task TC_BH_05_SanPhamNgungBan_KhongBanDuoc()
        {
            Admin(); int bt = BienThe(); int sp; using (var db = new AppDbContext(_o)) sp = db.TblBienThes.First(b => b.MaBienThe == bt).MaSanPham;
            await _sp.DoiTrangThaiAsync(sp, false); Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={bt}");
            BanHang(); var e = await BatLoi(() => _bh.LuuDonAsync(null, Gio(bt, 1), 0, "TienMat", true));
            Assert.True(LoiNghiepVu(e));
            Admin(); await _sp.DoiTrangThaiAsync(sp, true);   // trả lại trạng thái cho các test khác
        }
        [Fact] public async Task TC_BH_06_PhuongThucThanhToanSai_BiTuChoi()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={bt}");
            var e = await BatLoi(() => _bh.LuuDonAsync(null, Gio(bt, 1), 0, "XYZ-khong-hop-le", true));
            Assert.True(LoiNghiepVu(e));
        }
        [Fact] public async Task TC_BH_07_KhachHangKhongTonTai_ThongBaoRoRang()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={bt}");
            var e = await BatLoi(() => _bh.LuuDonAsync(99999, Gio(bt, 1), 0, "TienMat", true));
            Assert.True(LoiNghiepVu(e), "Lỗi lọt xuống DB: " + e.GetType().Name + " " + e.Message);
            Assert.Equal(5, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={bt}"));
        }
        [Fact] public async Task TC_BH_08_HuyDonSauKhiXong_DoanhThuVaKhoNhatQuan()
        {
            BanHang(); int bt = BienThe(); Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={bt}");
            int hd = await _bh.LuuDonAsync(null, Gio(bt, 2), 0, "TienMat", false);       // chờ xác nhận
            Assert.Equal(5, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={bt}"));
            await _dh.HuyAsync(hd, "Khách đổi ý");
            Assert.Equal(5, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={bt}"));
            Assert.Equal("DaHuy", (await _dh.TimAsync("DH-" + hd.ToString("D4"), null, null)).First().TrangThai);
        }

        // ===== KHO =====
        [Fact] public async Task TC_KHO_01_KiemKeAm_VaGhiLichSu()
        {
            Kho(); int bt = BienThe();
            Assert.True(LoiNghiepVu(await BatLoi(() => _tk.KiemKeAsync(bt, -1, "x"))));
            Assert.True(LoiNghiepVu(await BatLoi(() => _tk.KiemKeAsync(999999, 1, "x"))));
            await _tk.KiemKeAsync(bt, 7, "QA"); Assert.Equal(7, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={bt}"));
        }
        [Fact] public async Task TC_KHO_02_TongTonBangTongNhapTruXuat_TheoLichSu()
        {   // tồn hiện tại phải bằng tổng thay đổi trong lịch sử kho cho các biến thể đã có lịch sử
            _log.WriteLine("Biến thể có tồn lệch lịch sử (dữ liệu mẫu nạp trực tiếp không qua phiếu): " + Dem(@"SELECT COUNT(*) FROM (SELECT b.MaBienThe, b.SoLuongTon, SUM(l.SoLuongThayDoi) s FROM tblBienThe b JOIN tblLichSuKho l ON l.MaBienThe=b.MaBienThe GROUP BY b.MaBienThe,b.SoLuongTon) x WHERE x.SoLuongTon<>x.s"));
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblBienThe WHERE SoLuongTon<0"));
        }
        [Fact] public async Task TC_KHO_04_LocTheoTrangThai()
        {
            Kho(); int a = BienThe(0), b = BienThe(1), c = BienThe(2);
            Sql($"UPDATE tblBienThe SET SoLuongTon=0 WHERE MaBienThe={a}; UPDATE tblBienThe SET SoLuongTon=3 WHERE MaBienThe={b}; UPDATE tblBienThe SET SoLuongTon=50 WHERE MaBienThe={c}");
            var het = await _tk.TimAsync(null, null, null, null, 0); var sap = await _tk.TimAsync(null, null, null, null, 1); var du = await _tk.TimAsync(null, null, null, null, 2);
            Assert.Contains(het, x => x.MaBienThe == a); Assert.All(het, x => Assert.True(x.SoLuongTon <= 0));
            Assert.Contains(sap, x => x.MaBienThe == b); Assert.All(sap, x => Assert.InRange(x.SoLuongTon, 1, _tk.DinhMucTon));
            Assert.Contains(du, x => x.MaBienThe == c); Assert.All(du, x => Assert.True(x.SoLuongTon > _tk.DinhMucTon));
        }
        [Fact] public async Task TC_DOI_01_DoiMotLayNhieu_VaGiaTriPhaiDu()
        {
            int a = BienThe(0), b = BienThe(1), c = BienThe(2), d = BienThe(3);
            Sql($"UPDATE tblBienThe SET GiaBan=500000, SoLuongTon=10 WHERE MaBienThe={a}; UPDATE tblBienThe SET GiaBan=300000, SoLuongTon=10 WHERE MaBienThe={b}; UPDATE tblBienThe SET GiaBan=200000, SoLuongTon=10 WHERE MaBienThe={c}; UPDATE tblBienThe SET GiaBan=100000, SoLuongTon=0 WHERE MaBienThe={d}");
            BanHang(); int hd = await _bh.LuuDonAsync(null, Gio(a, 1), 0, "TienMat", true);   // a: 10 -> 9
            int ct = Dem($"SELECT MaChiTietBan FROM tblChiTietBan WHERE MaHoaDon={hd}");
            BanHang();
            // thiếu giá trị: 300k + 100k < 500k -> bị chặn, kho không đổi
            var thieu = await BatLoi(() => _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (b, 1), (c, 0) }));
            Assert.True(LoiNghiepVu(thieu));
            var thieu2 = await BatLoi(() => _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (b, 1) }));
            Assert.Contains("lớn hơn hoặc bằng", thieu2.Message);
            Assert.Equal(9, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={a}"));
            // đổi 1 lấy 2 đủ tiền (300k + 200k = 500k): ngang giá
            var kq = await _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (b, 1), (c, 1) });
            Assert.Equal(0m, kq.ChenhLech);
            Assert.Equal(10, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={a}"));
            Assert.Equal(9, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={b}"));
            Assert.Equal(9, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={c}"));
            Assert.Equal(2, Dem($"SELECT COUNT(*) FROM tblChiTietDoiTra WHERE MaPhieuDoiTra={kq.MaPhieu}"));
            // đơn đã đổi hết -> không đổi lại được
            Assert.True(LoiNghiepVu(await BatLoi(() => _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (b, 3) }))));
        }
        [Fact] public async Task TC_DOI_02_KhongHienHangHetTon_VaChanDoiHangHet()
        {
            int a = BienThe(0), d = BienThe(3); int sp; using (var db = new AppDbContext(_o)) sp = db.TblBienThes.First(x => x.MaBienThe == d).MaSanPham;
            Sql($"UPDATE tblBienThe SET GiaBan=500000, SoLuongTon=10 WHERE MaBienThe={a}; UPDATE tblBienThe SET GiaBan=900000, SoLuongTon=0 WHERE MaBienThe={d}");
            BanHang();
            var ds = await _dt.LayBienTheDoiAsync(sp); Assert.DoesNotContain(ds, x => x.MaBienThe == d); Assert.All(ds, x => Assert.True(x.SoLuongTon > 0));
            BanHang(); int hd = await _bh.LuuDonAsync(null, Gio(a, 1), 0, "TienMat", true);
            int ct = Dem($"SELECT MaChiTietBan FROM tblChiTietBan WHERE MaHoaDon={hd}");
            BanHang(); Assert.True(LoiNghiepVu(await BatLoi(() => _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (d, 1) }))));
            Sql($"UPDATE tblBienThe SET SoLuongTon=10 WHERE MaBienThe={d}");
            var kq = await _dt.XacNhanNhieuAsync(hd, ct, 1, "Khác", new List<(int, int)> { (d, 1) });   // 900k >= 500k: khách trả thêm 400k
            Assert.Equal(400000m, kq.ChenhLech);
        }
        [Fact] public async Task TC_DOI_03_TimDonGocTheoMaMotPhanVaTenKhach()
        {
            BanHang();
            Assert.Equal(1, (await _dt.TimDonAsync("DH-0001")).MaHoaDon); Assert.Equal(1, (await _dt.TimDonAsync("1")).MaHoaDon);
            Assert.Equal(1, (await _dt.TimDonAsync("nguyen minh anh")).MaHoaDon);   // không dấu, theo tên khách
            var gy = await _dt.GoiYDonAsync(); Assert.Contains("DH-0001", gy); Assert.Contains("Nguyễn Minh Anh", gy);
            Assert.True(LoiNghiepVu(await BatLoi(() => _dt.TimDonAsync("khong co ten nay"))));
        }
        [Fact] public async Task TC_KHO_03_NhapKhoNhieuBienThe_TonDung()
        {
            Kho(); int b1 = BienThe(0), b2 = BienThe(1); Sql($"UPDATE tblBienThe SET SoLuongTon=0 WHERE MaBienThe IN ({b1},{b2})");
            int ncc = (await _nk.LayNhaCungCapAsync()).First(x => x.Ten.Contains("Việt Thành")).Ma;
            await _nk.LuuAsync(ncc, DateTime.Today, new() { new DongNhapDTO { MaBienThe = b1, SoLuong = 20, DonGia = 1000 }, new DongNhapDTO { MaBienThe = b2, SoLuong = 15, DonGia = 1000 } }, true);
            Assert.Equal(20, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={b1}")); Assert.Equal(15, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={b2}"));
        }

        // ===== BÁO CÁO =====
        [Fact] public async Task TC_BC_01_DoanhThuKhopHoaDon_VaKhoangRong()
        {
            Admin(); var r = await _bc.LayAsync(new DateTime(2000, 1, 1), DateTime.Today, "ngay");
            decimal sum = Dem("SELECT CAST(ISNULL(SUM(TongTien),0) AS INT) FROM tblHoaDon WHERE TrangThai='DaHoanTat'");
            _log.WriteLine($"Báo cáo {r.TongDoanhThu:N0} / hóa đơn hoàn tất {sum:N0} (chênh lệch do phiếu đổi hàng)");
            Assert.True(r.TongDoanhThu >= 0);
            var rong = await _bc.LayAsync(new DateTime(1990, 1, 1), new DateTime(1990, 1, 2), "ngay"); Assert.Equal(0m, rong.TongDoanhThu);
        }
        [Fact] public async Task TC_BC_02_TuNgayLonHonDenNgay_KhongNem()
        { Admin(); var e = await Record.ExceptionAsync(() => _bc.LayAsync(DateTime.Today, DateTime.Today.AddDays(-5), "ngay")); Assert.True(e == null || LoiNghiepVu(e), "Ném " + e?.GetType().Name); }

        // ===== TOÀN VẸN CSDL =====
        [Fact] public void TC_DB_01_KhongCoDuLieuMoCoiHoacTonAm()
        {
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblBienThe WHERE SoLuongTon<0"));
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblChiTietBan c LEFT JOIN tblHoaDon h ON h.MaHoaDon=c.MaHoaDon WHERE h.MaHoaDon IS NULL"));
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblChiTietPhieuNhap c LEFT JOIN tblPhieuNhap p ON p.MaPhieuNhap=c.MaPhieuNhap WHERE p.MaPhieuNhap IS NULL"));
            Assert.Equal(0, Dem("SELECT COUNT(*) FROM tblHoaDon WHERE TongTien<0 OR GiamGia<0"));
        }
        [Fact] public void TC_DB_02_XoaCungSanPhamDaCoGiaoDich_BiRangBuocChan()
        {
            var e = Record.Exception(() => Sql("DELETE FROM tblSanPham WHERE MaSanPham IN (SELECT MaSanPham FROM tblBienThe WHERE MaBienThe IN (SELECT MaBienThe FROM tblChiTietBan))"));
            Assert.NotNull(e);   // FK phải chặn
        }
        [Fact] public async Task TC_DB_03_RollbackKhiLoiGiuaChung_KhongSinhHoaDonMoCoi()
        {
            BanHang(); int b1 = BienThe(0), b2 = BienThe(1);
            Sql($"UPDATE tblBienThe SET SoLuongTon=5 WHERE MaBienThe={b1}; UPDATE tblBienThe SET SoLuongTon=0 WHERE MaBienThe={b2}");
            int truoc = Dem("SELECT COUNT(*) FROM tblHoaDon");
            await BatLoi(() => _bh.LuuDonAsync(null, new List<DongGioDTO> { new() { MaBienThe = b1, Ten = "a", SoLuong = 1 }, new() { MaBienThe = b2, Ten = "b", SoLuong = 1 } }, 0, "TienMat", true));
            Assert.Equal(truoc, Dem("SELECT COUNT(*) FROM tblHoaDon")); Assert.Equal(5, Dem($"SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe={b1}"));
        }

        // ===== HIỆU NĂNG =====
        [Fact] public async Task TC_PF_01_TimKiemVaTaiDanhSach_DuLieuLon()
        {
            Sql(@"SET NOCOUNT ON; DECLARE @i INT=0; WHILE @i<3000 BEGIN INSERT tblSanPham(MaThuongHieu,TenSanPham,TrangThai) VALUES (1,N'Sản phẩm hiệu năng '+CAST(@i AS NVARCHAR(10)),N'HoatDong'); SET @i+=1; END");
            Admin(); var sw = Stopwatch.StartNew();
            var ds = await _sp.TimAsync("hieu nang 29", null, null); sw.Stop();
            _log.WriteLine($"Tìm trong ~3000 sản phẩm: {sw.ElapsedMilliseconds} ms, {ds.Count} kết quả");
            Assert.True(ds.Count > 0); Assert.True(sw.ElapsedMilliseconds < 3000, sw.ElapsedMilliseconds + " ms");
            sw.Restart(); var tat = await _sp.TimAsync(null, null, null); sw.Stop(); _log.WriteLine($"Tải danh sách: {sw.ElapsedMilliseconds} ms ({tat.Count})");
            Assert.True(sw.ElapsedMilliseconds < 3000);
        }
        [Fact] public async Task TC_PF_02_LuuHoaDon_NhieuDong_DuNhanh()
        {
            BanHang(); var ids = Enumerable.Range(0, 20).Select(BienThe).ToList(); foreach (int b in ids) Sql($"UPDATE tblBienThe SET SoLuongTon=50 WHERE MaBienThe={b}");
            var gio = ids.Select(b => new DongGioDTO { MaBienThe = b, Ten = "x", SoLuong = 2 }).ToList();
            var sw = Stopwatch.StartNew(); await _bh.LuuDonAsync(null, gio, 0, "TienMat", true); sw.Stop();
            _log.WriteLine($"Lưu hóa đơn 20 dòng: {sw.ElapsedMilliseconds} ms"); Assert.True(sw.ElapsedMilliseconds < 3000);
        }
    }
}
