using System.Drawing.Drawing2D;
using LuminaApp.Common;

namespace LuminaApp.GUI.Controls
{
    // Các hàm dựng giao diện dùng chung cho các trang kiểu LUMINA (thẻ bo góc, ô nhập có khung, bảng, nhãn trạng thái).
    public static class DungChung
    {
        public static RoundedPanel TaoKhung() => new RoundedPanel
        {
            Dock = DockStyle.Fill, BackColor = GiaoDien.Nen, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 8
        };

        public static Label Nhan(string text, float size, FontStyle style, Color mau, Color nen) => new Label
        {
            Text = text, AutoSize = true, ForeColor = mau, BackColor = nen, Font = new Font(GiaoDien.Font, size, style)
        };

        // Đặt nhãn "duoi" ngay dưới nhãn "tren" (theo cạnh dưới thật, không phụ thuộc DPI)
        public static void XepDuoi(Label tren, Label duoi, int cach)
        {
            void Xep() => duoi.Top = tren.Bottom + cach;
            tren.SizeChanged += (s, e) => Xep();
            tren.LocationChanged += (s, e) => Xep();
            Xep();
        }

        // Khung bo góc có viền bao quanh TextBox / ComboBox
        public static RoundedPanel Hop(Control o, string? goiY = null)
        {
            var kv = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 6, Margin = new Padding(0) };
            if (o is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None; tb.BackColor = Color.White;
                if (!string.IsNullOrEmpty(goiY)) tb.PlaceholderText = goiY;
                tb.Enter += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                tb.Leave += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            else if (o is ComboBox c)
            {
                c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat; c.BackColor = Color.White;
                c.DropDown += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                c.DropDownClosed += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            o.Font = new Font(GiaoDien.Font, 10f);
            kv.Controls.Add(o);
            kv.Resize += (s, e) =>
            {
                o.Width = Math.Max(10, kv.Width - 20);
                o.Left = 10;
                o.Top = Math.Max(0, (kv.Height - o.Height) / 2);
            };
            return kv;
        }

        // Dành cho màn hình dựng bằng Designer: gắn hành vi cho khung đã đặt sẵn trên Designer (viền đổi màu khi focus, căn giữa ô nhập)
        public static void GanHop(RoundedPanel kv, Control o, string? goiY = null)
        {
            if (o is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None; tb.BackColor = Color.White;
                if (!string.IsNullOrEmpty(goiY)) tb.PlaceholderText = goiY;
                tb.Enter += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                tb.Leave += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            else if (o is ComboBox c)
            {
                c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat; c.BackColor = Color.White;
                c.DropDown += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                c.DropDownClosed += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            void Xep() { o.Width = Math.Max(10, kv.Width - 2 * Math.Max(1, kv.DeviceDpi * 10 / 96)); o.Left = kv.DeviceDpi * 10 / 96; o.Top = Math.Max(0, (kv.Height - o.Height) / 2); }
            kv.Resize += (s, e) => Xep();
            Xep();
        }

        // Kiểu bảng cho màn hình Designer: kích thước tính theo 96 DPI, AutoScale của UserControl sẽ nhân theo DPI máy
        public static void KieuLuoiThietKe(DataGridView g, int caoDong)
        {
            GiaoDien.TaoKieuLuoi(g);
            g.Dock = DockStyle.Fill;
            g.RowTemplate.Height = caoDong;
            g.ColumnHeadersHeight = 38;
            g.AllowUserToResizeRows = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            g.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
        }

        // Ô nhập chỉ đọc (nền xám nhạt)
        public static void LamChiDoc(RoundedPanel khung, TextBox tb, bool chiDoc)
        {
            Color nen = chiDoc ? Color.FromArgb(0xF8, 0xF5, 0xF6) : Color.White;
            tb.ReadOnly = chiDoc; tb.BackColor = nen; khung.FillColor = nen;
            tb.ForeColor = chiDoc ? GiaoDien.Muted : GiaoDien.Text;
            tb.TabStop = !chiDoc; tb.Cursor = chiDoc ? Cursors.Default : Cursors.IBeam;
            if (!(tb.Tag is "chiDocDaGan"))
            {
                tb.Tag = "chiDocDaGan";
                // ô chỉ đọc không nhận con trỏ: bấm vào thì chuyển sang ô kế tiếp
                tb.Enter += (s, e) => { if (tb.ReadOnly) tb.BeginInvoke(new Action(() => { if (tb.ReadOnly && tb.Focused && !(tb.FindForm()?.SelectNextControl(tb, true, true, true, true) ?? false)) tb.Parent?.Focus(); })); };
            }
            khung.Invalidate();
        }

        public static RoundedButton NutChinh(string text, Control canDpi, int rong = 0, int cao = 40)
        {
            var b = new RoundedButton { Text = text, Radius = 8, Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold), Margin = new Padding(0) };
            if (rong > 0) b.Size = new Size(canDpi.LogicalToDeviceUnits(rong), canDpi.LogicalToDeviceUnits(cao));
            return b;
        }

        public static RoundedButton NutPhu(string text, Control canDpi, int rong = 0, int cao = 40, Color? mauChu = null)
        {
            var b = NutChinh(text, canDpi, rong, cao);
            b.NormalColor = Color.White; b.HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            b.BorderColor = GiaoDien.VienNut; b.ForeColor = mauChu ?? GiaoDien.Text;
            return b;
        }

        public static void KieuLuoi(DataGridView g, Control canDpi, int caoDong)
        {
            GiaoDien.TaoKieuLuoi(g);
            g.Dock = DockStyle.Fill;
            g.RowTemplate.Height = canDpi.LogicalToDeviceUnits(caoDong);
            g.ColumnHeadersHeight = canDpi.LogicalToDeviceUnits(38);
            g.AllowUserToResizeRows = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            g.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
        }

        // Vạch chọn bên trái ở cột đầu (dòng đang chọn) + chip ở cột "cotChip" (nếu >= 0)
        public static void VeO(DataGridView g, DataGridViewCellPaintingEventArgs e, int cotChip, Func<string, (Color nen, Color chu)> mauChip)
        {
            if (e.RowIndex < 0) return;
            bool chon = g.Rows[e.RowIndex].Selected;

            if (e.ColumnIndex == 0 && chon)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                using var b = new SolidBrush(GiaoDien.Chu);
                e.Graphics!.FillRectangle(b, e.CellBounds.X, e.CellBounds.Y, 3, e.CellBounds.Height);
                e.Handled = true;
            }
            else if (e.ColumnIndex == cotChip)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                var (nen, chu) = mauChip(text);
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

        // Chip trạng thái hoạt động / ngừng
        public static (Color nen, Color chu) MauChipHoatDong(string t) =>
            t.StartsWith("Ng") ? (Color.FromArgb(0xF3, 0xF1, 0xF2), GiaoDien.Muted) : (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);

        // Gợi ý tìm kiếm: gõ 1 ký tự/số là hiện danh sách mã/tên chứa ký tự đó (không phân biệt dấu, hoa/thường).
        // Gọi lại sau mỗi lần tải dữ liệu để gộp thêm giá trị mới. Mũi tên lên/xuống chọn, Enter tìm, Esc đóng.
        public static void GoiYTimKiem(TextBox tb, IEnumerable<string?> giaTri) => GoiY.Cua(tb).Them(giaTri);

        // Xóa toàn bộ gợi ý của ô (khi đổi sang loại dữ liệu khác)
        public static void XoaGoiY(TextBox tb) => GoiY.Cua(tb).Xoa();

        public static List<string> LocGoiY(IEnumerable<string> ungVien, string tuKhoa, int toiDa = 8)
        {
            string q = VanBan.KhongDau(tuKhoa).Trim();
            if (q.Length == 0) return new List<string>();
            bool laSo = q.All(char.IsDigit);
            int so = laSo && q.Length < 9 ? int.Parse(q) : -1;
            var kq = new List<(int diem, string s)>();
            foreach (string c in ungVien)
            {
                string n = VanBan.KhongDau(c);
                int diem;
                var duoiSo = System.Text.RegularExpressions.Regex.Match(n, @"(\d+)$");
                if (laSo && so >= 0 && duoiSo.Success && duoiSo.Value.Length < 9 && int.Parse(duoiSo.Value) == so) diem = 0;   // gõ "1" -> TH-001
                else if (n.StartsWith(q, StringComparison.Ordinal)) diem = 1;
                else if (n.Contains(" " + q, StringComparison.Ordinal) || n.Contains("-" + q, StringComparison.Ordinal)) diem = 2;
                else if (n.Contains(q, StringComparison.Ordinal)) diem = 3;
                else continue;
                kq.Add((diem, c));
            }
            return kq.OrderBy(x => x.diem).ThenBy(x => x.s, StringComparer.CurrentCultureIgnoreCase).Select(x => x.s).Take(toiDa).ToList();
        }

        private sealed class GoiYList : ListBox
        {
            public int Ruot = -1;
            public GoiYList()
            {
                SetStyle(ControlStyles.Selectable, false);
                DrawMode = DrawMode.OwnerDrawFixed; BorderStyle = BorderStyle.None; IntegralHeight = false;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int i = IndexFromPoint(e.Location);
                if (i != Ruot) { Ruot = i; Invalidate(); }
            }

            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Ruot = -1; Invalidate(); }

            protected override void OnDrawItem(DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                bool chon = (e.State & DrawItemState.Selected) != 0 || e.Index == Ruot;
                using (var nen = new SolidBrush(chon ? Color.FromArgb(0xFD, 0xF1, 0xF4) : Color.White)) e.Graphics.FillRectangle(nen, e.Bounds);
                var vung = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, Convert.ToString(Items[e.Index]) ?? "", Font, vung, chon ? GiaoDien.ChuDam : GiaoDien.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        private sealed class GoiY
        {
            private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TextBox, GoiY> Bang = new();
            private readonly TextBox _tb;
            private readonly HashSet<string> _giaTri = new(StringComparer.CurrentCultureIgnoreCase);
            private readonly GoiYList _ds = new GoiYList();
            private readonly Panel _khung = new Panel { Visible = false, Padding = new Padding(1), BackColor = GiaoDien.VienNut };
            private bool _dangDien;

            public static GoiY Cua(TextBox tb) => Bang.TryGetValue(tb, out var g) ? g : Bang.GetValue(tb, t => new GoiY(t));

            private GoiY(TextBox tb)
            {
                _tb = tb;
                _ds.Dock = DockStyle.Fill; _khung.Controls.Add(_ds);
                _ds.Font = new Font(GiaoDien.Font, 10f); _ds.ForeColor = GiaoDien.Text; _ds.BackColor = Color.White;
                tb.TextChanged += (s, e) => { if (!_dangDien) CapNhat(); };
                tb.KeyDown += KhiPhim;
                tb.LostFocus += async (s, e) => { await Task.Delay(180); if (_ds.IsDisposed || !_ds.IsHandleCreated) return; if (!_ds.ClientRectangle.Contains(_ds.PointToClient(Cursor.Position))) An(); };
                tb.Disposed += (s, e) => _khung.Dispose();
                _ds.MouseDown += (s, e) =>
                {
                    int i = _ds.IndexFromPoint(e.Location);
                    if (i < 0) return;
                    Dien((string)_ds.Items[i]!);
                    An();
                    _tb.Focus();
                    _tb.BeginInvoke(new Action(() => SendKeys.Send("{ENTER}")));   // chọn xong thì tìm luôn
                };
            }

            public void Them(IEnumerable<string?> giaTri)
            {
                foreach (var x in giaTri) if (!string.IsNullOrWhiteSpace(x)) _giaTri.Add(x.Trim());
            }

            public void Xoa() { _giaTri.Clear(); An(); }

            private void Dien(string s) { _dangDien = true; _tb.Text = s; _tb.SelectionStart = s.Length; _dangDien = false; }

            private void An() { if (_khung.Visible) _khung.Visible = false; }

            private void CapNhat()
            {
                if (!_tb.Focused || _tb.Text.Trim().Length == 0) { An(); return; }
                var ds = LocGoiY(_giaTri, _tb.Text);
                if (ds.Count == 0 || (ds.Count == 1 && string.Equals(ds[0], _tb.Text.Trim(), StringComparison.CurrentCultureIgnoreCase))) { An(); return; }
                var form = _tb.FindForm();
                if (form == null || _tb.Parent == null) return;
                if (_khung.Parent != form) { form.Controls.Add(_khung); }
                _ds.Items.Clear();
                foreach (var s in ds) _ds.Items.Add(s);
                _ds.ItemHeight = _tb.LogicalToDeviceUnits(24);
                _khung.Width = Math.Max((_tb.Parent is RoundedPanel ? _tb.Parent.Width : _tb.Width), _tb.LogicalToDeviceUnits(260));
                _khung.Height = ds.Count * _ds.ItemHeight + 2;
                Control khung = _tb.Parent is RoundedPanel ? _tb.Parent : _tb;   // đặt dưới khung bo góc của ô nhập
                var goc = form.PointToClient(khung.Parent!.PointToScreen(new Point(khung.Left, khung.Bottom + _tb.LogicalToDeviceUnits(3))));
                _khung.Location = goc;
                _khung.BringToFront();
                _ds.SelectedIndex = -1;
                _khung.Visible = true;
            }

            private void KhiPhim(object? sender, KeyEventArgs e)
            {
                if (!_khung.Visible) return;
                if (e.KeyCode == Keys.Escape) { An(); e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    int i = _ds.SelectedIndex + (e.KeyCode == Keys.Down ? 1 : -1);
                    i = Math.Max(0, Math.Min(_ds.Items.Count - 1, i));
                    _ds.SelectedIndex = i;
                    Dien((string)_ds.Items[i]!);   // điền vào ô; Enter sẽ tìm theo mục đã chọn
                    e.SuppressKeyPress = true; e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter) An();
            }
        }

        // Hộp thoại nhập một dòng (dùng cho thêm/sửa tên danh mục)
        public static string? HoiChuoi(IWin32Window chu, string tieuDe, string nhan, string giaTri)
        {
            using var f = new Form
            {
                Text = tieuDe, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White,
                Font = new Font(GiaoDien.Font, 10f), AutoScaleMode = AutoScaleMode.Dpi, ClientSize = new Size(380, 150)
            };
            var l = new Label { Text = nhan, AutoSize = true, Left = 20, Top = 18, Font = new Font(GiaoDien.Font, 9f, FontStyle.Bold) };
            var tb = new TextBox { Left = 20, Top = 46, Width = 340, Text = giaTri };
            var ok = new RoundedButton { Text = "Lưu", Left = 170, Top = 96, Width = 90, Height = 36, DialogResult = DialogResult.OK, Radius = 8 };
            var huy = new RoundedButton { Text = "Hủy", Left = 270, Top = 96, Width = 90, Height = 36, DialogResult = DialogResult.Cancel, Radius = 8,
                NormalColor = Color.White, HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4), BorderColor = GiaoDien.VienNut, ForeColor = GiaoDien.Text };
            f.Controls.AddRange(new Control[] { l, tb, ok, huy });
            f.AcceptButton = ok; f.CancelButton = huy;
            return f.ShowDialog(chu) == DialogResult.OK ? tb.Text : null;
        }
    }
}
