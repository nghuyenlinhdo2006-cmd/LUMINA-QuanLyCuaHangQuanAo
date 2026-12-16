using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BanHang
{
    // Bán hàng / POS: chọn sản phẩm - biến thể, lập giỏ hàng, thanh toán tại quầy.
    // Giao diện nằm trong UcBanHang.Designer.cs (kéo thả được).
    public partial class UcBanHang : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private BanHangService _service = null!;

        private List<SanPhamBanDTO> _dsSp = new List<SanPhamBanDTO>();
        private List<BienTheBanDTO> _bienThe = new List<BienTheBanDTO>();
        private readonly List<DongGioDTO> _gio = new List<DongGioDTO>();
        private SanPhamBanDTO? _spChon;
        private bool _dangNap;
        private int _maDonCuoi;   // hóa đơn vừa thanh toán gần nhất, để in cho khách

        public UcBanHang()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(gridSp, 40);
            DungChung.KieuLuoiThietKe(gridGio, 42);
            DungChung.GanHop(pnlTim, txtTim); DungChung.GanHop(pnlMau, cboMau); DungChung.GanHop(pnlCo, cboCo);
            DungChung.GanHop(pnlSoLuong, txtSoLuong); DungChung.GanHop(pnlKhach, cboKhach); DungChung.GanHop(pnlGiamGia, txtGiamGia);
            DungChung.GanHop(pnlThanhToan, cboThanhToan); DungChung.GanHop(pnlTamTinh, txtTamTinh);
            DungChung.LamChiDoc(pnlTamTinh, txtTamTinh, true);
            if (DesignMode) return;

            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiSanPhamAsync(); } };
            btnTim.Click += async (s, e) => await TaiSanPhamAsync();
            gridSp.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            gridSp.SelectionChanged += async (s, e) => await KhiChonSanPham();
            gridSp.CellPainting += VeVachChon;
            cboMau.SelectedIndexChanged += (s, e) => KhiDoiMau();
            cboCo.SelectedIndexChanged += (s, e) => CapNhatTon();
            txtSoLuong.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            btnThemVaoGio.Click += (s, e) => ThemVaoGio();

            gridGio.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridGio.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridGio.CellPainting += VeVachChon;
            gridGio.CellMouseClick += GioBamSoLuong;
            gridGio.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) XoaDongGio(); };
            cboThanhToan.SelectedIndex = 0;
            txtGiamGia.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtGiamGia.TextChanged += (s, e) => CapNhatTong();
            pnlTong.Paint += (s, e) => { using var pen = new Pen(GiaoDien.Vien); e.Graphics.DrawLine(pen, 0, 4, pnlTong.Width, 4); };

            // Thanh toán = hoàn tất ngay (trừ kho, ghi doanh thu); Lưu đơn = đặt trước, Chờ xác nhận (chưa trừ kho)
            btnLuuDon.Click += async (s, e) => await Chay(() => LuuDon(false));
            btnThanhToan.Click += async (s, e) => await Chay(() => LuuDon(true));
            btnIn.Enabled = true;   // luôn hiện sẵn; chưa có hóa đơn thì báo thay vì im lặng
            btnIn.Click += async (s, e) => { int ma = _maDonCuoi; if (ma <= 0) { GiaoDien.ThongBao("Chưa có hóa đơn nào để in. Hãy thanh toán một đơn trước."); return; } await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), sv => sv.HoaDonAsync(ma)); };

            CapNhatGio();
            Load += async (s, e) => await KhoiTao();
        }

        public UcBanHang(BanHangService service) : this()
        {
            _service = service;
        }

        // ---------- Dữ liệu ----------
        private async Task KhoiTao()
        {
            await Chay(async () =>
            {
                var khach = new List<KhachBanDTO> { new KhachBanDTO { MaKhachHang = null, TenKhachHang = "Khách lẻ" } };
                khach.AddRange(await _service.LayKhachHangAsync());
                cboKhach.DataSource = khach;
                await TaiSanPhamAsync();
            });
        }

        private async Task TaiSanPhamAsync()
        {
            await Chay(async () =>
            {
                _dsSp = await _service.TimSanPhamAsync(txtTim.Text);
                DungChung.GoiYTimKiem(txtTim, _dsSp.SelectMany(s => new[] { s.MaHienThi, s.TenSanPham }));
                _dangNap = true;
                gridSp.Rows.Clear();
                foreach (var sp in _dsSp)
                {
                    int i = gridSp.Rows.Add(sp.MaHienThi, sp.TenSanPham, Tien(sp.GiaTu));
                    gridSp.Rows[i].Tag = sp.MaSanPham;
                }
                gridSp.ClearSelection();
                _dangNap = false;
                if (gridSp.Rows.Count > 0) { gridSp.Rows[0].Selected = true; gridSp.CurrentCell = gridSp.Rows[0].Cells[0]; }
                else { _spChon = null; _bienThe.Clear(); NapMauCo(); }
            });
        }

        private async Task KhiChonSanPham()
        {
            if (_dangNap || gridSp.SelectedRows.Count == 0) return;
            int ma = (int)gridSp.SelectedRows[0].Tag!;
            _spChon = _dsSp.FirstOrDefault(s => s.MaSanPham == ma);
            await Chay(async () =>
            {
                _bienThe = await _service.LayBienTheAsync(ma);
                NapMauCo();
            });
        }

        private void NapMauCo()
        {
            _dangNap = true;
            cboMau.Items.Clear();
            foreach (var m in _bienThe.Select(b => b.TenMauSac).Distinct()) cboMau.Items.Add(m);
            if (cboMau.Items.Count > 0) cboMau.SelectedIndex = 0;
            _dangNap = false;
            KhiDoiMau();
        }

        private void KhiDoiMau()
        {
            if (_dangNap) return;
            cboCo.Items.Clear();
            string? mau = cboMau.SelectedItem as string;
            foreach (var b in _bienThe.Where(b => b.TenMauSac == mau)) cboCo.Items.Add(b.TenKichCo);
            if (cboCo.Items.Count > 0) cboCo.SelectedIndex = 0;
            CapNhatTon();
        }

        private BienTheBanDTO? BienTheChon()
        {
            string? mau = cboMau.SelectedItem as string, co = cboCo.SelectedItem as string;
            return _bienThe.FirstOrDefault(b => b.TenMauSac == mau && b.TenKichCo == co);
        }

        private int TonKhaDung(BienTheBanDTO b) => b.SoLuongTon - (_gio.FirstOrDefault(g => g.MaBienThe == b.MaBienThe)?.SoLuong ?? 0);

        private void CapNhatTon()
        {
            var b = BienTheChon();
            lblTon.Text = b == null ? "" : "Tồn khả dụng: " + TonKhaDung(b) + " sản phẩm · " + b.TenMauSac + " / " + b.TenKichCo;
        }

        // ---------- Giỏ hàng ----------
        private void ThemVaoGio()
        {
            var b = BienTheChon();
            if (_spChon == null || b == null) { GiaoDien.Loi(new InvalidOperationException("Hãy chọn sản phẩm, màu sắc và kích cỡ.")); return; }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0) { GiaoDien.Loi(new InvalidOperationException("Số lượng phải lớn hơn 0.")); return; }
            if (sl > TonKhaDung(b)) { GiaoDien.Loi(new InvalidOperationException(TonKhaDung(b) <= 0
                ? "Hết hàng: " + b.TenMauSac + " / " + b.TenKichCo + " hiện không còn tồn kho. Hãy chọn màu hoặc cỡ khác."
                : "Chỉ còn " + TonKhaDung(b) + " sản phẩm " + b.TenMauSac + " / " + b.TenKichCo + " khả dụng (đã tính cả số trong giỏ).")); return; }

            var dong = _gio.FirstOrDefault(g => g.MaBienThe == b.MaBienThe);
            if (dong == null)
                _gio.Add(new DongGioDTO { MaBienThe = b.MaBienThe, Ten = _spChon.TenSanPham + " · " + b.TenMauSac + " / " + b.TenKichCo, SoLuong = sl, TonKho = b.SoLuongTon, DonGia = b.GiaBan });
            else dong.SoLuong += sl;
            txtSoLuong.Text = "1";
            CapNhatGio();
            CapNhatTon();
        }

        // Bấm "–" hoặc "+" trong cột SL để đổi số lượng
        private void GioBamSoLuong(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1) return;
            var dong = _gio[e.RowIndex];
            // chữ "–    6    +" nằm giữa ô: tính vị trí thật của dấu – và + rồi nới vùng bấm ra mỗi bên cho dễ trúng
            var cell = gridGio.Rows[e.RowIndex].Cells[1];
            var font = cell.InheritedStyle.Font ?? gridGio.Font;
            string text = Convert.ToString(cell.Value) ?? "";
            int rong = gridGio.Columns[1].Width, wChu = TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
            int dau = (rong - wChu) / 2, cuoi = dau + wChu, vung = LogicalToDeviceUnits(22);
            if (e.X >= dau - vung && e.X <= dau + vung) dong.SoLuong--;
            else if (e.X >= cuoi - vung && e.X <= cuoi + vung) { if (dong.SoLuong < dong.TonKho) dong.SoLuong++; }
            else return;
            if (dong.SoLuong <= 0) _gio.Remove(dong);
            CapNhatGio(); CapNhatTon();
        }

        private void XoaDongGio()
        {
            if (gridGio.CurrentRow == null || gridGio.CurrentRow.Index >= _gio.Count) return;
            _gio.RemoveAt(gridGio.CurrentRow.Index);
            CapNhatGio(); CapNhatTon();
        }

        private void CapNhatGio()
        {
            gridGio.Rows.Clear();
            foreach (var g in _gio)
                gridGio.Rows.Add(g.Ten, "–    " + g.SoLuong + "    +", Tien(g.ThanhTien));
            lblSoMatHang.Text = _gio.Count + " mặt hàng";
            CapNhatTong();
        }

        private decimal DocGiamGia()
        {
            return decimal.TryParse(txtGiamGia.Text, out decimal v) ? v : 0;
        }

        private void CapNhatTong()
        {
            decimal tam = _gio.Sum(g => g.ThanhTien);
            decimal giam = Math.Min(DocGiamGia(), tam);
            txtTamTinh.Text = Tien(tam);
            lblTong.Text = Tien(tam - giam);
        }


        private async Task LuuDon(bool hoanTat)
        {
            if (_gio.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
            decimal tam = _gio.Sum(g => g.ThanhTien);
            if (DocGiamGia() > tam) throw new InvalidOperationException("Giảm giá không được lớn hơn tạm tính.");

            string pt = cboThanhToan.SelectedIndex == 1 ? BanHangService.ChuyenKhoan : cboThanhToan.SelectedIndex == 2 ? BanHangService.The : BanHangService.TienMat;
            string hoi = hoanTat ? "Khách thanh toán và nhận hàng? Hệ thống sẽ trừ kho và ghi doanh thu." : "Lưu đơn đặt trước ở trạng thái Chờ xác nhận (chưa trừ kho, chưa ghi doanh thu)?";
            if (MessageBox.Show(hoi + "\nTổng thanh toán: " + lblTong.Text, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int? maKhach = (cboKhach.SelectedItem as KhachBanDTO)?.MaKhachHang;
            int ma = await _service.LuuDonAsync(maKhach, _gio.ToList(), DocGiamGia(), pt, hoanTat);
            if (hoanTat) _maDonCuoi = ma;
            GiaoDien.ThongBao((hoanTat ? "Đã thanh toán đơn " : "Đã lưu đơn (Chờ xác nhận) ") + "DH-" + ma.ToString("D4") + ".");
            if (hoanTat && LuminaApp.GUI.Controls.InChungTu.HoiIn(FindForm(), "hóa đơn DH-" + ma.ToString("D4")))
                await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), s => s.HoaDonAsync(ma));

            _gio.Clear(); txtGiamGia.Text = "0"; cboKhach.SelectedIndex = 0;
            CapNhatGio();
            await TaiSanPhamAsync();   // tải lại tồn kho
        }

        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";

        private static void VeVachChon(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            var g = (DataGridView)sender!;
            if (e.RowIndex < 0 || e.ColumnIndex != 0 || !g.Rows[e.RowIndex].Selected) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.All);
            using var b = new SolidBrush(GiaoDien.Chu);
            e.Graphics!.FillRectangle(b, e.CellBounds.X, e.CellBounds.Y, 3, e.CellBounds.Height);
            e.Handled = true;
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
