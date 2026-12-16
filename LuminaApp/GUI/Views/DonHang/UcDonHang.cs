using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.DonHang
{
    // Quản lý đơn hàng: tra cứu, xem chi tiết, hủy đơn chưa thanh toán.
    // Giao diện nằm trong UcDonHang.Designer.cs (kéo thả được).
    public partial class UcDonHang : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private DonHangService _service = null!;

        private List<DonHangDTO> _ds = new List<DonHangDTO>();
        private int _lanTai;
        private DonHangDTO? _chon;
        private bool _dangNap;

        // Sự kiện yêu cầu FrmMain chuyển sang chức năng khác: (chức năng, mã đơn kèm theo nếu có)
        public event Action<ChucNang, string?>? YeuCauMo;

        public UcDonHang()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(grid, 46);
            DungChung.KieuLuoiThietKe(gridCT, 40);
            DungChung.GanHop(pnlTim, txtTim); DungChung.GanHop(pnlNgay, dtpNgay); DungChung.GanHop(pnlTrangThai, cboTrangThai);
            if (DesignMode) return;

            dtpNgay.ShowCheckBox = true; dtpNgay.Checked = false;    // bỏ chọn = xem mọi ngày
            cboTrangThai.SelectedIndex = 0;
            gridCT.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCT.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCT.DefaultCellStyle.SelectionBackColor = Color.White;
            gridCT.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.SelectionChanged += async (s, e) => await KhiChon();
            grid.CellPainting += Grid_CellPainting;

            // Nút "+ Tạo đơn hàng" chỉ hiện với vai trò được bán hàng, bám góc phải tiêu đề
            btnTaoDonHang.Visible = PhienDangNhap.CoQuyen(ChucNang.BanHang);
            pnlDau.Resize += (s, e) => btnTaoDonHang.Location = new Point(pnlDau.Width - btnTaoDonHang.Width, LogicalToDeviceUnits(2));
            btnTaoDonHang.Click += (s, e) => YeuCauMo?.Invoke(ChucNang.BanHang, null);

            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            // lọc ngay khi gõ (chờ 350 ms sau phím cuối), đổi ngày hoặc trạng thái cũng lọc luôn
            var hen = new System.Windows.Forms.Timer { Interval = 350 };
            hen.Tick += async (s, e) => { hen.Stop(); await TaiAsync(); };
            txtTim.TextChanged += (s, e) => { hen.Stop(); hen.Start(); };
            Disposed += (s, e) => hen.Dispose();
            cboTrangThai.SelectedIndexChanged += async (s, e) => await TaiAsync();
            dtpNgay.ValueChanged += async (s, e) => await TaiAsync();
            btnTimKiem.Click += async (s, e) => await TaiAsync();

            btnIn.Click += async (s, e) => { if (_chon != null) { int ma = _chon.MaHoaDon; await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), sv => sv.HoaDonAsync(ma)); } };
            btnXacNhan.Click += async (s, e) => await Chay(XacNhan);
            btnHuy.Click += async (s, e) => await Chay(Huy);
            btnDoiTra.Click += (s, e) => { if (_chon != null) YeuCauMo?.Invoke(ChucNang.DoiTra, _chon.MaHienThi); };

            HienChiTiet(null, new List<DongDonHangDTO>());
            Load += async (s, e) => await TaiAsync();
        }

        public UcDonHang(DonHangService service) : this()
        {
            _service = service;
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
            else if (e.ColumnIndex == 4)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                var (nen, chu) = MauChip(text);
                using var f = new Font(GiaoDien.Font, 8.5f);
                Size sz = TextRenderer.MeasureText(text, f);
                int rong = Math.Min(sz.Width + 24, e.CellBounds.Width - 12);
                var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, rong, 26);
                var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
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

        private static (Color nen, Color chu) MauChip(string tenTrangThai)
        {
            switch (tenTrangThai)
            {
                case "Hoàn tất": return (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);
                case "Hoàn tất · Đã đổi hàng": return (Color.FromArgb(0xE4, 0xEE, 0xFA), Color.FromArgb(0x2F, 0x5D, 0x9E));
                case "Chờ xác nhận": return (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12));
                default: return (Color.FromArgb(0xF3, 0xF1, 0xF2), GiaoDien.Muted);
            }
        }

        // Hóa đơn gốc đã có phiếu đổi hàng: vẫn là Hoàn tất (giữ doanh thu, tồn kho) nhưng gắn nhãn để phân biệt
        private static string TenHienThi(DonHangDTO d) =>
            d.TrangThai == DonHangRepository.HoanTat && d.SoLanDoi > 0 ? "Hoàn tất · Đã đổi hàng" : TenTrangThai(d.TrangThai);

        private static string TenTrangThai(string ma)
        {
            switch (ma)
            {
                case DonHangRepository.HoanTat: return "Hoàn tất";
                case DonHangRepository.ChoXacNhan: return "Chờ xác nhận";
                case DonHangRepository.DaHuy: return "Đã hủy";
                default: return ma;
            }
        }

        // ---------- Dữ liệu ----------
        private async Task TaiAsync(int? chonLai = null)
        {
            string? tt = cboTrangThai.SelectedIndex switch
            {
                1 => DonHangRepository.HoanTat,
                2 => DonHangRepository.ChoXacNhan,
                3 => DonHangRepository.DaHuy,
                _ => null
            };
            DateTime? ngay = dtpNgay.Checked ? dtpNgay.Value.Date : null;
            int lan = ++_lanTai;
            List<DonHangDTO> kq;
            try { kq = await _service.TimAsync(txtTim.Text, ngay, tt); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            if (lan != _lanTai) return;   // đã có lần tìm mới hơn, bỏ kết quả cũ
            _ds = kq;
            DungChung.GoiYTimKiem(txtTim, _ds.SelectMany(d => new[] { d.MaHienThi, d.TenKhach, d.NhanVien }));

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var d in _ds)
            {
                int i = grid.Rows.Add(d.MaHienThi, d.TenKhach, d.NgayLap.ToString("dd/MM/yy HH:mm"), Tien(d.TongTien), TenHienThi(d));
                grid.Rows[i].Tag = d.MaHoaDon;
            }
            grid.ClearSelection();
            _dangNap = false;
            lblDem.Text = _ds.Count + " đơn hàng";

            DataGridViewRow? dong = null;
            if (chonLai != null) dong = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Tag! == chonLai);
            dong ??= grid.Rows.Count > 0 ? grid.Rows[0] : null;
            if (dong != null) { dong.Selected = true; grid.CurrentCell = dong.Cells[0]; }
            else await KhiChon();
        }

        private async Task KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(d => d.MaHoaDon == (int)grid.SelectedRows[0].Tag!) : null;
            if (_chon == null) { HienChiTiet(null, new List<DongDonHangDTO>()); return; }
            try
            {
                var ct = await _service.LayChiTietAsync(_chon.MaHoaDon);
                HienChiTiet(_chon, ct);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private void HienChiTiet(DonHangDTO? d, List<DongDonHangDTO> ct)
        {
            gridCT.Rows.Clear();
            foreach (var c in ct) gridCT.Rows.Add(c.MatHang, c.SoLuong, Tien(c.ThanhTien));
            gridCT.ClearSelection();

            if (d == null)
            {
                lblTieuDeCT.Text = "Chi tiết đơn hàng"; lblPhuCT.Text = "";
                lblTT.Text = lblHinhThuc.Text = lblThanhToan.Text = lblNhanVien.Text = lblGiam.Text = "";
                lblHuongDan.Text = "Đơn Chờ xác nhận: chưa trừ kho, chưa ghi doanh thu.\nHoàn thành: đã trừ kho và ghi doanh thu.\nĐã hủy: lưu lý do, không tính doanh thu.";
                lblTong.Text = Tien(0);
                btnHuy.Enabled = btnXacNhan.Enabled = btnIn.Enabled = btnDoiTra.Enabled = false;
                return;
            }
            lblTieuDeCT.Text = "Chi tiết · " + d.MaHienThi;
            lblPhuCT.Text = d.TenKhach + " · " + d.NgayLap.ToString("dd/MM/yyyy 'lúc' HH:mm");
            lblTT.Text = TenHienThi(d);
            lblTT.ForeColor = MauChip(TenHienThi(d)).chu;
            lblHinhThuc.Text = d.LoaiHoaDon == "DatHang" ? "Đặt trước (qua bước Chờ xác nhận)" : "Bán trực tiếp tại quầy";
            lblThanhToan.Text = d.PhuongThuc switch { "TienMat" => "Tiền mặt", "ChuyenKhoan" => "Chuyển khoản", "The" => "Thẻ", _ => d.PhuongThuc };
            lblNhanVien.Text = d.NhanVien;
            lblGiam.Text = Tien(d.GiamGia);
            lblTong.Text = Tien(d.TongTien);

            bool ghi = PhienDangNhap.CoQuyenGhi(ChucNang.DonHang);
            bool cho = d.TrangThai == DonHangRepository.ChoXacNhan, xong = d.TrangThai == DonHangRepository.HoanTat;
            btnXacNhan.Enabled = ghi && cho;
            btnHuy.Enabled = cho && PhienDangNhap.CoQuyenGhi(ChucNang.HuyDon);
            btnIn.Enabled = xong;
            btnDoiTra.Enabled = xong && d.SoLanDoi == 0 && PhienDangNhap.CoQuyen(ChucNang.DoiTra);
            lblHuongDan.Text = cho
                ? "Đơn đặt trước: CHƯA trừ tồn kho, CHƯA ghi doanh thu.\n• Khách thanh toán và nhận hàng → Hoàn thành đơn (kiểm tra đủ tồn rồi mới trừ kho).\n• Khách không lấy → Hủy đơn (bắt buộc nhập lý do)."
                : xong
                    ? (d.SoLanDoi > 0 ? "ĐƠN GỐC ĐÃ CÓ " + d.SoLanDoi + " PHIẾU ĐỔI HÀNG (xem ở màn Đổi hàng); đơn này vẫn tính doanh thu như cũ.\n" : "") + "Đã trừ kho và ghi doanh thu" + (d.NgayXacNhan != null ? " lúc " + d.NgayXacNhan.Value.ToString("dd/MM HH:mm") : "") + ".\nĐơn hoàn thành KHÔNG hủy trực tiếp được. Khách muốn đổi size/màu hoặc trả hàng → bấm Đổi hàng."
                    : (d.GhiChu ?? "Đơn đã hủy.") + "\nĐơn đã hủy không tính doanh thu; tồn kho không thay đổi vì chưa từng bị trừ.";
        }

        private async Task Huy()
        {
            if (_chon == null) return;
            string? lyDo = HoiLyDo("Hủy đơn " + _chon.MaHienThi);
            if (lyDo == null) return;
            int ma = _chon.MaHoaDon;
            string hien = _chon.MaHienThi;
            await _service.HuyAsync(ma, lyDo);
            GiaoDien.ThongBao("Đã hủy đơn " + hien + ". Tồn kho không thay đổi.");
            await TaiAsync(ma);
        }

        private async Task XacNhan()
        {
            if (_chon == null) return;
            if (MessageBox.Show("Khách đã thanh toán và nhận hàng? Hệ thống sẽ trừ tồn kho và ghi nhận doanh thu cho đơn " + _chon.MaHienThi + ".",
                "Hoàn thành đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int ma = _chon.MaHoaDon; string hien = _chon.MaHienThi;
            await _service.XacNhanAsync(ma);
            GiaoDien.ThongBao("Đơn " + hien + " đã hoàn thành: đã trừ kho và ghi nhận doanh thu.");
            if (LuminaApp.GUI.Controls.InChungTu.HoiIn(FindForm(), "hóa đơn " + hien))
                await LuminaApp.GUI.Controls.InChungTu.InAsync(FindForm(), sv => sv.HoaDonAsync(ma));
            await TaiAsync(ma);
        }

        // Hộp nhập lý do hủy; trả null nếu bấm Hủy bỏ hoặc để trống
        private string? HoiLyDo(string tieuDe)
        {
            using var f = new Form { Text = tieuDe, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(LogicalToDeviceUnits(420), LogicalToDeviceUnits(170)), Font = new Font(GiaoDien.Font, 9.5f) };
            var l = new Label { Text = "Lý do hủy (bắt buộc):", AutoSize = true, Left = LogicalToDeviceUnits(14), Top = LogicalToDeviceUnits(12) };
            var t = new TextBox { Left = LogicalToDeviceUnits(14), Top = LogicalToDeviceUnits(38), Width = LogicalToDeviceUnits(390), Height = LogicalToDeviceUnits(60), Multiline = true };
            var ok = new Button { Text = "Xác nhận hủy", DialogResult = DialogResult.OK, Left = LogicalToDeviceUnits(190), Top = LogicalToDeviceUnits(118), Width = LogicalToDeviceUnits(120), Height = LogicalToDeviceUnits(34) };
            var no = new Button { Text = "Đóng", DialogResult = DialogResult.Cancel, Left = LogicalToDeviceUnits(320), Top = LogicalToDeviceUnits(118), Width = LogicalToDeviceUnits(84), Height = LogicalToDeviceUnits(34) };
            f.Controls.AddRange(new Control[] { l, t, ok, no });
            f.AcceptButton = ok; f.CancelButton = no;
            if (f.ShowDialog(FindForm()) != DialogResult.OK) return null;
            string v = t.Text.Trim();
            if (v.Length == 0) { GiaoDien.Loi(new InvalidOperationException("Vui lòng nhập lý do hủy đơn.")); return null; }
            return v;
        }

        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";


        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
