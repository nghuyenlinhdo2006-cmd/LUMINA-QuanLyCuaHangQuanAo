using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TonKho
{
    // Quản lý tồn kho: thống kê nhanh, tra cứu theo biến thể và lịch sử biến động của biến thể đang chọn.
    // Giao diện nằm trong UcTonKho.Designer.cs (kéo thả được).
    public partial class UcTonKho : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private TonKhoService _service = null!;

        private LocTonKhoDTO _loc = new LocTonKhoDTO();
        private List<DongTonKhoDTO> _ds = new List<DongTonKhoDTO>();
        private bool _dangNap;

        public UcTonKho()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(grid, 46);
            DungChung.KieuLuoiThietKe(gridLS, 44);
            DungChung.GanHop(pnlTim, txtTim); DungChung.GanHop(pnlThuongHieu, cboThuongHieu); DungChung.GanHop(pnlMau, cboMau);
            DungChung.GanHop(pnlCo, cboCo); DungChung.GanHop(pnlTrangThai, cboTrangThai);
            if (DesignMode) return;

            bool ghi = PhienDangNhap.CoQuyenGhi(ChucNang.TonKho);
            btnKiemKe.Visible = ghi;
            if (!ghi) tlpTim.ColumnStyles[6].Width = 0;
            cboTrangThai.SelectedIndex = 0;
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            cboTrangThai.SelectedIndexChanged += async (s, e) => { if (_loc != null) await TaiAsync(); };
            btnTimKiem.Click += async (s, e) => await TaiAsync();
            btnKiemKe.Click += async (s, e) => await KiemKe();
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.SelectionChanged += async (s, e) => await KhiChon();
            grid.CellPainting += Grid_CellPainting;
            gridLS.DefaultCellStyle.SelectionBackColor = Color.White;
            gridLS.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            Load += async (s, e) => { ActiveControl = grid; await KhoiTaoAsync(); };
        }

        public UcTonKho(TonKhoService service) : this()
        {
            _service = service;
            lblGhiChu.Text = "Ngưỡng cảnh báo: tồn từ " + _service.DinhMucTon + " sản phẩm trở xuống.";
            lblBienTheSapHetCon15.Text = "Biến thể sắp hết (còn 1 - " + _service.DinhMucTon + ")";
        }

        // Vạch chọn bên trái và chip trạng thái
        private void Grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            bool chon = grid.Rows[e.RowIndex].Selected;

            if (e.ColumnIndex == 0 && chon)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                using var b = new SolidBrush(GiaoDien.Chu);
                e.Graphics!.FillRectangle(b, e.CellBounds.X, e.CellBounds.Y, 3, e.CellBounds.Height);
                e.Handled = true;
            }
            else if (e.ColumnIndex == 5)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                var (nen, chu) = MauChip(text);
                using var f = new Font(GiaoDien.Font, 8.5f);
                Size sz = TextRenderer.MeasureText(text, f);
                int rong = Math.Min(sz.Width + 24, e.CellBounds.Width - 12);
                var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, rong, 26);
                var smCu = e.Graphics!.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.RoundRect(chip, 13))
                using (var b = new SolidBrush(nen))
                    e.Graphics.FillPath(b, path);
                TextRenderer.DrawText(e.Graphics, text, f, chip, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Graphics.SmoothingMode = smCu;
                using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            }
        }

        private static (Color nen, Color chu) MauChip(string t)
        {
            switch (t)
            {
                case "Đủ hàng": return (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);
                case "Sắp hết hàng": return (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12));
                default: return (Color.FromArgb(0xFB, 0xE3, 0xE3), GiaoDien.Do);
            }
        }

        private string TrangThai(int ton) => ton <= 0 ? "Hết hàng" : ton <= _service.DinhMucTon ? "Sắp hết hàng" : "Đủ hàng";

        // ---------- Dữ liệu ----------
        private async Task KhoiTaoAsync()
        {
            try
            {
                _loc = await _service.LayBoLocAsync();
                NapCombo(cboThuongHieu, "Mọi thương hiệu", _loc.ThuongHieu);
                NapCombo(cboMau, "Mọi màu", _loc.MauSac);
                NapCombo(cboCo, "Mọi kích cỡ", _loc.KichCo);
                await TaiAsync();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private static void NapCombo(ComboBox c, string tatCa, List<(int Ma, string Ten)> ds)
        {
            c.Items.Clear();
            c.Items.Add(tatCa);
            foreach (var x in ds) c.Items.Add(x.Ten);
            c.SelectedIndex = 0;
        }

        private static int? Ma(ComboBox c, List<(int Ma, string Ten)> ds) => c.SelectedIndex > 0 ? ds[c.SelectedIndex - 1].Ma : null;

        private async Task TaiAsync()
        {
            try
            {
                var tong = await _service.TongHopAsync();
                lblSanPham.Text = tong.SoSanPham.ToString("N0", Vi);
                lblTongTon.Text = tong.TongTon.ToString("N0", Vi) + " SP";
                lblSapHet.Text = tong.BienTheSapHet.ToString("N0", Vi);
                lblHetHang.Text = tong.BienTheHetHang.ToString("N0", Vi);

                _ds = await _service.TimAsync(txtTim.Text, Ma(cboThuongHieu, _loc.ThuongHieu), Ma(cboMau, _loc.MauSac), Ma(cboCo, _loc.KichCo), cboTrangThai.SelectedIndex > 0 ? cboTrangThai.SelectedIndex - 1 : null);
                DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(d => new[] { d.MaHienThi, d.TenSanPham }));
            }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var d in _ds)
            {
                int i = grid.Rows.Add(d.MaHienThi, d.TenSanPham, d.MauSac, d.KichCo, d.SoLuongTon, TrangThai(d.SoLuongTon));
                grid.Rows[i].Tag = d.MaBienThe;
            }
            grid.ClearSelection();
            _dangNap = false;

            if (grid.Rows.Count > 0) { grid.Rows[0].Selected = true; grid.CurrentCell = grid.Rows[0].Cells[0]; }
            else await KhiChon();
        }

        // Kiểm kê biến thể đang chọn: nhập số đếm thực tế, hệ thống ghi chênh lệch vào lịch sử kho
        private async Task KiemKe()
        {
            DongTonKhoDTO? d = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(x => x.MaBienThe == (int)grid.SelectedRows[0].Tag!) : null;
            if (d == null) { GiaoDien.Loi(new InvalidOperationException("Hãy chọn một biến thể cần kiểm kê.")); return; }

            using var f = new Form { Text = "Kiểm kê tồn kho", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(LogicalToDeviceUnits(420), LogicalToDeviceUnits(220)), Font = new Font(GiaoDien.Font, 9.5f) };
            int U(int v) => LogicalToDeviceUnits(v);
            var l1 = new Label { Text = d.TenSanPham + " · " + d.MauSac + " / " + d.KichCo + "\nTồn trên hệ thống: " + d.SoLuongTon, AutoSize = true, Left = U(14), Top = U(12) };
            var l2 = new Label { Text = "Số lượng đếm thực tế:", AutoSize = true, Left = U(14), Top = U(64) };
            var so = new NumericUpDown { Left = U(190), Top = U(60), Width = U(100), Minimum = 0, Maximum = 1000000, Value = d.SoLuongTon };
            var l3 = new Label { Text = "Ghi chú:", AutoSize = true, Left = U(14), Top = U(102) };
            var gc = new TextBox { Left = U(190), Top = U(98), Width = U(216) };
            var ok = new Button { Text = "Lưu kiểm kê", DialogResult = DialogResult.OK, Left = U(180), Top = U(160), Width = U(130), Height = U(36) };
            var no = new Button { Text = "Đóng", DialogResult = DialogResult.Cancel, Left = U(320), Top = U(160), Width = U(86), Height = U(36) };
            f.Controls.AddRange(new Control[] { l1, l2, so, l3, gc, ok, no });
            f.AcceptButton = ok; f.CancelButton = no;
            if (f.ShowDialog(FindForm()) != DialogResult.OK) return;
            try
            {
                int chenh = await _service.KiemKeAsync(d.MaBienThe, (int)so.Value, gc.Text);
                GiaoDien.ThongBao(chenh == 0 ? "Số liệu khớp, không cần điều chỉnh." : "Đã điều chỉnh tồn " + (chenh > 0 ? "+" : "") + chenh + ".");
                await TaiAsync();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private async Task KhiChon()
        {
            if (_dangNap) return;
            DongTonKhoDTO? d = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(x => x.MaBienThe == (int)grid.SelectedRows[0].Tag!) : null;
            gridLS.Rows.Clear();
            if (d == null) { lblPhuLS.Text = "Chọn một biến thể ở danh sách bên trái."; return; }
            lblPhuLS.Text = d.MaHienThi + " · " + d.MauSac + " / " + d.KichCo;
            try
            {
                foreach (var l in await _service.LichSuAsync(d.MaBienThe))
                    gridLS.Rows.Add(l.Ngay.ToString("dd/MM  HH:mm"), l.MoTa,
                        (l.SoLuongThayDoi > 0 ? "+" : l.SoLuongThayDoi < 0 ? "−" : "") + Math.Abs(l.SoLuongThayDoi), l.SoLuongSau);
                gridLS.ClearSelection();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

    }
}
