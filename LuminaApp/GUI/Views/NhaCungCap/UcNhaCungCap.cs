using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.NhaCungCap
{
    public partial class UcNhaCungCap : UserControl
    {
        private SupplierService _service = null!;
        private List<SupplierDTO> _ds = new List<SupplierDTO>();
        private SupplierDTO? _chon;
        private bool _dangNap;

        private int _maTiepTheo;
        private static string Ma(int ma) => "NCC-" + ma.ToString("D3");

        // Giao diện nằm trong UcNhaCungCap.Designer.cs (mở bằng Visual Studio Designer để kéo thả).
        public UcNhaCungCap()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 44);
            GanHop(pnlTim, txtTim); GanHop(pnlMa, txtMa); GanHop(pnlTen, txtTen); GanHop(pnlSdt, txtSdt);
            GanHop(pnlEmail, txtEmail); GanHop(pnlDiaChi, txtDiaChi); GanHop(pnlTrangThai, cboTrangThai);
            LamChiDoc(pnlMa, txtMa, true);
            txtMa.TabStop = false; txtMa.Cursor = Cursors.Default; txtMa.Enter += (s, e) => txtTen.Focus();
            if (DesignMode) return;
            pnl4.Resize += (s, e) => lblDemTren.Location = new Point(pnl4.Width - lblDemTren.Width, LogicalToDeviceUnits(6));
            lblDemTren.SizeChanged += (s, e) => lblDemTren.Location = new Point(pnl4.Width - lblDemTren.Width, LogicalToDeviceUnits(6));

            grid.Columns[0].DefaultCellStyle.ForeColor = GiaoDien.ChuDam;
            grid.Columns[1].DefaultCellStyle.Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.Columns[0].DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            grid.CellPainting += (s, e) => VeO(grid, e, 5, MauChipHoatDong);
            grid.SelectionChanged += (s, e) => KhiChon();
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await Nap(txtTim.Text); } };
            btnTimKiem.Click += async (s, e) => await Nap(txtTim.Text);
            btnHienThiTatCa.Click += async (s, e) => { txtTim.Text = ""; await Nap(null); };
            btnThemMoi.Click += async (s, e) => await Chay(ThemMoi);
            btnCapNhat.Click += async (s, e) => await Chay(CapNhat);
            btnNgung.Click += async (s, e) => await Chay(Ngung);
            btnDatLai.Click += (s, e) => { grid.ClearSelection(); _chon = null; DatForm(null); CapNhatDem(); };
            Load += async (s, e) => { ActiveControl = grid; await Nap(null); };
        }

        public UcNhaCungCap(SupplierService service) : this()
        {
            _service = service;
        }

        private async Task Nap(string? tuKhoa, int? chonMa = null)
        {
            try
            {
                string tk = (tuKhoa ?? "").Trim();
                _ds = tk.Length == 0 ? await _service.GetAllAsync() : await _service.SearchAsync(tk);
                if (tk.Length > 0 && !_ds.Any())   // gõ "NCC-001" hoặc "1"
                {
                    string so = new string(tk.Where(char.IsDigit).ToArray()).TrimStart('0');
                    if (so.Length > 0) _ds = (await _service.GetAllAsync()).Where(k => k.MaNhaCungCap.ToString() == so).ToList();
                }
            }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(k => new[] { "NCC-" + k.MaNhaCungCap.ToString("D3"), k.TenNhaCungCap, k.Sdt }));

            try { _maTiepTheo = await _service.LayMaTiepTheoAsync(); } catch { _maTiepTheo = 0; }
            _dangNap = true;
            grid.Rows.Clear();
            foreach (var k in _ds.OrderBy(x => x.MaNhaCungCap))
            {
                int i = grid.Rows.Add(Ma(k.MaNhaCungCap), k.TenNhaCungCap, k.Sdt, k.Email, k.DiaChi, k.TrangThai);
                grid.Rows[i].Tag = k.MaNhaCungCap;
            }
            grid.ClearSelection();
            _dangNap = false;
            _chon = null;
            DatForm(null);
            foreach (DataGridViewRow r in grid.Rows)
                if (chonMa != null && (int)r.Tag! == chonMa) { r.Selected = true; grid.CurrentCell = r.Cells[0]; break; }
            CapNhatDem();
        }

        private void CapNhatDem()
        {
            lblDemTren.Text = _ds.Count + " nhà cung cấp";
            lblDemDuoi.Text = _chon != null ? "Đã chọn: " + Ma(_chon.MaNhaCungCap) : "Chưa chọn nhà cung cấp";
            lblDangChon.Text = _chon != null ? "Đang chọn " + Ma(_chon.MaNhaCungCap) : "Chưa chọn nhà cung cấp";
            btnNgung.Enabled = _chon != null && !_chon.TrangThai.StartsWith("Ng");
        }

        private void KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0 ? _ds.FirstOrDefault(k => k.MaNhaCungCap == (int)grid.SelectedRows[0].Tag!) : null;
            DatForm(_chon);
            CapNhatDem();
        }

        private void DatForm(SupplierDTO? k)
        {
            txtMa.Text = k != null ? Ma(k.MaNhaCungCap) : _maTiepTheo > 0 ? Ma(_maTiepTheo) : "";
            txtTen.Text = k?.TenNhaCungCap ?? ""; txtSdt.Text = k?.Sdt ?? "";
            txtEmail.Text = k?.Email ?? ""; txtDiaChi.Text = k?.DiaChi ?? "";
            cboTrangThai.SelectedIndex = k != null && k.TrangThai.StartsWith("Ng") ? 1 : 0;
        }

        private SupplierDTO DocForm(int ma)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text)) throw new InvalidOperationException("Vui lòng nhập tên nhà cung cấp.");
            return new SupplierDTO
            {
                MaNhaCungCap = ma, TenNhaCungCap = txtTen.Text.Trim(), Sdt = txtSdt.Text.Trim(), Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(), TrangThai = cboTrangThai.SelectedItem as string ?? "Đang hoạt động"
            };
        }

        private async Task ThemMoi()
        {
            await _service.AddAsync(DocForm(0));
            GiaoDien.ThongBao("Đã thêm nhà cung cấp.");
            await Nap(txtTim.Text);
        }

        private async Task CapNhat()
        {
            if (_chon == null) throw new InvalidOperationException("Vui lòng chọn nhà cung cấp cần cập nhật.");
            int ma = _chon.MaNhaCungCap;
            await _service.UpdateAsync(DocForm(ma));
            GiaoDien.ThongBao("Đã cập nhật nhà cung cấp.");
            await Nap(txtTim.Text, ma);
        }

        private async Task Ngung()
        {
            if (_chon == null) throw new InvalidOperationException("Vui lòng chọn nhà cung cấp cần ngừng hoạt động.");
            if (MessageBox.Show("Ngừng hoạt động nhà cung cấp " + _chon.TenNhaCungCap + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int ma = _chon.MaNhaCungCap;
            await _service.NgungHoatDongAsync(ma);
            await Nap(txtTim.Text, ma);
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
