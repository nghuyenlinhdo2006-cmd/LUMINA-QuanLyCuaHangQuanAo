using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;
namespace LuminaApp.GUI.Views.DanhMuc
{
    // Quản lý danh mục dùng chung: thương hiệu, màu sắc, kích cỡ.
    // Giao diện nằm trong UcDanhMuc.Designer.cs (kéo thả được).
    public partial class UcDanhMuc : UserControl
    {
        private DanhMucService _service = null!;
        private LoaiDanhMuc _loai = LoaiDanhMuc.ThuongHieu;
        private readonly Dictionary<LoaiDanhMuc, RoundedButton> _nutLoai = new Dictionary<LoaiDanhMuc, RoundedButton>();

        private List<DanhMucDTO> _ds = new List<DanhMucDTO>();
        private DanhMucDTO? _chon;
        private bool _dangNap;

        private static readonly string[] TenLoai = { "thương hiệu", "màu sắc", "kích cỡ" };

        public UcDanhMuc()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 62);
            GanHop(pnlTim, txtTim); GanHop(pnlLoc, cboLoc);
            _nutLoai[LoaiDanhMuc.ThuongHieu] = btnThuongHieu;
            _nutLoai[LoaiDanhMuc.MauSac] = btnMauSac;
            _nutLoai[LoaiDanhMuc.KichCo] = btnKichCo;
            if (DesignMode) return;

            foreach (var (loai, b) in _nutLoai)
            {
                LoaiDanhMuc l = loai;
                b.Click += async (s, e) => { _loai = l; txtTim.Text = ""; cboLoc.SelectedIndex = 0; DungChung.XoaGoiY(txtTim); DanhDauLoai(); await TaiAsync(); };
            }
            cboLoc.SelectedIndex = 0;
            cboLoc.SelectedIndexChanged += async (s, e) => await TaiAsync();
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            btnTimKiem.Click += async (s, e) => await TaiAsync();
            btnThem.Click += async (s, e) => await Chay(Them);
            btnSua.Click += async (s, e) => await Chay(Sua);
            btnNgung.Click += async (s, e) => await Chay(Ngung);
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.CellPainting += (s, e) => VeO(grid, e, 3, MauChipHoatDong);
            grid.SelectionChanged += (s, e) => KhiChon();

