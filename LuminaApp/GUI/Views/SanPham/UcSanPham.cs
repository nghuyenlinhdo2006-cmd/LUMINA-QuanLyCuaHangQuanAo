using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.SanPham
{
    // Quản lý sản phẩm: tra cứu, thêm/sửa/ngừng bán sản phẩm và quản lý biến thể (màu + cỡ).
    // Giao diện nằm trong UcSanPham.Designer.cs (kéo thả được).
    public partial class UcSanPham : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private enum CheDo { Xem, Sua, Them }

        private SanPhamService _service = null!;
        private List<BienTheQLDTO> _bienTheHienCo = new();
        private List<LuaChonDTO> _thuongHieu = new List<LuaChonDTO>();
        private List<LuaChonDTO> _thuongHieuHoatDong = new List<LuaChonDTO>();
        private List<SanPhamQLDTO> _ds = new List<SanPhamQLDTO>();
        private SanPhamQLDTO? _chon;
        private CheDo _cheDo = CheDo.Xem;
        private bool _dangNap;

        public UcSanPham()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 48);
            KieuLuoiThietKe(gridBT, 40);
            GanHop(pnlTim, txtTim); GanHop(pnlThuongHieuLoc, cboThuongHieuLoc); GanHop(pnlTrangThai, cboTrangThai);
            GanHop(pnlMa, txtMa); GanHop(pnlThuongHieu, cboThuongHieu); GanHop(pnlThuongHieu, txtThuongHieu);
            SoChiNhap(txtGia); GanHop(pnlTen, txtTen); GanHop(pnlGia, txtGia);
            LamChiDoc(pnlMa, txtMa, true); LamChiDoc(pnlThuongHieu, txtThuongHieu, true);
            if (DesignMode) return;

            cboTrangThai.SelectedIndex = 0;
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            btnTimKiem.Click += async (s, e) => await TaiAsync();
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.CellPainting += (s, e) => VeO(grid, e, 5, MauChipBan);
            grid.SelectionChanged += async (s, e) => await KhiChon();
            btnThem.Click += async (s, e) => await Chay(BatDauThem);
            btnBoChon.Click += (s, e) => BoChon();
            btnNgung.Click += async (s, e) => await Chay(DoiTrangThai);
            btnXoa.Click += async (s, e) => await Chay(Xoa);

            cboThuongHieu.DropDown += (s, e) => { if (_cheDo == CheDo.Xem) BeginInvoke(new Action(() => cboThuongHieu.DroppedDown = false)); };
            gridBT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridBT.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            gridBT.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            btnLuu.Click += async (s, e) => await Chay(Luu);
            btnThemBT.Click += async (s, e) => await Chay(() => ThemBienThe());
            btnSuaGia.Click += async (s, e) => await Chay(SuaGiaBienThe);
            gridBT.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0 && btnSuaGia.Enabled) await Chay(SuaGiaBienThe); };

            DatCheDo(CheDo.Xem);
            Load += async (s, e) => { ActiveControl = grid; await KhoiTaoAsync(); };
        }

        public UcSanPham(SanPhamService service) : this()
        {
            _service = service;
        }

        private static (Color nen, Color chu) MauChipBan(string t) =>
            t == "Ngừng bán" ? (Color.FromArgb(0xF3, 0xF1, 0xF2), GiaoDien.Muted) : (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);

        private static string Tien(decimal? v) => v == null ? "—" : v.Value.ToString("N0", Vi) + " ₫";

        // ---------- Trạng thái form ----------
        private void DatCheDo(CheDo cd)
        {
            _cheDo = cd;
            bool sua = cd != CheDo.Xem;
            LamChiDoc(pnlTen, txtTen, !sua);
            LamChiDoc(pnlGia, txtGia, !sua);
            cboThuongHieu.BackColor = sua ? Color.White : Color.FromArgb(0xF8, 0xF5, 0xF6);
            cboThuongHieu.ForeColor = sua ? GiaoDien.Text : GiaoDien.Muted;
            pnlThuongHieu.FillColor = cboThuongHieu.BackColor; pnlThuongHieu.Invalidate();
            btnLuu.Enabled = sua;
            btnThemBT.Enabled = cd == CheDo.Xem && _chon != null;
            btnSuaGia.Enabled = btnThemBT.Enabled;
            btnNgung.Enabled = cd == CheDo.Xem && _chon != null;
            btnXoa.Enabled = cd == CheDo.Xem && _chon != null;
            btnThem.Enabled = cd == CheDo.Xem && _chon == null;   // đang chọn sản phẩm thì phải Bỏ chọn mới thêm mới được
            btnBoChon.Enabled = _chon != null || cd != CheDo.Xem;
            // xem chi tiết: thương hiệu hiện dạng chữ; chỉ khi thêm/sửa mới có danh sách thả xuống
            cboThuongHieu.Visible = sua; txtThuongHieu.Visible = !sua;
            pnlThuongHieu.FillColor = sua ? Color.White : Color.FromArgb(0xF8, 0xF5, 0xF6); pnlThuongHieu.Invalidate();
            if (sua) txtGia.Text = new string(txtGia.Text.Where(char.IsDigit).ToArray());
            if (_chon != null) btnNgung.Text = _chon.DangBan ? "Ngừng bán" : "Mở bán lại";
            // Khi sửa: chỉ liệt kê thương hiệu đang hoạt động (giữ lại thương hiệu hiện tại của sản phẩm)
            if (sua) NapThuongHieuForm();
            if (sua) txtTen.Focus();
        }

        private void NapThuongHieuForm()
        {
            int? hienTai = _chon?.MaThuongHieu;
            var ds = _cheDo == CheDo.Them ? _thuongHieuHoatDong
                : _thuongHieu.Where(x => _thuongHieuHoatDong.Any(h => h.Ma == x.Ma) || x.Ma == hienTai).ToList();
            object? giu = cboThuongHieu.SelectedItem;
            cboThuongHieu.Items.Clear();
            foreach (var x in ds) cboThuongHieu.Items.Add(x);
            if (hienTai != null && _cheDo != CheDo.Them) cboThuongHieu.SelectedItem = ds.FirstOrDefault(x => x.Ma == hienTai);
            else if (giu != null && cboThuongHieu.Items.Contains(giu)) cboThuongHieu.SelectedItem = giu;
            else if (cboThuongHieu.Items.Count > 0 && _cheDo == CheDo.Them) cboThuongHieu.SelectedIndex = -1;
        }

        private void HienForm(SanPhamQLDTO? s)
        {
            txtMa.Text = s?.MaHienThi ?? "";
            txtTen.Text = s?.TenSanPham ?? "";
            txtGia.Text = s?.GiaBan == null ? "" : s.GiaBan.Value.ToString("N0", Vi);
            txtThuongHieu.Text = s == null ? "" : _thuongHieu.FirstOrDefault(x => x.Ma == s.MaThuongHieu)?.Ten ?? "";
            cboThuongHieu.Items.Clear();
            if (s != null)
            {
                var th = _thuongHieu.FirstOrDefault(x => x.Ma == s.MaThuongHieu);
                if (th != null) { cboThuongHieu.Items.Add(th); cboThuongHieu.SelectedIndex = 0; }
            }
        }

        // ---------- Dữ liệu ----------
        private async Task KhoiTaoAsync()
        {
            try
            {
                _thuongHieu = await _service.LayThuongHieuAsync(false);
                _thuongHieuHoatDong = await _service.LayThuongHieuAsync(true);
                cboThuongHieuLoc.Items.Clear();
                cboThuongHieuLoc.Items.Add("Mọi thương hiệu");
                foreach (var x in _thuongHieu) cboThuongHieuLoc.Items.Add(x.Ten);
                cboThuongHieuLoc.SelectedIndex = 0;
                await TaiAsync();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private async Task TaiAsync(int? chonLai = null)
        {
            int? maTh = cboThuongHieuLoc.SelectedIndex > 0 ? _thuongHieu[cboThuongHieuLoc.SelectedIndex - 1].Ma : null;
            bool? ban = cboTrangThai.SelectedIndex == 1 ? true : cboTrangThai.SelectedIndex == 2 ? false : null;
            try { _ds = await _service.TimAsync(txtTim.Text, maTh, ban); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(s => new[] { s.MaHienThi, s.TenSanPham }));

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var s in _ds)
            {
                int i = grid.Rows.Add(s.MaHienThi, s.TenSanPham, s.TenThuongHieu, Tien(s.GiaBan), s.SoBienThe, s.DangBan ? "Đang bán" : "Ngừng bán");
                grid.Rows[i].Tag = s.MaSanPham;
            }
            grid.ClearSelection();
            _dangNap = false;

            DataGridViewRow? dong = null;
            if (chonLai != null) dong = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Tag! == chonLai);
            dong ??= grid.Rows.Count > 0 ? grid.Rows[0] : null;
            if (dong != null) { dong.Selected = true; grid.CurrentCell = dong.Cells[0]; }
            else await KhiChon();
        }

        private async Task KhiChon()
        {
            if (_dangNap) return;
            if (_cheDo == CheDo.Them) _cheDo = CheDo.Xem;
            _chon = grid.SelectedRows.Count > 0 ? _ds.FirstOrDefault(d => d.MaSanPham == (int)grid.SelectedRows[0].Tag!) : null;
            lblPhuDS.Text = _ds.Count + " sản phẩm" + (_chon != null ? " · Đang chọn " + _chon.MaHienThi : "");
            HienForm(_chon);
            DatCheDo(CheDo.Xem);
            await NapBienTheAsync();
        }

        private async Task NapBienTheAsync()
        {
            gridBT.Rows.Clear(); _bienTheHienCo = new List<BienTheQLDTO>();
            if (_chon == null) return;
            try
            {
                _bienTheHienCo = await _service.LayBienTheAsync(_chon.MaSanPham);
                foreach (var b in _bienTheHienCo) { int i = gridBT.Rows.Add(b.MauSac, b.KichCo, b.SoLuongTon, Tien(b.GiaBan), Tien(b.GiaNhap)); gridBT.Rows[i].Tag = b.MaBienThe; }
                gridBT.ClearSelection();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        // ---------- Thao tác ----------
        // Bỏ chọn sản phẩm đang xem/thêm/sửa: form về trống, được phép Thêm mới
        private void BoChon()
        {
            _dangNap = true; grid.ClearSelection(); _dangNap = false;
            _chon = null;
            HienForm(null);
            gridBT.Rows.Clear(); _bienTheHienCo = new List<BienTheQLDTO>();
            lblPhuDS.Text = _ds.Count + " sản phẩm";
            DatCheDo(CheDo.Xem);
        }

        // Ô giá: chỉ nhận chữ số (chặn chữ, dấu chấm, dấu phẩy, ký tự đặc biệt, cả khi dán)
        private static void SoChiNhap(TextBox tb)
        {
            tb.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            tb.TextChanged += (s, e) =>
            {
                if (tb.ReadOnly) return;
                string sach = new string(tb.Text.Where(char.IsDigit).ToArray());
                if (sach != tb.Text) { int vt = tb.SelectionStart; tb.Text = sach; tb.SelectionStart = Math.Min(vt, sach.Length); }
            };
        }

        private async Task BatDauThem()
        {
            int maTiep = await _service.LayMaTiepTheoAsync();
            _dangNap = true; grid.ClearSelection(); _dangNap = false;
            _chon = null;
            HienForm(null);
            gridBT.Rows.Clear(); _bienTheHienCo = new List<BienTheQLDTO>();
            lblPhuDS.Text = _ds.Count + " sản phẩm · Đang thêm sản phẩm mới";
            txtMa.Text = "SP-" + maTiep.ToString("D3");
            DatCheDo(CheDo.Them);
        }

        private async Task Luu()
        {
            int maTh = (cboThuongHieu.SelectedItem as LuaChonDTO)?.Ma ?? 0;
            decimal? gia = null;
            string chuSo = new string(txtGia.Text.Where(char.IsDigit).ToArray());
            if (chuSo.Length > 0) gia = decimal.Parse(chuSo, Vi);

            if (_cheDo == CheDo.Them)
            {
                int ma = await _service.ThemAsync(txtTen.Text, maTh);
                GiaoDien.ThongBao("Đã thêm sản phẩm. Giá bán lưu theo từng biến thể (màu, cỡ): hãy thêm biến thể đầu tiên.");
                _cheDo = CheDo.Xem;
                await TaiAsync(ma);
                await ThemBienThe(gia);   // giá bán là của biến thể: mở sẵn hộp thêm biến thể với giá vừa nhập
            }
            else if (_chon != null)
            {
                int ma = _chon.MaSanPham;
                await _service.SuaAsync(ma, txtTen.Text, maTh, gia);
                _cheDo = CheDo.Xem;
                await TaiAsync(ma);
            }
        }

        private async Task DoiTrangThai()
        {
            if (_chon == null) return;
            bool moLai = !_chon.DangBan;
            string hoi = moLai ? "Mở bán lại \"" + _chon.TenSanPham + "\"?" : "Ngừng bán \"" + _chon.TenSanPham + "\"? Sản phẩm sẽ không còn hiện ở màn hình bán hàng.";
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int ma = _chon.MaSanPham;
            await _service.DoiTrangThaiAsync(ma, moLai);
            // giữ sản phẩm hiện trên màn hình: nếu bộ lọc đang ẩn nó thì chuyển về "Mọi trạng thái"
            if (cboTrangThai.SelectedIndex != 0) cboTrangThai.SelectedIndex = 0;
            await TaiAsync(ma);
        }

        private async Task Xoa()
        {
            if (_chon == null) return;
            if (MessageBox.Show("Xóa vĩnh viễn sản phẩm \"" + _chon.TenSanPham + "\" cùng các biến thể của nó?\nKhông thể hoàn tác. Sản phẩm đã có giao dịch sẽ không xóa được (hãy chọn Ngừng bán).",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await _service.XoaAsync(_chon.MaSanPham);
            _chon = null;
            await TaiAsync();
            GiaoDien.ThongBao("Đã xóa sản phẩm.");
        }

        private async Task ThemBienThe(decimal? giaGoiY = null)
        {
            if (_chon == null) return;
            var mau = await _service.LayMauAsync();
            var co = await _service.LayCoAsync();
            _bienTheHienCo = await _service.LayBienTheAsync(_chon.MaSanPham);
            decimal giaMacDinh = giaGoiY ?? _chon.GiaBan ?? 0;
            var kq = HopThoaiBienThe(mau, co, giaMacDinh);
            if (kq == null) return;
            var (them, boQua) = await _service.ThemNhieuBienTheAsync(_chon.MaSanPham, kq.Value.cacCap, kq.Value.giaBan, kq.Value.giaNhap);
            int ma = _chon.MaSanPham;
            await TaiAsync(ma);
            GiaoDien.ThongBao("Đã thêm " + them + " biến thể" + (boQua > 0 ? " (bỏ qua " + boQua + " tổ hợp đã có)." : "."));
        }

        // Hộp thoại thêm biến thể: ma trận màu (hàng) × cỡ (cột). Ô đã có biến thể hiện sẵn dấu tick và bị khóa; chỉ tick được ô chưa có.
        private (List<(int maMau, int maCo)> cacCap, decimal giaBan, decimal giaNhap)? HopThoaiBienThe(List<LuaChonDTO> mau, List<LuaChonDTO> co, decimal giaBan)
        {
            int rongO = Math.Max(60, Math.Min(90, 330 / Math.Max(1, co.Count)));
            int rongTen = 110;
            int rongBang = rongTen + rongO * co.Count + 6;
            int rongForm = Math.Max(460, rongBang + 60);
            int caoBang = Math.Min(230, 34 + 30 * mau.Count);
            using var f = new Form
            {
                Text = "Thêm biến thể", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White,
                Font = new Font(GiaoDien.Font, 10f), AutoScaleMode = AutoScaleMode.Dpi, ClientSize = new Size(rongForm, caoBang + 290)
            };
            var dam = new Font(GiaoDien.Font, 9f, FontStyle.Bold);
            f.Controls.Add(new Label { Text = "Chọn các biến thể (màu × cỡ) chưa có", AutoSize = true, Left = 20, Top = 14, Font = dam });
            f.Controls.Add(new Label { Text = "Ô xám đã tick là biến thể đã tồn tại của sản phẩm này.", AutoSize = true, Left = 20, Top = 36, ForeColor = GiaoDien.Muted, Font = new Font(GiaoDien.Font, 8.5f) });
            var khung = new Panel { Left = 20, Top = 64, Width = rongForm - 40, Height = caoBang, AutoScroll = true, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            var luoi = new TableLayoutPanel { AutoSize = true, ColumnCount = co.Count + 1, RowCount = mau.Count + 1, BackColor = Color.White, Location = new Point(0, 0) };
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rongTen));
            foreach (var _ in co) luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rongO));
            for (int j = 0; j < co.Count; j++) luoi.Controls.Add(new Label { Text = co[j].Ten, Font = dam, AutoSize = false, Dock = DockStyle.Fill, Height = 28, TextAlign = ContentAlignment.MiddleCenter }, j + 1, 0);
            var oTick = new List<(CheckBox cb, int maMau, int maCo)>();
            for (int i = 0; i < mau.Count; i++)
            {
                luoi.Controls.Add(new Label { Text = mau[i].Ten, AutoSize = false, Dock = DockStyle.Fill, Height = 28, TextAlign = ContentAlignment.MiddleLeft }, 0, i + 1);
                for (int j = 0; j < co.Count; j++)
                {
                    bool daCo = _bienTheHienCo.Any(b => b.MaMauSac == mau[i].Ma && b.MaKichCo == co[j].Ma);
                    var cb = new CheckBox { Checked = daCo, Enabled = !daCo, Anchor = AnchorStyles.None, AutoSize = true };
                    if (!daCo) oTick.Add((cb, mau[i].Ma, co[j].Ma));
                    luoi.Controls.Add(cb, j + 1, i + 1);
                }
            }
            khung.Controls.Add(luoi);
            int y = 64 + caoBang + 14;
            var txtBan = new TextBox { Left = 20, Top = y + 24, Width = (rongForm - 60) / 2, Text = giaBan > 0 ? giaBan.ToString("0") : "" };
            var txtNhap = new TextBox { Left = 40 + (rongForm - 60) / 2, Top = y + 24, Width = (rongForm - 60) / 2, Text = "" };
            SoChiNhap(txtBan); SoChiNhap(txtNhap);
            f.Controls.Add(new Label { Text = "Giá bán (₫)", AutoSize = true, Left = 20, Top = y, Font = dam });
            f.Controls.Add(new Label { Text = "Giá nhập (₫)", AutoSize = true, Left = txtNhap.Left, Top = y, Font = dam });
            var lblDem = new Label { AutoSize = true, Left = 20, Top = y + 62, ForeColor = GiaoDien.Muted, Font = new Font(GiaoDien.Font, 9f) };
            var lblGhi = new Label { Text = "Tồn kho ban đầu là 0; tăng bằng phiếu nhập kho.", AutoSize = true, Left = 20, Top = y + 88, ForeColor = GiaoDien.Muted, Font = new Font(GiaoDien.Font, 8.5f) };
            void CapNhat() => lblDem.Text = oTick.Count == 0 ? "Sản phẩm đã có đủ mọi tổ hợp màu × cỡ." : "Sẽ tạo " + oTick.Count(x => x.cb.Checked) + " biến thể mới";
            foreach (var x in oTick) x.cb.CheckedChanged += (s, e) => CapNhat();
            CapNhat();
            var ok = new RoundedButton { Text = "Thêm", Left = rongForm - 210, Top = y + 124, Width = 90, Height = 36, Radius = 8 };
            var huy = new RoundedButton { Text = "Hủy", Left = rongForm - 110, Top = y + 124, Width = 90, Height = 36, Radius = 8, DialogResult = DialogResult.Cancel,
                NormalColor = Color.White, HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4), BorderColor = GiaoDien.VienNut, ForeColor = GiaoDien.Text };
            f.Controls.AddRange(new Control[] { khung, txtBan, txtNhap, lblDem, lblGhi, ok, huy });
            f.ClientSize = new Size(rongForm, y + 176);
            f.CancelButton = huy; f.AcceptButton = ok;
            (List<(int maMau, int maCo)>, decimal, decimal)? kq = null;
            ok.Click += (s, e) =>
            {
                var chon = oTick.Where(x => x.cb.Checked).Select(x => (x.maMau, x.maCo)).ToList();
                if (chon.Count == 0)
                { MessageBox.Show("Vui lòng tick ít nhất một biến thể chưa có.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtBan.Text.Replace(".", "").Replace(",", ""), out decimal b) || b <= 0)
                { MessageBox.Show("Giá bán không hợp lệ.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtNhap.Text.Replace(".", "").Replace(",", ""), out decimal n) || n <= 0)
                { MessageBox.Show("Vui lòng nhập giá nhập (bắt buộc, lớn hơn 0).", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (n > b) { MessageBox.Show("Giá nhập không được lớn hơn giá bán.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                kq = (chon, b, n);
                f.DialogResult = DialogResult.OK;
            };
            if (f.ShowDialog(this) != DialogResult.OK || kq == null) return null;
            return (kq.Value.Item1, kq.Value.Item2, kq.Value.Item3);
        }

        private async Task SuaGiaBienThe()
        {
            if (_chon == null || gridBT.CurrentRow?.Tag is not int maBt) { GiaoDien.ThongBao("Hãy chọn một dòng biến thể trong bảng để sửa giá."); return; }
            var b = _bienTheHienCo.First(x => x.MaBienThe == maBt);
            using var f = new Form
            {
                Text = "Sửa giá biến thể", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White,
                Font = new Font(GiaoDien.Font, 10f), AutoScaleMode = AutoScaleMode.Dpi, ClientSize = new Size(400, 230)
            };
            var dam = new Font(GiaoDien.Font, 9f, FontStyle.Bold);
            f.Controls.Add(new Label { Text = _chon.TenSanPham + " — " + b.MauSac + " / " + b.KichCo, AutoSize = true, Left = 20, Top = 16, Font = dam });
            var txtBan = new TextBox { Left = 20, Top = 76, Width = 170, Text = b.GiaBan.ToString("0") };
            var txtNhap = new TextBox { Left = 210, Top = 76, Width = 170, Text = b.GiaNhap.ToString("0") };
            SoChiNhap(txtBan); SoChiNhap(txtNhap);
            f.Controls.Add(new Label { Text = "Giá bán (₫)", AutoSize = true, Left = 20, Top = 52, Font = dam });
            f.Controls.Add(new Label { Text = "Giá nhập (₫)", AutoSize = true, Left = 210, Top = 52, Font = dam });
            f.Controls.Add(new Label { Text = "Chỉ đổi giá của biến thể này; tồn kho giữ nguyên.\nĐơn đã bán vẫn giữ giá lúc bán.", AutoSize = true, Left = 20, Top = 116, ForeColor = GiaoDien.Muted, Font = new Font(GiaoDien.Font, 8.5f) });
            var ok = new RoundedButton { Text = "Lưu", Left = 190, Top = 170, Width = 90, Height = 36, Radius = 8 };
            var huy = new RoundedButton { Text = "Hủy", Left = 290, Top = 170, Width = 90, Height = 36, Radius = 8, DialogResult = DialogResult.Cancel,
                NormalColor = Color.White, HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4), BorderColor = GiaoDien.VienNut, ForeColor = GiaoDien.Text };
            f.Controls.AddRange(new Control[] { txtBan, txtNhap, ok, huy });
            f.CancelButton = huy; f.AcceptButton = ok;
            decimal gb = 0, gn = 0;
            ok.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtBan.Text.Replace(".", "").Replace(",", ""), out gb) || gb <= 0)
                { MessageBox.Show("Giá bán không hợp lệ.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtNhap.Text.Replace(".", "").Replace(",", ""), out gn) || gn <= 0)
                { MessageBox.Show("Vui lòng nhập giá nhập (bắt buộc, lớn hơn 0).", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (gn > gb) { MessageBox.Show("Giá nhập không được lớn hơn giá bán.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                f.DialogResult = DialogResult.OK;
            };
            if (f.ShowDialog(this) != DialogResult.OK) return;
            await _service.SuaGiaBienTheAsync(maBt, gb, gn);
            int ma = _chon.MaSanPham;
            await TaiAsync(ma);
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
