using System.Drawing.Drawing2D;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.NguoiDung
{
    // Quản lý người dùng (chỉ Admin): tìm kiếm, xem danh sách, thêm / cập nhật / ngừng hoạt động,
    // đặt lại mật khẩu, xóa tài khoản. Giao diện nằm trong UcNguoiDung.Designer.cs (kéo thả được).
    public partial class UcNguoiDung : UserControl
    {
        private NguoiDungService _service = null!;
        private List<TaiKhoanDTO> _ds = new List<TaiKhoanDTO>();
        private TaiKhoanDTO? _chon;
        private bool _dangNap;

        public UcNguoiDung()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(grid, 52);
            DungChung.GanHop(pnlLocVaiTro, cboLocVaiTro); DungChung.GanHop(pnlLocTrangThai, cboLocTrangThai);
            DungChung.GanHop(pnlHoTen, txtHoTen); DungChung.GanHop(boTenDangNhap, txtTenDangNhap);
            DungChung.GanHop(pnlVaiTro, cboVaiTro); DungChung.GanHop(pnlTrangThai, cboTrangThai);
            DungChung.GanHop(boMatKhau, txtMatKhau);
            if (DesignMode) return;

            // Ô tìm kiếm có icon kính lúp (txtTim đặt sẵn trong khung pnlTim)
            txtTim.Enter += (s, e) => { pnlTim.BorderColor = GiaoDien.Chu; pnlTim.Invalidate(); };
            txtTim.Leave += (s, e) => { pnlTim.BorderColor = GiaoDien.Vien; pnlTim.Invalidate(); };
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            btnTimKiem.Click += async (s, e) => await TaiAsync();

            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.SelectionChanged += (s, e) => KhiChon();
            grid.CellPainting += Grid_CellPainting;

            cboTrangThai.SelectedIndex = 0;
            lnkXoa.LinkColor = GiaoDien.Do;
            cardForm.Resize += (s, e) =>
            {
                int rong = cardForm.ClientSize.Width - LogicalToDeviceUnits(32);
                foreach (Control c in new Control[] { pnlHoTen, boTenDangNhap, pnlVaiTro, pnlTrangThai, boMatKhau }) c.Width = rong;
            };

            btnThem.Click += async (s, e) => await Chay(ThemMoi);
            btnCapNhat.Click += async (s, e) => await Chay(CapNhat);
            btnNgung.Click += async (s, e) => await Chay(DoiTrangThai);
            lnkDatLai.LinkClicked += async (s, e) => await Chay(DatLaiMatKhau);
            lnkXoa.LinkClicked += async (s, e) => await Chay(Xoa);
            ApDungTrangThaiForm();

            Load += async (s, e) => await KhoiTao();
        }

        public UcNguoiDung(NguoiDungService service) : this()
        {
            _service = service;
        }

        // Vạch chọn bên trái và chip trạng thái trong bảng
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
            else if (e.ColumnIndex == 3)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                bool hoatDong = text == "Hoạt động";
                Color nen = hoatDong ? Color.FromArgb(0xE6, 0xF2, 0xEA) : Color.FromArgb(0xF3, 0xF1, 0xF2);
                Color chu = hoatDong ? GiaoDien.Xanh : GiaoDien.Muted;
                using var f = new Font(GiaoDien.Font, 8.5f);
                Size sz = TextRenderer.MeasureText(text, f);
                var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, sz.Width + 24, 26);
                var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.RoundRect(chip, 13))
                using (var b = new SolidBrush(nen))
                    e.Graphics.FillPath(b, path);
                TextRenderer.DrawText(e.Graphics, text, f, chip, chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Graphics.SmoothingMode = smCu;
                using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            }
        }

        // ---------- Nạp dữ liệu ----------
        private async Task KhoiTao()
        {
            await Chay(async () =>
            {
                var vaiTro = await _service.GetVaiTroAsync();
                cboVaiTro.DataSource = vaiTro.ToList(); cboVaiTro.DisplayMember = "TenVaiTro"; cboVaiTro.ValueMember = "MaVaiTro";
                cboLocVaiTro.Items.Clear(); cboLocTrangThai.Items.Clear(); cboLocVaiTro.Items.Add("Mọi vai trò"); cboLocVaiTro.Items.AddRange(vaiTro.Cast<object>().ToArray()); cboLocVaiTro.SelectedIndex = 0;
                cboLocTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", NguoiDungService.HoatDong, NguoiDungService.Khoa });
                cboLocTrangThai.SelectedIndex = 0;
                cboLocVaiTro.SelectedIndexChanged += async (s, e) => await TaiAsync();
                cboLocTrangThai.SelectedIndexChanged += async (s, e) => await TaiAsync();
                await TaiAsync();
            });
        }

        private static string TenTrangThai(string t) => t == NguoiDungService.HoatDong ? "Hoạt động" : t;

        private async Task TaiAsync(int? chonLai = null)
        {
            int? vaiTro = (cboLocVaiTro.SelectedItem as VaiTroDTO)?.MaVaiTro;
            string? tt = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.SelectedItem!.ToString() : null;
            try { _ds = await _service.TimKiemAsync(txtTim.Text, vaiTro, tt); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(d => new[] { d.TenDangNhap, d.HoTen }));

            _dangNap = true;
            grid.Rows.Clear();
            foreach (TaiKhoanDTO u in _ds)
            {
                int i = grid.Rows.Add(u.HoTen, u.TenDangNhap, u.TenVaiTro, TenTrangThai(u.TrangThai));
                grid.Rows[i].Tag = u.MaTaiKhoan;
            }
            grid.ClearSelection();
            _dangNap = false;

            if (chonLai != null)
                foreach (DataGridViewRow r in grid.Rows)
                    if ((int)r.Tag! == chonLai) { r.Selected = true; grid.CurrentCell = r.Cells[0]; break; }
            KhiChon();
        }

        private void KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(u => u.MaTaiKhoan == (int)grid.SelectedRows[0].Tag!) : null;

            if (_chon != null)
            {
                txtHoTen.Text = _chon.HoTen; txtTenDangNhap.Text = _chon.TenDangNhap;
                cboVaiTro.SelectedValue = _chon.MaVaiTro;
                cboTrangThai.SelectedItem = _chon.DangHoatDong ? NguoiDungService.HoatDong : NguoiDungService.Khoa;
                txtMatKhau.Clear();
            }
            ApDungTrangThaiForm();
            lblDemTaiKhoan.Text = _ds.Count + " tài khoản" + (_chon != null ? "  ·  Đang chọn " + _chon.TenDangNhap : "");
        }

        // Có tài khoản đang chọn -> chế độ sửa; không có -> chế độ thêm mới
        private void ApDungTrangThaiForm()
        {
            bool sua = _chon != null;
            lblMatKhau.Visible = boMatKhau.Visible = !sua;
            lnkDatLai.Visible = lnkXoa.Visible = sua;
            btnCapNhat.Enabled = btnNgung.Enabled = sua;
            txtTenDangNhap.ReadOnly = sua;
            boTenDangNhap.FillColor = txtTenDangNhap.BackColor = sua ? Color.FromArgb(0xF8, 0xF5, 0xF6) : Color.White;
            boTenDangNhap.Invalidate();
            btnNgung.Text = sua && !_chon!.DangHoatDong ? "Kích hoạt lại" : "Ngừng hoạt động";
            btnNgung.ForeColor = sua && !_chon!.DangHoatDong ? GiaoDien.Xanh : GiaoDien.Chu;
        }

        // ---------- Thao tác ----------
        private TaiKhoanDTO DocForm() => new TaiKhoanDTO
        {
            TenDangNhap = txtTenDangNhap.Text, HoTen = txtHoTen.Text,
            Email = _chon?.Email, Sdt = _chon?.Sdt,          // form không có 2 ô này nên giữ nguyên giá trị cũ
            MaVaiTro = cboVaiTro.SelectedValue is int v ? v : 0
        };

        private void XoaForm()
        {
            txtHoTen.Clear(); txtTenDangNhap.Clear(); txtMatKhau.Clear();
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
        }

        private async Task ThemMoi()
        {
            if (_chon != null)
            {
                // Đang xem một tài khoản: bấm "Thêm mới" để chuyển sang nhập tài khoản mới
                grid.ClearSelection();
                XoaForm();
                ApDungTrangThaiForm();
                txtHoTen.Focus();
                return;
            }
            int id = await _service.ThemAsync(DocForm(), txtMatKhau.Text);
            GiaoDien.ThongBao("Đã thêm tài khoản.");
            XoaForm();
            await TaiAsync(id);
        }

        private async Task CapNhat()
        {
            TaiKhoanDTO u = DocForm(); u.MaTaiKhoan = _chon!.MaTaiKhoan;
            string ttMoi = cboTrangThai.SelectedItem!.ToString()!;
            bool doiTrangThai = ttMoi != _chon.TrangThai;
            await _service.SuaAsync(u);
            if (doiTrangThai) await _service.DatKhoaAsync(u.MaTaiKhoan, ttMoi == NguoiDungService.Khoa);
            GiaoDien.ThongBao("Đã cập nhật tài khoản.");
            await TaiAsync(u.MaTaiKhoan);
        }

        private async Task DoiTrangThai()
        {
            await _service.DatKhoaAsync(_chon!.MaTaiKhoan, _chon.DangHoatDong);
            await TaiAsync(_chon.MaTaiKhoan);
        }

        private async Task DatLaiMatKhau()
        {
            string? mk = HoiMatKhau("Nhập mật khẩu mới cho \"" + _chon!.TenDangNhap + "\" (≥ 6 ký tự):");
            if (mk == null) return;
            await _service.DatLaiMatKhauAsync(_chon.MaTaiKhoan, mk);
            GiaoDien.ThongBao("Đã đặt lại mật khẩu.");
        }

        private async Task Xoa()
        {
            var u = _chon!;
            if (MessageBox.Show("Xóa tài khoản \"" + u.TenDangNhap + "\"?\nNếu đã phát sinh giao dịch, tài khoản sẽ chuyển sang Ngừng hoạt động.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            bool daXoa = await _service.XoaHoacNgungAsync(u.MaTaiKhoan);
            GiaoDien.ThongBao(daXoa ? "Đã xóa tài khoản." : "Tài khoản đã có giao dịch nên được chuyển sang Ngừng hoạt động.");
            XoaForm();
            await TaiAsync();
        }

        private static string? HoiMatKhau(string noiDung)
        {
            using var f = new Form
            {
                Text = "Đặt lại mật khẩu", ClientSize = new Size(380, 130), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
            };
            var tb = new TextBox { Left = 16, Top = 40, Width = 348, UseSystemPasswordChar = true };
            var ok = new Button { Text = "OK", Left = 190, Top = 82, Width = 80, DialogResult = DialogResult.OK };
            var huy = new Button { Text = "Hủy", Left = 284, Top = 82, Width = 80, DialogResult = DialogResult.Cancel };
            f.Controls.AddRange(new Control[] { new Label { Text = noiDung, Left = 16, Top = 14, Width = 350, Height = 22 }, tb, ok, huy });
            f.AcceptButton = ok; f.CancelButton = huy;
            return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
