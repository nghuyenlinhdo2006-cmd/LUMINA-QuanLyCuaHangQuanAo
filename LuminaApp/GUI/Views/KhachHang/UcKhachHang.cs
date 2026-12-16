using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.KhachHang
{
    // Quản lý khách hàng: tìm kiếm, danh sách, form thông tin (thêm / cập nhật). Nhấp đúp một dòng để xem lịch sử mua hàng.
    public partial class UcKhachHang : UserControl
    {
        private CustomerService _service = null!;
        private List<CustomerDTO> _ds = new List<CustomerDTO>();
        private CustomerDTO? _chon;
        private bool _dangNap;

        private static string Ma(int ma) => "KH-" + ma.ToString("D3");

        // Giao diện nằm trong UcKhachHang.Designer.cs (mở bằng Visual Studio Designer để kéo thả).
        // Constructor không tham số dành cho Designer.
        public UcKhachHang()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 48);
            GanHop(pnlTim, txtTim); GanHop(pnlTen, txtTen); GanHop(pnlSdt, txtSdt); GanHop(pnlEmail, txtEmail); GanHop(pnlDiaChi, txtDiaChi);
            if (DesignMode) return;

            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.Columns[0].DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            grid.CellPainting += (s, e) => VeO(grid, e, -1, MauChipHoatDong);
            grid.SelectionChanged += (s, e) => KhiChon();
            grid.CellDoubleClick += async (s, e) => await XemLichSu();
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await Nap(txtTim.Text); } };
            btnTim.Click += async (s, e) => await Nap(txtTim.Text);
            btnTatCa.Click += async (s, e) => { txtTim.Text = ""; await Nap(null); };
            btnLichSu.Click += async (s, e) => await XemLichSu();
            btnXoa.Click += async (s, e) => await Chay(Xoa);
            btnThem.Click += async (s, e) => await Chay(ThemMoi);
            btnCapNhat.Click += async (s, e) => await Chay(CapNhat);
            btnDatLai.Click += (s, e) => { grid.ClearSelection(); _chon = null; DatForm(null); };
            Load += async (s, e) => { ActiveControl = grid; await Nap(null); };
        }

        public UcKhachHang(CustomerService service) : this()
        {
            _service = service;
        }

        private async Task Nap(string? tuKhoa, int? chonMa = null)
        {
            try
            {
                string tk = (tuKhoa ?? "").Trim();
                _ds = tk.Length == 0 ? await _service.GetAllAsync() : await _service.SearchAsync(tk);
                if (tk.Length > 0 && !_ds.Any())   // cho phép gõ "KH-031" hoặc "31"
                {
                    string so = new string(tk.Where(char.IsDigit).ToArray());
                    if (so.Length > 0) _ds = (await _service.GetAllAsync()).Where(k => k.MaKhachHang.ToString() == so.TrimStart('0')).ToList();
                }
            }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(k => new[] { "KH-" + k.MaKhachHang.ToString("D3"), k.TenKhachHang, k.SDT }));

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var k in _ds.OrderBy(x => x.MaKhachHang))
            {
                int i = grid.Rows.Add(Ma(k.MaKhachHang), k.TenKhachHang, k.SDT, k.Email, k.DiaChi);
                grid.Rows[i].Tag = k.MaKhachHang;
            }
            grid.ClearSelection();
            _dangNap = false;
            _chon = null;
            DatForm(null);
            foreach (DataGridViewRow r in grid.Rows)
                if (chonMa != null && (int)r.Tag! == chonMa) { r.Selected = true; grid.CurrentCell = r.Cells[0]; break; }
            CapNhatDem();
        }

        private void CapNhatDem() =>
            lblDem.Text = _ds.Count + " khách hàng" + (_chon != null ? " · Đang chọn " + Ma(_chon.MaKhachHang) : "");

        private void KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0 ? _ds.FirstOrDefault(k => k.MaKhachHang == (int)grid.SelectedRows[0].Tag!) : null;
            DatForm(_chon);
            CapNhatDem();
        }

        private bool _dangSua;

        // Đã chọn khách: các ô chỉ xem, bấm Cập nhật mới sửa được. Chưa chọn (thêm mới): các ô nhập bình thường.
        private void DatChoPhepSua(bool choPhep)
        {
            LamChiDoc(pnlTen, txtTen, !choPhep); LamChiDoc(pnlSdt, txtSdt, !choPhep);
            LamChiDoc(pnlEmail, txtEmail, !choPhep); LamChiDoc(pnlDiaChi, txtDiaChi, !choPhep);
        }

        private void DatForm(CustomerDTO? k)
        {
            _dangSua = false;
            DatChoPhepSua(k == null);
            if (btnCapNhat != null) btnCapNhat.Text = "Cập nhật";
            if (btnLichSu != null) btnLichSu.Enabled = k != null;
            if (btnCapNhat != null) btnCapNhat.Enabled = k != null && PhienDangNhap.CoQuyenGhi(ChucNang.KhachHang);
            if (btnXoa != null) btnXoa.Enabled = k != null && PhienDangNhap.CoQuyenGhi(ChucNang.KhachHang);
            if (btnThem != null) btnThem.Enabled = k == null;
            if (btnDatLai != null) btnDatLai.Enabled = k != null;
            txtTen.Text = k?.TenKhachHang ?? ""; txtSdt.Text = k?.SDT ?? "";
            txtEmail.Text = k?.Email ?? ""; txtDiaChi.Text = k?.DiaChi ?? "";
        }

        private CustomerDTO DocForm(int ma) => new CustomerDTO
        {
            MaKhachHang = ma, TenKhachHang = txtTen.Text.Trim(), SDT = txtSdt.Text.Trim(),
            Email = txtEmail.Text.Trim(), DiaChi = txtDiaChi.Text.Trim(), TrangThai = _chon?.TrangThai ?? "Hoạt động"
        };

        private async Task ThemMoi()
        {
            var k = DocForm(0);
            await _service.AddAsync(k);
            string sdt = k.SDT.Replace(" ", "");
            GiaoDien.ThongBao("Đã thêm khách hàng.");
            var moi = (await _service.GetAllAsync()).FirstOrDefault(x => x.SDT == sdt);
            await Nap(txtTim.Text, moi?.MaKhachHang);
        }

        private async Task CapNhat()
        {
            if (_chon == null) throw new InvalidOperationException("Vui lòng chọn khách hàng cần cập nhật.");
            if (!_dangSua)
            {
                // lần bấm đầu: mở khóa các ô để sửa; lần sau (nút "Lưu") mới ghi vào CSDL
                _dangSua = true; DatChoPhepSua(true); btnCapNhat.Text = "Lưu";
                txtTen.Focus(); txtTen.SelectionStart = txtTen.Text.Length;
                return;
            }
            int ma = _chon.MaKhachHang;
            await _service.UpdateAsync(DocForm(ma));
            GiaoDien.ThongBao("Đã cập nhật khách hàng.");
            await Nap(txtTim.Text, ma);
        }

        private async Task Xoa()
        {
            if (_chon == null) throw new InvalidOperationException("Vui lòng chọn khách hàng cần xóa.");
            var kh = _chon;
            if (MessageBox.Show(this, "Xóa khách hàng " + Ma(kh.MaKhachHang) + " - " + kh.TenKhachHang + "?\n\nNếu khách đã từng mua hàng, hệ thống sẽ chuyển sang \"Ngừng hoạt động\" để giữ lịch sử.", "Xóa khách hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            bool xoaThat = await _service.XoaHoacNgungAsync(kh.MaKhachHang);
            GiaoDien.ThongBao(xoaThat ? "Đã xóa khách hàng." : "Khách hàng đã có giao dịch nên được chuyển sang Ngừng hoạt động (giữ nguyên lịch sử mua hàng).");
            await Nap(txtTim.Text, xoaThat ? null : kh.MaKhachHang);
        }

        private async Task XemLichSu()
        {
            if (_chon == null) return;
            try { using var f = new FrmLichSuKhach(_service, _chon.MaKhachHang); f.ShowDialog(this); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
            await Task.CompletedTask;
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
