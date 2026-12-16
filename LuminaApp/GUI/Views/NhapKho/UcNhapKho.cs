using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.NhapKho
{
    // Lập phiếu nhập: chọn nhà cung cấp, thêm từng dòng (sản phẩm / màu / cỡ / số lượng / đơn giá), lưu nháp hoặc nhập kho ngay.
    // Giao diện nằm trong UcNhapKho.Designer.cs (kéo thả được).
    public partial class UcNhapKho : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private NhapKhoService _service = null!;

        private readonly List<DongNhapDTO> _dong = new List<DongNhapDTO>();
        private List<BienTheNhapDTO> _bienThe = new List<BienTheNhapDTO>();
        private bool _dangNap;

        public UcNhapKho()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 42);
            GanHop(pnlNcc, cboNcc); GanHop(pnlNgay, txtNgay, "dd/MM/yyyy"); GanHop(pnlMaPhieu, txtMaPhieu); GanHop(pnlLienHe, txtLienHe);
            GanHop(pnlGhiChu, txtGhiChu); GanHop(pnlSp, cboSp); GanHop(pnlMau, cboMau); GanHop(pnlCo, cboCo);
            GanHop(pnlSl, txtSl); GanHop(pnlGia, txtGia);
            LamChiDoc(pnlMaPhieu, txtMaPhieu, true);
            LamChiDoc(pnlLienHe, txtLienHe, true);
            if (DesignMode) return;

            txtNgay.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtGhiChu.MaxLength = 300;
            btnDanhSachPhieuNhap.Click += async (s, e) => await Chay(MoDanhSach);
            cboNcc.SelectedIndexChanged += (s, e) =>
            {
                var n = cboNcc.SelectedItem as NccNhapDTO;
                txtLienHe.Text = n == null ? "" : string.Join("  ·  ", new[] { n.Sdt, n.Email, n.DiaChi }.Where(x => !string.IsNullOrWhiteSpace(x)));
                _ = NapSanPhamTheoNccAsync(n?.Ma);
                CapNhatTong();
            };

            txtSl.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtGia.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtGia.Enter += (s, e) => { txtGia.Text = SoGia(txtGia.Text)?.ToString(CultureInfo.InvariantCulture) ?? ""; txtGia.SelectAll(); };
            txtGia.Leave += (s, e) => { var g = SoGia(txtGia.Text); txtGia.Text = g == null ? "" : Tien(g.Value); CapNhatThongTinDong(); };
            txtSl.TextChanged += (s, e) => CapNhatThongTinDong();
            txtGia.TextChanged += (s, e) => CapNhatThongTinDong();
            cboSp.SelectedIndexChanged += async (s, e) => { if (!_dangLoc) await Chay(KhiChonSp); };
            // gõ chữ (không phân biệt dấu/hoa thường) để lọc danh sách sản phẩm
            cboSp.TextUpdate += (s, e) => LocSp();
            cboSp.Leave += (s, e) => ChotSp();
            cboSp.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ChotSp(); cboSp.DroppedDown = false; } };
            cboMau.SelectedIndexChanged += (s, e) => KhiChonMau();
            cboCo.SelectedIndexChanged += (s, e) => GoiYGia();
            btnThemSanPham.Click += (s, e) => ThemDong();

            grid.Columns[8].DefaultCellStyle.ForeColor = GiaoDien.Do;
            grid.Columns[8].DefaultCellStyle.SelectionForeColor = GiaoDien.Do;
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.Columns[0].DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            grid.CellPainting += (s, e) => VeO(grid, e, -1, MauChipHoatDong);
            grid.CellClick += (s, e) => { if (e.RowIndex >= 0 && e.ColumnIndex == 8) XoaDong(e.RowIndex); };
            grid.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete && grid.SelectedRows.Count > 0) XoaDong(grid.SelectedRows[0].Index); };

            pnlTong.Paint += (s, e) => { using var p = new Pen(GiaoDien.Vien); e.Graphics.DrawLine(p, 0, 4, pnlTong.Width, 4); };
            btnXacNhanNhap.Click += async (s, e) => await Chay(() => Luu(true));
            btnLuuNhap.Click += async (s, e) => await Chay(() => Luu(false));

            lblSumNguoi.Text = PhienDangNhap.NguoiDung?.HoTen ?? "";
            CapNhatThongTinDong();
            CapNhatTong();
            Load += async (s, e) => { ActiveControl = grid; await KhoiTao(); };
        }

        public UcNhapKho(NhapKhoService service) : this()
        {
            _service = service;
        }

        // ---------- Dữ liệu ----------
        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";
        private static decimal? SoGia(string s)
        {
            string so = new string((s ?? "").Where(char.IsDigit).ToArray());
            return so.Length == 0 || so.Length > 12 ? null : decimal.Parse(so, CultureInfo.InvariantCulture);
        }

        private List<LuaChonDTO> _tatCaSp = new List<LuaChonDTO>();
        private bool _dangLoc;

        private void DatDsSp(IEnumerable<LuaChonDTO> ds, string chu = "")
        {
            _dangLoc = true;
            cboSp.BeginUpdate();
            cboSp.Items.Clear();
            foreach (var x in ds) cboSp.Items.Add(x);
            cboSp.Text = chu;
            cboSp.SelectionStart = chu.Length; cboSp.SelectionLength = 0;
            cboSp.EndUpdate();
            _dangLoc = false;
        }

        private void LocSp()
        {
            if (_dangLoc) return;
            string k = cboSp.Text.Trim();
            DatDsSp(k.Length == 0 ? _tatCaSp : _tatCaSp.Where(x => VanBan.Khop(x.Ten, k)).ToList(), cboSp.Text);
            cboSp.DroppedDown = cboSp.Items.Count > 0;
            Cursor.Current = Cursors.Default;
        }

        // Chốt lựa chọn: khớp đúng tên thì chọn, không thì xóa chữ gõ dở; trả lại danh sách đầy đủ
        private void ChotSp()
        {
            if (_dangLoc) return;
            var chon = cboSp.SelectedItem as LuaChonDTO;
            bool daXuLy = chon != null;   // đã chọn từ danh sách: KhiChonSp đã chạy rồi
            string t = cboSp.Text.Trim();
            chon ??= _tatCaSp.FirstOrDefault(x => string.Equals(x.Ten, t, StringComparison.CurrentCultureIgnoreCase));
            DatDsSp(_tatCaSp, chon?.Ten ?? "");
            if (chon == null) return;
            var muc = _tatCaSp.First(x => x.Ma == chon.Ma);
            if (daXuLy) { _dangLoc = true; cboSp.SelectedItem = muc; _dangLoc = false; }
            else cboSp.SelectedItem = muc;
        }

        // Chỉ hiện sản phẩm có thương hiệu thuộc nhà cung cấp đang chọn (thương hiệu chưa gán NCC vẫn hiện)
        private async Task NapSanPhamTheoNccAsync(int? maNcc)
        {
            try
            {
                var ds = await _service.LaySanPhamAsync(maNcc);
                _tatCaSp = ds;
                DatDsSp(ds);
                cboSp.SelectedIndex = -1;
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private async Task KhoiTao()
        {
            try
            {
                cboNcc.Items.Clear(); DatDsSp(new List<LuaChonDTO>());
                foreach (var n in await _service.LayNhaCungCapAsync()) cboNcc.Items.Add(n);
                _tatCaSp = await _service.LaySanPhamAsync(null); DatDsSp(_tatCaSp);
                if (cboNcc.Items.Count > 0) cboNcc.SelectedIndex = 0;
                await CapNhatMaDuKien();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private async Task CapNhatMaDuKien() => txtMaPhieu.Text = "PN-" + (await _service.MaDuKienAsync()).ToString("D4");

        private async Task KhiChonSp()
        {
            _dangNap = true;
            cboMau.Items.Clear(); cboCo.Items.Clear(); txtGia.Text = "";
            _bienThe = cboSp.SelectedItem is LuaChonDTO sp ? await _service.LayBienTheAsync(sp.Ma) : new List<BienTheNhapDTO>();
            foreach (var m in _bienThe.Select(b => b.MauSac).Distinct()) cboMau.Items.Add(m);
            _dangNap = false;
            if (cboMau.Items.Count > 0) cboMau.SelectedIndex = 0;
            CapNhatThongTinDong();
        }

        private void KhiChonMau()
        {
            if (_dangNap) return;
            _dangNap = true;
            cboCo.Items.Clear();
            foreach (var c in _bienThe.Where(b => b.MauSac == cboMau.SelectedItem as string).Select(b => b.KichCo)) cboCo.Items.Add(c);
            _dangNap = false;
            if (cboCo.Items.Count > 0) cboCo.SelectedIndex = 0;
        }

        private BienTheNhapDTO? BienTheChon() =>
            _bienThe.FirstOrDefault(b => b.MauSac == cboMau.SelectedItem as string && b.KichCo == cboCo.SelectedItem as string);

        private void GoiYGia()
        {
            if (_dangNap) return;
            var b = BienTheChon();
            if (b != null) txtGia.Text = Tien(b.GiaNhap);
            CapNhatThongTinDong();
        }

        private void CapNhatThongTinDong()
        {
            var b = BienTheChon();
            if (b == null) { lblThongTinDong.Text = "Chọn sản phẩm, màu sắc và kích cỡ để xem tồn kho hiện tại và giá nhập gần nhất."; return; }
            int sl = int.TryParse(txtSl.Text, out int n) ? n : 0;
            decimal gia = SoGia(txtGia.Text) ?? 0;
            lblThongTinDong.Text = "Tồn hiện tại: " + b.SoLuongTon + "   ·   Giá nhập gần nhất: " + Tien(b.GiaNhap)
                + "   ·   Thành tiền dự kiến: " + Tien(sl * gia) + "   ·   Tồn sau khi nhập: " + (b.SoLuongTon + sl);
        }

        private void ThemDong()
        {
            try
            {
                if (cboSp.SelectedItem is not LuaChonDTO sp) throw new InvalidOperationException("Vui lòng chọn sản phẩm.");
                var b = BienTheChon() ?? throw new InvalidOperationException("Vui lòng chọn màu sắc và kích cỡ.");
                if (!int.TryParse(txtSl.Text, out int sl) || sl <= 0 || sl > 100000) throw new InvalidOperationException("Số lượng phải từ 1 đến 100.000.");
                decimal gia = SoGia(txtGia.Text) ?? throw new InvalidOperationException("Vui lòng nhập đơn giá nhập.");
                if (gia <= 0) throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");

                var co = _dong.FirstOrDefault(d => d.MaBienThe == b.MaBienThe && d.DonGia == gia);
                if (co != null) co.SoLuong += sl;      // cùng biến thể, cùng giá thì gộp dòng
                else _dong.Add(new DongNhapDTO { MaBienThe = b.MaBienThe, MaSanPham = sp.Ma, TenSanPham = sp.Ten, MauSac = b.MauSac, KichCo = b.KichCo, SoLuong = sl, DonGia = gia, TonHienTai = b.SoLuongTon });
                NapLuoi(b.MaBienThe);
                txtSl.Text = "1";
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private void NapLuoi(int? chonBienThe = null)
        {
            grid.Rows.Clear();
            foreach (var d in _dong)
            {
                int i = grid.Rows.Add(d.MaHienThiSP, d.TenSanPham, d.MauSac, d.KichCo, d.TonHienTai + " → " + (d.TonHienTai + d.SoLuong),
                    d.SoLuong, Tien(d.DonGia), Tien(d.ThanhTien), "Xóa");
                grid.Rows[i].Tag = d;
            }
            grid.ClearSelection();
            foreach (DataGridViewRow r in grid.Rows)
                if (chonBienThe != null && ((DongNhapDTO)r.Tag!).MaBienThe == chonBienThe) { r.Selected = true; grid.CurrentCell = r.Cells[0]; }
            CapNhatTong();
        }

        private void XoaDong(int chiSo)
        {
            if (chiSo < 0 || chiSo >= grid.Rows.Count) return;
            _dong.Remove((DongNhapDTO)grid.Rows[chiSo].Tag!);
            NapLuoi();
        }

        private void CapNhatTong()
        {
            lblTong.Text = Tien(_dong.Sum(d => d.ThanhTien));
            lblSumDong.Text = _dong.Count.ToString();
            lblSumSl.Text = _dong.Sum(d => d.SoLuong).ToString("N0", Vi);
            lblSumNcc.Text = (cboNcc.SelectedItem as NccNhapDTO)?.Ten ?? "—";
            lblSoDongTren.Text = _dong.Count + " dòng";
        }

        private async Task Luu(bool xacNhan)
        {
            int? ncc = (cboNcc.SelectedItem as NccNhapDTO)?.Ma;
            if (xacNhan && _dong.Count > 0 && MessageBox.Show("Nhập kho " + _dong.Sum(d => d.SoLuong) + " sản phẩm, tổng " + lblTong.Text + "?\nTồn kho sẽ được cộng ngay.",
                    "Xác nhận nhập kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (!DateTime.TryParseExact(txtNgay.Text.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy" }, Vi, DateTimeStyles.None, out DateTime ngay))
                throw new InvalidOperationException("Ngày nhập không hợp lệ (định dạng dd/MM/yyyy).");
            int ma = await _service.LuuAsync(ncc, ngay, _dong, xacNhan, txtGhiChu.Text);
            GiaoDien.ThongBao(xacNhan ? "Đã nhập kho theo phiếu PN-" + ma.ToString("D4") + "." : "Đã lưu phiếu PN-" + ma.ToString("D4") + " (chờ xác nhận nhập kho).\nPhiếu sẽ được in khi bạn nhập kho ở \"Danh sách phiếu nhập\".");
            if (xacNhan && LuminaApp.GUI.Controls.InChungTu.HoiIn(FindForm(), "phiếu nhập PN-" + ma.ToString("D4")))
                await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), s => s.PhieuNhapAsync(ma));
            _dong.Clear();
            txtGhiChu.Text = "";
            NapLuoi();
            await CapNhatMaDuKien();
        }

        private async Task MoDanhSach()
        {
            var ds = await _service.LayDanhSachAsync();
            using var f = new FrmDanhSachPhieuNhap(_service, ds);
            f.ShowDialog(this);
            await CapNhatMaDuKien();
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }

    // Danh sách phiếu nhập; phiếu "Chờ xác nhận" có thể nhập kho tại đây.
    public class FrmDanhSachPhieuNhap : Form
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private readonly NhapKhoService _service;
        private List<PhieuNhapDTO> _ds;
        private readonly DataGridView grid = new DataGridView();
        private readonly RoundedButton btnNhap;
        private RoundedButton btnIn = null!;

        public FrmDanhSachPhieuNhap(NhapKhoService service, List<PhieuNhapDTO> ds)
        {
            _service = service; _ds = ds;
            Text = "Danh sách phiếu nhập"; StartPosition = FormStartPosition.CenterParent; BackColor = GiaoDien.Nen;
            Font = new Font(GiaoDien.Font, 9.5f);
            ClientSize = new Size(LogicalToDeviceUnits(860), LogicalToDeviceUnits(440));
            MinimizeBox = false; MaximizeBox = false; FormBorderStyle = FormBorderStyle.FixedDialog;

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(16), BackColor = GiaoDien.Nen };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));
            KieuLuoi(grid, this, 42);
            string[] tt = { "Mã phiếu", "Nhà cung cấp", "Ngày nhập", "Số dòng", "Tổng tiền", "Trạng thái" };
            float[] w = { 13, 27, 14, 10, 16, 20 };
            for (int i = 0; i < tt.Length; i++) { grid.Columns.Add("c" + i, tt[i]); grid.Columns[i].FillWeight = w[i]; }
            grid.CellPainting += (s, e) => VeO(grid, e, 5, x => x.StartsWith("Ch") ? (Color.FromArgb(0xFD, 0xF1, 0xDC), Color.FromArgb(0xB4, 0x6A, 0x10)) : MauChipHoatDong(x));
            grid.SelectionChanged += (s, e) => CapNhatNut();
            var vien = new RoundedPanel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 8, Padding = new Padding(8) };
            vien.Controls.Add(grid);
            t.Controls.Add(vien, 0, 0);

            var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = GiaoDien.Nen, Padding = new Padding(0, LogicalToDeviceUnits(10), 0, 0) };
            var dong = NutPhu("Đóng", this, 90, 38); dong.Margin = new Padding(0); dong.Click += (s, e) => Close();
            btnNhap = NutChinh("Nhập kho phiếu đã chọn", this, 210, 38); btnNhap.Margin = new Padding(0, 0, 10, 0); btnNhap.Enabled = false;
            btnNhap.Click += async (s, e) => await NhapKho();
            btnIn = NutPhu("In phiếu", this, 110, 38); btnIn.Enabled = false; btnIn.Margin = new Padding(0, 0, 10, 0);
            btnIn.Click += async (s, e) => { var p = Chon(); if (p == null || p.ChoXacNhan) return; await LuminaApp.GUI.Controls.InChungTu.InAsync(this, sv => sv.PhieuNhapAsync(p.MaPhieuNhap)); };
            nut.Controls.Add(dong); nut.Controls.Add(btnNhap); nut.Controls.Add(btnIn);
            t.Controls.Add(nut, 0, 1);
            Controls.Add(t);
            Nap();
        }

        // Phiếu chờ xác nhận chỉ được nhập kho; chỉ phiếu đã nhập kho mới in được
        private void CapNhatNut()
        {
            var p = Chon();
            btnNhap.Enabled = p?.ChoXacNhan == true;
            btnIn.Enabled = p != null && !p.ChoXacNhan;
        }

        private PhieuNhapDTO? Chon() => grid.SelectedRows.Count > 0 ? (PhieuNhapDTO)grid.SelectedRows[0].Tag! : null;

        private void Nap()
        {
            grid.Rows.Clear();
            foreach (var p in _ds)
            {
                int i = grid.Rows.Add(p.MaHienThi, p.NhaCungCap, p.NgayNhap.ToString("dd/MM/yyyy"), p.SoDong, p.TongTien.ToString("N0", Vi) + " ₫", p.TenTrangThai);
                grid.Rows[i].Tag = p;
            }
            grid.ClearSelection();
        }

        private async Task NhapKho()
        {
            var p = Chon();
            if (p == null || !p.ChoXacNhan) return;
            try
            {
                if (MessageBox.Show("Nhập kho phiếu " + p.MaHienThi + " (" + p.TongTien.ToString("N0", Vi) + " ₫)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await _service.XacNhanPhieuAsync(p.MaPhieuNhap);
                _ds = await _service.LayDanhSachAsync();
                Nap();
                GiaoDien.ThongBao("Đã nhập kho phiếu " + p.MaHienThi + ".");
                CapNhatNut();
                if (LuminaApp.GUI.Controls.InChungTu.HoiIn(this, "phiếu nhập " + p.MaHienThi))
                    await LuminaApp.GUI.Controls.InChungTu.InAsync(this, sv => sv.PhieuNhapAsync(p.MaPhieuNhap));
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