            DanhDauLoai();
            Load += async (s, e) => { ActiveControl = grid; await TaiAsync(); };
        }

        public UcDanhMuc(DanhMucService service) : this()
        {
            _service = service;
        }

        private void DanhDauLoai()
        {
            foreach (var (loai, b) in _nutLoai)
            {
                bool chon = loai == _loai;
                b.NormalColor = chon ? GiaoDien.Chu : Color.White;
                b.HoverColor = chon ? GiaoDien.ChuDam : Color.FromArgb(0xFD, 0xF1, 0xF4);
                b.ForeColor = chon ? Color.White : GiaoDien.Text;
                b.BorderColor = chon ? Color.Empty : GiaoDien.VienNut;
                b.Invalidate();
            }
            grid.Columns["colMa"]!.HeaderText = _loai == LoaiDanhMuc.ThuongHieu ? "Mã thương hiệu" : _loai == LoaiDanhMuc.MauSac ? "Mã màu" : "Mã kích cỡ";
            grid.Columns["colTen"]!.HeaderText = _loai == LoaiDanhMuc.ThuongHieu ? "Tên thương hiệu" : _loai == LoaiDanhMuc.MauSac ? "Tên màu sắc" : "Tên kích cỡ";
            btnNgung.Text = "Ngừng hoạt động";
            grid.Columns["colNCC"]!.Visible = _loai == LoaiDanhMuc.ThuongHieu;
        }

        // ---------- Dữ liệu ----------
        private async Task TaiAsync(int? chonLai = null)
        {
            try
            {
                _ds = await _service.LietKeAsync(_loai, txtTim.Text);
                if (cboLoc.SelectedIndex == 1) _ds = _ds.Where(d => d.HoatDong).ToList();
                else if (cboLoc.SelectedIndex == 2) _ds = _ds.Where(d => !d.HoatDong).ToList();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(d => new[] { DanhMucRepository.MaHienThi(_loai, d.Ma), d.Ten }));

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var d in _ds)
            {
                int i = grid.Rows.Add(DanhMucRepository.MaHienThi(_loai, d.Ma), d.Ten, d.SoSanPham, d.HoatDong ? "Đang hoạt động" : "Ngừng hoạt động", string.IsNullOrEmpty(d.TenNhaCungCap) ? "(chưa gán)" : d.TenNhaCungCap);
                grid.Rows[i].Tag = d.Ma;
            }
            grid.ClearSelection();
            _dangNap = false;

            DataGridViewRow? dong = null;
            if (chonLai != null) dong = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Tag! == chonLai);
            dong ??= grid.Rows.Count > 0 ? grid.Rows[0] : null;
            if (dong != null) { dong.Selected = true; grid.CurrentCell = dong.Cells[0]; }
            else KhiChon();
        }

        private void KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0 ? _ds.FirstOrDefault(d => d.Ma == (int)grid.SelectedRows[0].Tag!) : null;
            lblDem.Text = _ds.Count + " " + TenLoai[(int)_loai] + (_chon != null ? " · Đang chọn " + DanhMucRepository.MaHienThi(_loai, _chon.Ma) : "");
            btnSua.Enabled = _chon != null;
            btnNgung.Enabled = _chon != null;
            if (_chon != null) btnNgung.Text = _chon.HoatDong ? "Ngừng hoạt động" : "Hoạt động lại";
        }

        private async Task Them()
        {
            string? ten; int? ncc = null;
            if (_loai == LoaiDanhMuc.ThuongHieu)
            {
                var kq = await HoiThuongHieu("Thêm thương hiệu", "", null);
                if (kq == null) return;
                (ten, ncc) = (kq.Value.ten, kq.Value.maNcc);
            }
            else
            {
                ten = HoiChuoi(this, "Thêm " + TenLoai[(int)_loai], "Tên " + TenLoai[(int)_loai], "");
                if (ten == null) return;
            }
            await _service.ThemAsync(_loai, ten, ncc);
            await TaiAsync();
            GiaoDien.ThongBao("Đã thêm " + TenLoai[(int)_loai] + ".");
        }

        private async Task Sua()
        {
            if (_chon == null) return;
            string? ten; int? ncc = null;
            if (_loai == LoaiDanhMuc.ThuongHieu)
            {
                var kq = await HoiThuongHieu("Sửa thương hiệu", _chon.Ten, _chon.MaNhaCungCap);
                if (kq == null) return;
                (ten, ncc) = (kq.Value.ten, kq.Value.maNcc);
            }
            else
            {
                ten = HoiChuoi(this, "Sửa " + TenLoai[(int)_loai], "Tên " + TenLoai[(int)_loai], _chon.Ten);
                if (ten == null) return;
            }
            await _service.SuaAsync(_loai, _chon.Ma, ten, ncc);
            await TaiAsync(_chon.Ma);
        }

        // Thương hiệu phải thuộc một nhà cung cấp: hộp thoại nhập tên + chọn nhà cung cấp
        private async Task<(string ten, int? maNcc)?> HoiThuongHieu(string tieuDe, string ten, int? maNcc)
        {
            var dsNcc = await _service.LayNhaCungCapAsync();
            using var f = new Form
            {
                Text = tieuDe, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White,
                Font = new Font(GiaoDien.Font, 10f), AutoScaleMode = AutoScaleMode.Dpi, ClientSize = new Size(400, 230)
            };
            var dam = new Font(GiaoDien.Font, 9f, FontStyle.Bold);
            var txt = new TextBox { Left = 20, Top = 40, Width = 360, Text = ten };
            var cbo = new ComboBox { Left = 20, Top = 106, Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var n in dsNcc) cbo.Items.Add(n);
            cbo.SelectedItem = dsNcc.FirstOrDefault(n => n.Ma == maNcc);
            f.Controls.Add(new Label { Text = "Tên thương hiệu", AutoSize = true, Left = 20, Top = 16, Font = dam });
            f.Controls.Add(new Label { Text = "Nhà cung cấp của thương hiệu", AutoSize = true, Left = 20, Top = 82, Font = dam });
            var ok = new RoundedButton { Text = "Lưu", Left = 190, Top = 170, Width = 90, Height = 36, Radius = 8 };
            var huy = new RoundedButton { Text = "Hủy", Left = 290, Top = 170, Width = 90, Height = 36, Radius = 8, DialogResult = DialogResult.Cancel,
                NormalColor = Color.White, HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4), BorderColor = GiaoDien.VienNut, ForeColor = GiaoDien.Text };
            f.Controls.AddRange(new Control[] { txt, cbo, ok, huy });
            f.AcceptButton = ok; f.CancelButton = huy;
            ok.Click += (s, e) =>
            {
                if (cbo.SelectedItem == null) { MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                f.DialogResult = DialogResult.OK;
            };
            if (f.ShowDialog(this) != DialogResult.OK) return null;
            return (txt.Text, (cbo.SelectedItem as LuaChonDTO)!.Ma);
        }

        private async Task Ngung()
        {
            if (_chon == null) return;
            bool hoatLai = !_chon.HoatDong;
            string hoi = hoatLai ? "Cho \"" + _chon.Ten + "\" hoạt động lại?" : "Ngừng hoạt động \"" + _chon.Ten + "\"?";
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _service.DoiTrangThaiAsync(_loai, _chon.Ma, hoatLai);
            await TaiAsync(_chon.Ma);
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
