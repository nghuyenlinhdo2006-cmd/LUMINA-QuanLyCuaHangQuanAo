using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LuminaApp.Tests
{
    // Tạo bản sao CSDL LuminaDB thành LuminaTest (không đụng dữ liệu thật), xóa khi chạy xong.
    // Yêu cầu: SQL Server localhost + Trusted_Connection, đã có CSDL LuminaDB.
    public class DbFixture : IDisposable
    {
        public const string ConnMaster = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
        public const string ConnTest = "Server=localhost;Database=LuminaTest;Trusted_Connection=True;TrustServerCertificate=True;";
        public DbContextOptions<AppDbContext> Options { get; }

        public DbFixture()
        {
            string bak = @"C:\Users\Public\lumina_test_fixture.bak";
            Exec("IF DB_ID('LuminaTest') IS NOT NULL BEGIN ALTER DATABASE LuminaTest SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE LuminaTest; END");
            Exec($"BACKUP DATABASE LuminaDB TO DISK='{bak}' WITH INIT, COPY_ONLY");
            string dir = @"C:\Users\Public\";
            Exec($"RESTORE DATABASE LuminaTest FROM DISK='{bak}' WITH REPLACE, MOVE 'LuminaDB' TO '{dir}LuminaTest_t.mdf', MOVE 'LuminaDB_log' TO '{dir}LuminaTest_t.ldf'");
            Options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnTest).Options;
        }

        public static void Exec(string sql, string conn = ConnMaster)
        {
            using var c = new SqlConnection(conn); c.Open();
            using var cmd = new SqlCommand(sql, c) { CommandTimeout = 120 };
            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            SqlConnection.ClearAllPools();
            try { Exec("ALTER DATABASE LuminaTest SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE LuminaTest"); } catch { }
        }
    }

    [CollectionDefinition("db", DisableParallelization = true)]
    public class DbCollection : ICollectionFixture<DbFixture> { }

    [Collection("db")]
    public class NghiepVuTests
    {
        private readonly DbContextOptions<AppDbContext> _o;
        private readonly BanHangService _bh;
        private readonly DonHangService _dh;
        private readonly DoiTraService _dt;
        private readonly NhapKhoService _nk;
        private readonly TonKhoService _tk;

        // Mã tài khoản trong CSDL mẫu: 5 admin, 6 kho, 7 bán hàng, 9 kế toán
        private static void Login(int id, string vaiTro) => PhienDangNhap.DangNhap(new TaiKhoanDTO
        { MaTaiKhoan = id, TenDangNhap = "t", HoTen = "t", TenVaiTro = vaiTro, TrangThai = "Đang hoạt động" });
        private static void BanHang() => Login(7, VaiTro.NhanVienBanHang);
        private static void Kho() => Login(6, VaiTro.NhanVienKho);
        private static void KeToan() => Login(9, VaiTro.KeToan);
        private static void Admin() => Login(5, VaiTro.Admin);

        public NghiepVuTests(DbFixture fx)
        {
            _o = fx.Options;
            _bh = new BanHangService(new BanHangRepository(_o));
            _dh = new DonHangService(new DonHangRepository(_o));
            _dt = new DoiTraService(new DoiTraRepository(_o));
            _nk = new NhapKhoService(new NhapKhoRepository(_o));
            _tk = new TonKhoService(new TonKhoRepository(_o));
        }

        // ---------- tiện ích ----------
        private int Ton(int ma) { using var db = new AppDbContext(_o); return db.TblBienThes.AsNoTracking().First(b => b.MaBienThe == ma).SoLuongTon; }
        private void DatTon(int ma, int sl) => DbFixture.Exec($"UPDATE tblBienThe SET SoLuongTon={sl} WHERE MaBienThe={ma}", DbFixture.ConnTest);
        private int[] BienThe(int n) { using var db = new AppDbContext(_o); return db.TblBienThes.AsNoTracking().Where(b => !b.TrangThai.StartsWith("Ng")).OrderBy(b => b.MaBienThe).Select(b => b.MaBienThe).Take(n).ToArray(); }
        private decimal Gia(int ma) { using var db = new AppDbContext(_o); return db.TblBienThes.AsNoTracking().First(b => b.MaBienThe == ma).GiaBan; }
        private string TrangThai(int hd) { using var db = new AppDbContext(_o); return db.TblHoaDons.AsNoTracking().First(h => h.MaHoaDon == hd).TrangThai; }
        private static List<DongGioDTO> Gio(int ma, int sl, decimal gia) => new() { new DongGioDTO { MaBienThe = ma, Ten = "BT" + ma, SoLuong = sl, DonGia = gia } };
        private Task<int> LapDon(int ma, int sl, bool xong) { BanHang(); return _bh.LuuDonAsync(null, Gio(ma, sl, Gia(ma)), 0, "TienMat", xong); }

        // ---------- BR02: không bán quá tồn ----------
        [Fact]
        public async Task BanVuotTon_BiChan_VaTonKhongDoi()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 3);
            await Assert.ThrowsAsync<InvalidOperationException>(() => LapDon(bt, 4, true));
            Assert.Equal(3, Ton(bt));
        }

        [Fact]
        public async Task BanDungBangTon_ChoPhep_TonVeKhong()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 3);
            await LapDon(bt, 3, true);
            Assert.Equal(0, Ton(bt));
        }

        [Fact]
        public async Task BanSoLuongKhongHopLe_BiChan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 3);
            await Assert.ThrowsAsync<InvalidOperationException>(() => LapDon(bt, 0, true));
            await Assert.ThrowsAsync<InvalidOperationException>(() => LapDon(bt, -2, true));
            Assert.Equal(3, Ton(bt));
        }

        // ---------- Đơn hàng: Chờ xác nhận / Hoàn thành / Đã hủy ----------
        [Fact]
        public async Task DonChoXacNhan_ChuaTruTon_HoanThanhMoiTru_VaKhongXacNhanHaiLan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            int hd = await LapDon(bt, 4, false);
            Assert.Equal("ChoXacNhan", TrangThai(hd)); Assert.Equal(10, Ton(bt));
            await _dh.XacNhanAsync(hd);
            Assert.Equal("DaHoanTat", TrangThai(hd)); Assert.Equal(6, Ton(bt));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dh.XacNhanAsync(hd));
            Assert.Equal(6, Ton(bt));
        }

        [Fact]
        public async Task XacNhanDon_KhiHetHang_TuChoi_KhongCapNhatMotPhan()
        {
            int[] b = BienThe(2); DatTon(b[0], 10); DatTon(b[1], 10);
            BanHang();
            var gio = new List<DongGioDTO>
            {
                new() { MaBienThe = b[0], Ten = "A", SoLuong = 2, DonGia = Gia(b[0]) },
                new() { MaBienThe = b[1], Ten = "B", SoLuong = 5, DonGia = Gia(b[1]) }
            };
            int hd = await _bh.LuuDonAsync(null, gio, 0, "TienMat", false);
            DatTon(b[1], 1); // người khác bán mất hàng trước khi xác nhận
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dh.XacNhanAsync(hd));
            Assert.Equal("ChoXacNhan", TrangThai(hd));
            Assert.Equal(10, Ton(b[0])); Assert.Equal(1, Ton(b[1]));
        }

        [Fact]
        public async Task HuyDon_BatBuocLyDo_KhongTruTon()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            int hd = await LapDon(bt, 2, false);
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dh.HuyAsync(hd, "  "));
            await _dh.HuyAsync(hd, "Khách đổi ý");
            Assert.Equal("DaHuy", TrangThai(hd)); Assert.Equal(10, Ton(bt));
        }

        [Fact]
        public async Task HuyDonDaHoanThanh_BiChan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            int hd = await LapDon(bt, 2, true);
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dh.HuyAsync(hd, "x"));
            Assert.Equal("DaHoanTat", TrangThai(hd));
        }

        // ---------- BR03: đổi / trả ----------
        private async Task<(int hd, DongDonGocDTO dong)> DonDaBan(int bt, int sl)
        {
            int hd = await LapDon(bt, sl, true);
            var don = await _dt.TimDonAsync("DH-" + hd.ToString("D4"));
            return (hd, don.Dong.First());
        }

        [Fact]
        public async Task KhongNhanTraHang_ChiDoiHang_VaChanDoiVuotSoDaMua()
        {
            int bt = BienThe(2)[0], bt2 = BienThe(2)[1]; DatTon(bt, 10); DatTon(bt2, 10);
            var (hd, d) = await DonDaBan(bt, 3); // tồn 7
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dt.XacNhanAsync(hd, d.MaChiTietBan, 1, "Lỗi", null)); // trả hàng bị chặn
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dt.XacNhanAsync(hd, d.MaChiTietBan, 4, "Lỗi", bt2));
            await _dt.XacNhanAsync(hd, d.MaChiTietBan, 2, "Lỗi", bt2);
            Assert.Equal(9, Ton(bt)); Assert.Equal(8, Ton(bt2));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dt.XacNhanAsync(hd, d.MaChiTietBan, 2, "Lỗi", bt2)); // chỉ còn 1
        }

        [Fact]
        public async Task DoiHang_CongBienTheCu_TruBienTheMoi_Atomic()
        {
            int[] b = BienThe(2); DatTon(b[0], 10); DatTon(b[1], 10);
            var (hd, d) = await DonDaBan(b[0], 2); // b0 = 8
            var kq = await _dt.XacNhanAsync(hd, d.MaChiTietBan, 1, "Đổi cỡ", b[1]);
            Assert.Equal(9, Ton(b[0])); Assert.Equal(9, Ton(b[1]));
        }

        [Fact]
        public async Task DoiHang_BienTheMoiHetHang_TuChoi_KhongThayDoiGi()
        {
            int[] b = BienThe(2); DatTon(b[0], 10); DatTon(b[1], 0);
            var (hd, d) = await DonDaBan(b[0], 2); // b0 = 8
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dt.XacNhanAsync(hd, d.MaChiTietBan, 1, "Đổi", b[1]));
            Assert.Equal(8, Ton(b[0])); Assert.Equal(0, Ton(b[1]));
        }

        [Fact]
        public async Task DoiCungBienThe_BiChan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            var (hd, d) = await DonDaBan(bt, 2);
            await Assert.ThrowsAsync<InvalidOperationException>(() => _dt.XacNhanAsync(hd, d.MaChiTietBan, 1, "Đổi", bt));
        }

        [Fact]
        public async Task DoiTra_TrenDonChuaHoanThanh_BiChan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            int hd = await LapDon(bt, 1, false);
            await Assert.ThrowsAnyAsync<InvalidOperationException>(() => _dt.TimDonAsync("DH-" + hd.ToString("D4")));
        }

        // ---------- Nhập kho ----------
        private async Task<int> NhapAsync(int bt, int sl, decimal gia, bool xacNhan)
        {
            int ncc = (await _nk.LayNhaCungCapAsync()).First(x => x.Ten.Contains("Việt Thành")).Ma;
            int sp; using (var db = new AppDbContext(_o)) sp = db.TblBienThes.AsNoTracking().First(x => x.MaBienThe == bt).MaSanPham;
            return await _nk.LuuAsync(ncc, DateTime.Today, new List<DongNhapDTO> { new() { MaBienThe = bt, MaSanPham = sp, SoLuong = sl, DonGia = gia } }, xacNhan);
        }

        [Fact]
        public async Task NhapKho_LuuNhap_KhongCongTon_XacNhanMoiCong_VaKhongXacNhanHaiLan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 5);
            Kho();
            int pn = await NhapAsync(bt, 7, 90000, false);
            Assert.Equal(5, Ton(bt));
            await _nk.XacNhanPhieuAsync(pn);
            Assert.Equal(12, Ton(bt));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _nk.XacNhanPhieuAsync(pn));
            Assert.Equal(12, Ton(bt));
        }

        [Fact]
        public async Task NhapKho_DuLieuSai_BiChan()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 5);
            Kho();
            await Assert.ThrowsAsync<InvalidOperationException>(() => NhapAsync(bt, 0, 1000, true));
            await Assert.ThrowsAsync<InvalidOperationException>(() => NhapAsync(bt, 2, -1, true));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _nk.LuuAsync(null, DateTime.Today, new List<DongNhapDTO>(), true));
            Assert.Equal(5, Ton(bt));
        }

        // ---------- BR05: phân quyền ở tầng xử lý ----------
        [Fact]
        public async Task PhanQuyen_TangBLL_ChanSaiVaiTro()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 5);
            Kho();     await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _bh.LuuDonAsync(null, Gio(bt, 1, 1), 0, "TienMat", true));
            KeToan();  await Assert.ThrowsAsync<UnauthorizedAccessException>(() => NhapAsync(bt, 1, 1, true));
            KeToan();  await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _tk.KiemKeAsync(bt, 1, null));
            BanHang(); await Assert.ThrowsAsync<UnauthorizedAccessException>(() => NhapAsync(bt, 1, 1, true));
            Admin();   await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _dh.HuyAsync(1, "x")); // Admin chỉ xem phần hủy đơn
            Assert.Equal(5, Ton(bt));
        }

        [Fact]
        public async Task PhanQuyen_KeToanXemDuocChungTu()
        {
            KeToan();
            await _nk.LayDanhSachAsync();
            await _dh.TimAsync(null, null, null);
        }

        [Fact]
        public async Task ChuaDangNhap_BiChan()
        {
            PhienDangNhap.DangXuat();
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _dh.TimAsync(null, null, null));
        }

        // ---------- Kiểm kê ----------
        [Fact]
        public async Task KiemKe_GhiChenhLechVaoLichSu()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 10);
            Kho();
            Assert.Equal(-3, await _tk.KiemKeAsync(bt, 7, "mất hàng"));
            Assert.Equal(7, Ton(bt));
            Assert.Equal(0, await _tk.KiemKeAsync(bt, 7, null));
            await Assert.ThrowsAsync<InvalidOperationException>(() => _tk.KiemKeAsync(bt, -1, null));
            var ls = await _tk.LichSuAsync(bt);
            Assert.Contains(ls, l => l.SoLuongThayDoi == -3 && l.SoLuongSau == 7);
        }

        // ---------- Đồng thời: không bán vượt khi nhiều giao dịch cùng lúc ----------
        [Fact]
        public async Task BanDongThoi_TonChiDuMotDon_ChiMotThanhCong()
        {
            int bt = BienThe(1)[0]; DatTon(bt, 1);
            BanHang();
            var viec = Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
            {
                try { await new BanHangRepository(_o).LuuDonAsync(7, null, Gio(bt, 1, Gia(bt)), 0, "TienMat", true); return true; }
                catch (InvalidOperationException) { return false; }
            })).ToArray();
            var kq = await Task.WhenAll(viec);
            Assert.Equal(1, kq.Count(x => x));
            Assert.Equal(0, Ton(bt));
        }

        [Fact]
        public void GoiY_GoSo1_RaTH001_VaDH0001_KhongDau()
        {
            var ma = new[] { "TH-001", "TH-002", "TH-010", "LUMINA BASIC", "DH-0001", "DH-0021", "Áo thun basic" };
            var kq = LuminaApp.GUI.Controls.DungChung.LocGoiY(ma, "1");
            Assert.Contains("TH-001", kq.Take(2)); Assert.Contains("DH-0001", kq.Take(2));
            Assert.Contains("TH-010", kq); Assert.DoesNotContain("TH-002", kq);
            Assert.Equal("Áo thun basic", LuminaApp.GUI.Controls.DungChung.LocGoiY(ma, "ao thun")[0]);
            Assert.Contains("LUMINA BASIC", LuminaApp.GUI.Controls.DungChung.LocGoiY(ma, "basic"));
            Assert.Equal(new[] { "DH-0021" }, LuminaApp.GUI.Controls.DungChung.LocGoiY(ma, "21"));
        }

        [Fact]
        public async Task TimDonHang_TheoMaMotPhan_KhachLe_NhanVien()
        {
            Admin();
            int hd = await LapDon(BienThe(1)[0], 1, true);
            string ma = "DH-" + hd.ToString("D4");
            Assert.Contains(await _dh.TimAsync(ma, null, null), d => d.MaHoaDon == hd);
            Assert.Contains(await _dh.TimAsync(hd.ToString(), null, null), d => d.MaHoaDon == hd);
            Assert.Contains(await _dh.TimAsync("khach le", null, null), d => d.MaHoaDon == hd);
            Assert.Empty(await _dh.TimAsync("zzzkhongco", null, null));
        }

        // ---------- Tìm kiếm không phân biệt dấu ----------
        [Fact]
        public async Task TimKiem_KhongPhanBietDau_VaHoaThuong()
        {
            Admin();
            var sv = new SanPhamService(new SanPhamRepository(_o));
            Assert.Contains(await sv.TimAsync("ao thun", null, null), x => x.TenSanPham == "Áo thun basic");
            Assert.Contains(await sv.TimAsync("QUAN JEANS", null, null), x => x.TenSanPham.StartsWith("Quần"));
            var dm = new DanhMucService(new DanhMucRepository(_o));
            Assert.Contains(await dm.LietKeAsync(LoaiDanhMuc.MauSac, "den"), x => x.Ten == "Đen");
            Assert.Contains(await dm.LietKeAsync(LoaiDanhMuc.MauSac, "ĐEN"), x => x.Ten == "Đen");
            var tk = new TonKhoService(new TonKhoRepository(_o));
            Assert.NotEmpty(await tk.TimAsync("ao so mi", null, null, null));
            Assert.Equal("ao thun", VanBan.KhongDau("Áo Thun"));
        }

        // ---------- Thương hiệu thuộc nhà cung cấp ----------
        [Fact]
        public async Task ThuongHieuThuocNcc_BatBuocChonNcc_VaChanNhapSaiNcc()
        {
            Kho();
            var dm = new DanhMucService(new DanhMucRepository(_o));
            var sv = new SanPhamService(new SanPhamRepository(_o));
            var nccs = await _nk.LayNhaCungCapAsync();
            await Assert.ThrowsAsync<InvalidOperationException>(() => dm.ThemAsync(LoaiDanhMuc.ThuongHieu, "TH test NCC", null));
            await dm.ThemAsync(LoaiDanhMuc.ThuongHieu, "TH test NCC", nccs[0].Ma);
            int th = (await sv.LayThuongHieuAsync(true)).First(x => x.Ten == "TH test NCC").Ma;
            int sp = await sv.ThemAsync("Áo test NCC", th);
            var m = (await sv.LayMauAsync())[0].Ma; var c = (await sv.LayCoAsync())[0].Ma;
            await sv.ThemNhieuBienTheAsync(sp, new[] { (m, c) }, 100000, 50000);
            int bt = (await sv.LayBienTheAsync(sp))[0].MaBienThe;
            Assert.Contains(await _nk.LaySanPhamAsync(nccs[0].Ma), x => x.Ma == sp);
            Assert.DoesNotContain(await _nk.LaySanPhamAsync(nccs[1].Ma), x => x.Ma == sp);
            var dong = new List<DongNhapDTO> { new() { MaBienThe = bt, MaSanPham = sp, SoLuong = 1, DonGia = 50000 } };
            await Assert.ThrowsAsync<InvalidOperationException>(() => _nk.LuuAsync(nccs[1].Ma, DateTime.Today, dong, false));
            await _nk.LuuAsync(nccs[0].Ma, DateTime.Today, dong, false);
        }

        // ---------- Sản phẩm: tạo hàng loạt biến thể, bỏ qua tổ hợp trùng ----------
        [Fact]
        public async Task ThemNhieuBienThe_TaoDuTohop_BoQuaTrung_VaPhanQuyen()
        {
            var sv = new SanPhamService(new SanPhamRepository(_o));
            KeToan();
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => sv.ThemNhieuBienTheAsync(1, new[] { (1, 1) }, 1000, 0));
            Kho();
            int sp = await sv.ThemAsync("Áo test biến thể", 1);
            var mau = (await sv.LayMauAsync()).Take(2).Select(x => x.Ma).ToList();
            var co = (await sv.LayCoAsync()).Take(2).Select(x => x.Ma).ToList();
            var cap = mau.SelectMany(m => co.Select(c => (m, c))).ToList();
            await Assert.ThrowsAsync<InvalidOperationException>(() => sv.ThemNhieuBienTheAsync(sp, new List<(int, int)>(), 1000, 0));
            Assert.Equal((4, 0), await sv.ThemNhieuBienTheAsync(sp, cap, 200000, 100000));
            Assert.Equal((0, 4), await sv.ThemNhieuBienTheAsync(sp, cap, 200000, 100000));
            Assert.Equal(4, (await sv.LayBienTheAsync(sp)).Count);
            var bt = (await sv.LayBienTheAsync(sp)).First();
            await sv.SuaGiaBienTheAsync(bt.MaBienThe, 250000, 120000);
            var sau = (await sv.LayBienTheAsync(sp)).First(x => x.MaBienThe == bt.MaBienThe);
            Assert.Equal((250000m, 120000m), (sau.GiaBan, sau.GiaNhap));
            await Assert.ThrowsAsync<InvalidOperationException>(() => sv.SuaGiaBienTheAsync(bt.MaBienThe, 0, 1));
            await Assert.ThrowsAsync<InvalidOperationException>(() => sv.SuaGiaBienTheAsync(bt.MaBienThe, 1000, 0)); // giá nhập bắt buộc > 0
            await Assert.ThrowsAsync<InvalidOperationException>(() => sv.ThemNhieuBienTheAsync(sp, new[] { (999, 999) }, 1000, 0));
        }

        // ---------- Danh mục: không xóa cứng khách đã phát sinh giao dịch ----------
        [Fact]
        public async Task XoaKhachDaCoGiaoDich_BiChan()
        {
            int ma; using (var db = new AppDbContext(_o)) ma = db.TblHoaDons.AsNoTracking().Where(h => h.MaKhachHang != null).Select(h => h.MaKhachHang!.Value).First();
            Admin();
            var sv = new CustomerService(new CustomerRepository(new DbContextFactoryTuOptions(_o)));
            await Assert.ThrowsAnyAsync<Exception>(() => sv.DeleteAsync(ma));
        }
    }
}
