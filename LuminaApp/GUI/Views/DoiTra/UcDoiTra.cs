using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.DoiTra
{
    // Đổi hàng: tìm đơn gốc, chọn mặt hàng và số lượng, chọn sản phẩm thay thế, tính chênh lệch.
    // Giao diện nằm trong UcDoiTra.Designer.cs (kéo thả được).
    public partial class UcDoiTra : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private DoiTraService _service = null!;

        private readonly List<(BienTheDoiDTO bt, string tenSp, int sl)> _gio = new();
        private DonGocDTO? _don;
        private DongDonGocDTO? _dong;
        private List<BienTheDoiDTO> _bienThe = new List<BienTheDoiDTO>();
        private List<LuaChonDTO> _sanPhamDoi = new List<LuaChonDTO>();
        private bool _dangNap;
        private LuaChonDTO? _spChon;

        public UcDoiTra()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(grid, 48);
            KieuLuoiThietKe(gridDoi, 36);
            GanHop(pnlMaDon, txtMaDon); GanHop(pnlSoLuong, txtSoLuong); GanHop(pnlLyDo, cboLyDo); GanHop(pnlHinhThuc, txtHinhThuc);
            LamChiDoc(pnlHinhThuc, txtHinhThuc, true);
            GanHop(pnlDaChon, txtDaChon); GanHop(pnlTimSp, txtTimSp);
            GanHop(pnlBienTheDoi, cboBienTheDoi); GanHop(pnlSlDoi, txtSlDoi);
            LamChiDoc(pnlDaChon, txtDaChon, true);
            if (DesignMode) return;

            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.Columns[0].DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            grid.CellPainting += (s, e) => VeO(grid, e, -1, MauChipHoatDong);
            grid.SelectionChanged += (s, e) => KhiChonDong();
            gridDoi.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            gridDoi.Columns[0].DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            gridDoi.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) BoDoi(); };

            txtMaDon.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await Chay(TimDon); } };
            btnTimDonGoc.Click += async (s, e) => await Chay(TimDon);
            txtSoLuong.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtSoLuong.MaxLength = 4;
            txtSoLuong.TextChanged += (s, e) =>
            {
                // không cho nhập quá số lượng còn đổi được của mặt hàng (đã mua trừ đã đổi/trả trước đó)
                if (!_dangNap && _dong != null && SoLuong > _dong.Con)
                {
                    _dangNap = true; txtSoLuong.Text = Math.Max(_dong.Con, 0).ToString(); txtSoLuong.SelectionStart = txtSoLuong.Text.Length; _dangNap = false;
                    GiaoDien.ThongBao("Mặt hàng này chỉ còn " + _dong.Con + " có thể đổi (đã mua " + _dong.SoLuongMua + (_dong.DaTra > 0 ? ", đã đổi " + _dong.DaTra : "") + ").");
                }
                CapNhatChenhLech();
            };
            cboLyDo.SelectedIndex = 0;
            txtTimSp.TextChanged += async (s, e) => await Chay(CapNhatSanPhamDoi);
            txtSlDoi.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            btnThem.Click += (s, e) => { try { ThemDoi(); } catch (Exception ex) { GiaoDien.Loi(ex); } };
            btnBoDong.Click += (s, e) => BoDoi();
            btnXacNhan.Click += async (s, e) => await Chay(XacNhan);

            CapNhatKhoaThayThe();
            CapNhatChenhLech();
            Load += async (s, e) => { ActiveControl = grid; await KhoiTaoAsync(); };
        }

        public UcDoiTra(DoiTraService service) : this()
        {
            _service = service;
        }

        // Tìm sản phẩm thay thế theo ô tìm kiếm: khớp đúng tên / mã trước, không thì lấy kết quả đầu tiên
        private LuaChonDTO? TimSanPhamDoi(string k)
        {
            k = k.Trim();
            if (k.Length == 0) return null;
            string chuSo = new string(k.Where(char.IsDigit).ToArray());
            int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
            var ds = _sanPhamDoi.Where(x => VanBan.Khop(x.Ten, k) || x.Ma == ma).ToList();
            return ds.FirstOrDefault(x => string.Equals(x.Ten, k, StringComparison.CurrentCultureIgnoreCase) || string.Equals("SP-" + x.Ma.ToString("D3"), k, StringComparison.OrdinalIgnoreCase))
                ?? ds.FirstOrDefault();
        }

        // Chỉ được chọn sản phẩm thay thế khi đã có đơn gốc và đã chọn mặt hàng còn đổi được
        private bool DuocChonThayThe => _don != null && !_don.DaDoi && _dong != null && _dong.Con > 0;

        private void CapNhatKhoaThayThe()
        {
            bool mo = DuocChonThayThe;
            pnlTimSp.Enabled = mo; pnlBienTheDoi.Enabled = mo; pnlSlDoi.Enabled = mo;
            bool ghi = PhienDangNhap.CoQuyenGhi(ChucNang.DoiTra);
            btnThem.Enabled = mo && ghi; btnBoDong.Enabled = mo && ghi;
            if (!mo) { _spChon = null; txtTimSp.Text = ""; cboBienTheDoi.Items.Clear(); _bienThe = new List<BienTheDoiDTO>(); }
        }

        private async Task CapNhatSanPhamDoi()
        {
            var sp = DuocChonThayThe ? TimSanPhamDoi(txtTimSp.Text) : null;
            if (sp?.Ma == _spChon?.Ma && (sp == null || cboBienTheDoi.Items.Count > 0)) return;
            _spChon = sp;
            cboBienTheDoi.Items.Clear();
            _bienThe = new List<BienTheDoiDTO>();
            if (sp != null)
            {
                _bienThe = await _service.LayBienTheDoiAsync(sp.Ma);   // chỉ biến thể còn hàng
                foreach (var b in _bienThe) cboBienTheDoi.Items.Add(b);
                if (cboBienTheDoi.Items.Count > 0) cboBienTheDoi.SelectedIndex = 0;
            }
            CapNhatChenhLech();
        }

        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";

        // ---------- Dữ liệu ----------
        private async Task KhoiTaoAsync()
        {
            try
            {
                _sanPhamDoi = await _service.LaySanPhamDoiAsync();
                DungChung.GoiYTimKiem(txtMaDon, await _service.GoiYDonAsync());
                DungChung.GoiYTimKiem(txtTimSp, _sanPhamDoi.SelectMany(x => new[] { x.Ten, "SP-" + x.Ma.ToString("D3") }));
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
            CapNhatChenhLech();
        }

        // Mở sẵn đơn gốc khi chuyển từ trang Đơn hàng sang
        public async Task NapDonAsync(string maDon)
        {
            txtMaDon.Text = maDon;
            await TimDon();
        }

        private async Task TimDon()
        {
            _don = null;
            _dong = null;
            try { _don = await _service.TimDonAsync(txtMaDon.Text); }
            catch (Exception ex)
            {
                grid.Rows.Clear();
                lblThongTinDon.Text = ex.Message; lblThongTinDon.ForeColor = GiaoDien.Do;
                KhiChonDong();
                return;
            }
            lblThongTinDon.ForeColor = GiaoDien.Muted;
            lblThongTinDon.Text = _don.TenKhach + "   ·   Đơn hoàn tất ngày " + _don.NgayLap.ToString("dd/MM/yyyy");
            if (_don.DaDoi) { lblThongTinDon.Text += "   ·   ĐÃ ĐỔI HÀNG 1 LẦN, không được đổi lần 2"; lblThongTinDon.ForeColor = GiaoDien.Do; }
            NapDong();
        }

        private void NapDong()
        {
            _dangNap = true;
            grid.Rows.Clear();
            if (_don != null)
                foreach (var d in _don.Dong)
                {
                    int i = grid.Rows.Add(d.TenSanPham, d.BienThe, d.SoLuongMua, Tien(d.DonGia));
                    grid.Rows[i].Tag = d.MaChiTietBan;
                }
            grid.ClearSelection();
            _dangNap = false;
            if (grid.Rows.Count > 0) { grid.Rows[0].Selected = true; grid.CurrentCell = grid.Rows[0].Cells[0]; }
            else KhiChonDong();
        }

        private void KhiChonDong()
        {
            if (_dangNap) return;
            _gio.Clear(); gridDoi.Rows.Clear();
            _dong = _don != null && grid.SelectedRows.Count > 0
                ? _don.Dong.FirstOrDefault(d => d.MaChiTietBan == (int)grid.SelectedRows[0].Tag!) : null;
            txtDaChon.Text = _dong == null ? "" : _dong.MaHienThiSP + " · " + _dong.BienThe;
            if (_dong != null) txtDaChon.Text += _dong.Con <= 0 ? "  (đã đổi hết)" : _dong.DaTra > 0 ? "  (còn " + _dong.Con + " có thể đổi)" : "";
            _dangNap = true; txtSoLuong.Text = DuocChonThayThe ? "1" : ""; _dangNap = false;

            CapNhatKhoaThayThe();
            // gợi ý: điền sẵn sản phẩm giống mặt hàng đang trả để đổi size/màu
            if (DuocChonThayThe) txtTimSp.Text = _sanPhamDoi.FirstOrDefault(x => x.Ma == _dong!.MaSanPham)?.Ten ?? "";
            CapNhatChenhLech();
        }

        private int SoLuong => int.TryParse(txtSoLuong.Text, out int n) ? n : 0;

        private void ThemDoi()
        {
            if (_dong == null || _dong.Con <= 0) throw new InvalidOperationException("Hãy chọn mặt hàng cần đổi trước.");
            if (cboBienTheDoi.SelectedItem is not BienTheDoiDTO b || _spChon is not LuaChonDTO sp)
                throw new InvalidOperationException("Vui lòng chọn sản phẩm thay thế (màu / kích cỡ).");
            if (!int.TryParse(txtSlDoi.Text, out int sl) || sl <= 0) throw new InvalidOperationException("Số lượng thay thế phải lớn hơn 0.");
            if (b.MaBienThe == _dong.MaBienThe) throw new InvalidOperationException("Sản phẩm thay thế phải khác mặt hàng đang trả.");
            int daCo = _gio.Where(x => x.bt.MaBienThe == b.MaBienThe).Sum(x => x.sl);
            if (daCo + sl > b.SoLuongTon) throw new InvalidOperationException("\"" + sp.Ten + " · " + b.Ten + "\" chỉ còn " + b.SoLuongTon + " trong kho.");
            int i = _gio.FindIndex(x => x.bt.MaBienThe == b.MaBienThe);
            if (i >= 0) _gio[i] = (_gio[i].bt, _gio[i].tenSp, _gio[i].sl + sl); else _gio.Add((b, sp.Ten, sl));
            txtSlDoi.Text = "1";
            NapGioDoi();
        }

        private void BoDoi()
        {
            if (gridDoi.SelectedRows.Count == 0) return;
            int i = gridDoi.SelectedRows[0].Index;
            if (i >= 0 && i < _gio.Count) { _gio.RemoveAt(i); NapGioDoi(); }
        }

        private void NapGioDoi()
        {
            gridDoi.Rows.Clear();
            foreach (var x in _gio) gridDoi.Rows.Add(x.tenSp, x.bt.Ten.Split("  ")[0], x.sl, Tien(x.bt.GiaBan * x.sl));
            gridDoi.ClearSelection();
            CapNhatChenhLech();
        }

        private void CapNhatChenhLech()
        {
            if (_dangNap) return;
            bool coDong = _dong != null && _dong.Con > 0 && _don?.DaDoi != true;
            btnXacNhan.Enabled = false;
            if (!coDong || SoLuong <= 0)
            {
                lblChenhLech.Text = Tien(0); lblChenhLech.ForeColor = GiaoDien.Text;
                lblGhiChu.Text = coDong ? "Nhập số lượng đổi." : "Chọn mặt hàng cần đổi."; return;
            }
            decimal giaCu = _dong!.DonGia * SoLuong;
            decimal giaMoi = _gio.Sum(x => x.bt.GiaBan * x.sl);
            decimal cl = giaMoi - giaCu;
            lblChenhLech.Text = Tien(Math.Abs(cl));
            if (_gio.Count == 0) { lblChenhLech.ForeColor = GiaoDien.Text; lblGhiChu.Text = "Hàng cũ " + Tien(giaCu) + ". Thêm sản phẩm thay thế (giá trị phải ≥ hàng cũ)."; return; }
            if (cl < 0) { lblChenhLech.ForeColor = GiaoDien.Do; lblGhiChu.Text = "Còn thiếu " + Tien(-cl) + ": hàng đổi phải có giá trị ≥ hàng cũ (" + Tien(giaCu) + ")."; return; }
            lblChenhLech.ForeColor = GiaoDien.Text;
            lblGhiChu.Text = cl == 0 ? "Ngang giá, không phát sinh thu thêm." : "Hàng đổi " + Tien(giaMoi) + " − hàng cũ " + Tien(giaCu) + ".";
            btnXacNhan.Enabled = PhienDangNhap.CoQuyenGhi(ChucNang.DoiTra);
            if (!btnXacNhan.Enabled) lblGhiChu.Text = "Vai trò của bạn chỉ được xem phiếu đổi hàng, không thể xác nhận.";
        }

        private async Task XacNhan()
        {
            if (_don == null || _dong == null) return;
            if (_gio.Count == 0) throw new InvalidOperationException("Vui lòng thêm ít nhất một sản phẩm thay thế.");
            string mo = string.Join(", ", _gio.Select(x => x.sl + " × " + x.tenSp + " (" + x.bt.Ten.Split("  ")[0] + ")"));
            string hoi = "Xác nhận ĐỔI " + SoLuong + " × " + _dong.TenSanPham + " (" + _dong.BienThe + ")\nsang: " + mo + "?\n" + lblChenhLech.Text + " — " + lblGhiChu.Text;
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var kq = await _service.XacNhanNhieuAsync(_don.MaHoaDon, _dong.MaChiTietBan, SoLuong, cboLyDo.SelectedItem as string,
                _gio.Select(x => (x.bt.MaBienThe, x.sl)).ToList());
            GiaoDien.ThongBao("Đã tạo phiếu đổi PD-" + kq.MaPhieu.ToString("D4") + ". "
                + (kq.ChenhLech > 0 ? "Thu thêm " + Tien(kq.ChenhLech) + "." : "Không phát sinh chênh lệch."));
            int maPhieu = kq.MaPhieu;
            if (LuminaApp.GUI.Controls.InChungTu.HoiIn(FindForm(), "phiếu PD-" + maPhieu.ToString("D4")))
                await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), s => s.PhieuDoiTraAsync(maPhieu));
            _don = await _service.TimDonAsync(_don.MaHienThi);   // nạp lại số lượng đã đổi
            _gio.Clear(); NapGioDoi();
            await KhoiTaoAsync();   // làm mới danh sách sản phẩm còn hàng
            NapDong();
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
