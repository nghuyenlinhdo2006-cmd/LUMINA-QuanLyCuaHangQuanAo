using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TongQuan
{
    // Trang Tổng quan: 4 thẻ số liệu, biểu đồ doanh thu, sản phẩm bán chạy, đơn hàng gần đây.
    // Giao diện nằm trong UcTongQuan.Designer.cs (kéo thả được); biểu đồ là control BieuDoCot (BieuDoCot.cs).
    public partial class UcTongQuan : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        private TongQuanService _service = null!;
        private int _soNgay = 7;
        private bool _dangTai;

        public UcTongQuan()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(gridDon, 40);
            gridDon.DefaultCellStyle.SelectionBackColor = Color.White;
            if (DesignMode) return;

            lblNgayHomNay.Text = DateTime.Today.ToString("dd/MM/yyyy");
            cboKy.SelectedIndex = 0;
            cboKy.SelectedIndexChanged += async (s, e) =>
            {
                _soNgay = cboKy.SelectedIndex == 0 ? 7 : cboKy.SelectedIndex == 1 ? 30 : 365;
                await TaiDuLieuAsync();
            };
            pnlDau.Resize += (s, e) => DatViTriKy();
            lblKhoang.SizeChanged += (s, e) => DatViTriKy();
            cardBieuDo.Resize += (s, e) => lblChuThich.Location = new Point(cardBieuDo.Width - lblChuThich.Width - LogicalToDeviceUnits(16), LogicalToDeviceUnits(14));
            cardDonGanDay.Resize += (s, e) => lblNgayHomNay.Location = new Point(cardDonGanDay.Width - lblNgayHomNay.Width - LogicalToDeviceUnits(16), LogicalToDeviceUnits(16));
            cardBanChay.Resize += (s, e) => pnlBanChay.Size = new Size(cardBanChay.Width - LogicalToDeviceUnits(32), cardBanChay.Height - LogicalToDeviceUnits(76));
            gridDon.CellPainting += GridDon_CellPainting;
            Load += async (s, e) => await TaiDuLieuAsync();
        }

        public UcTongQuan(TongQuanService service) : this()
        {
            _service = service;
        }

        // Kỳ báo cáo + khoảng ngày canh phải theo chiều rộng thật
        private void DatViTriKy()
        {
            cboKy.Location = new Point(pnlDau.Width - cboKy.Width, LogicalToDeviceUnits(6));
            lblKyBaoCao.Location = new Point(cboKy.Left - lblKyBaoCao.Width - LogicalToDeviceUnits(12), LogicalToDeviceUnits(11));
            lblKhoang.Location = new Point(pnlDau.Width - lblKhoang.Width, LogicalToDeviceUnits(35));
        }

        // Vẽ trạng thái dạng "chip" bo tròn
        private void GridDon_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 4) return;
            e.PaintBackground(e.CellBounds, false);

            string text = Convert.ToString(e.FormattedValue) ?? "";
            (Color nen, Color chu) = MauTrangThai(text);
            Font f = new Font(GiaoDien.Font, 8.5f);
            Size sz = TextRenderer.MeasureText(text, f);
            var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, sz.Width + 22, 24);

            var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Gfx.RoundRect(chip, 12))
            using (var b = new SolidBrush(nen))
                e.Graphics.FillPath(b, path);
            TextRenderer.DrawText(e.Graphics, text, f, chip, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Graphics.SmoothingMode = smCu;
            using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            f.Dispose();
            e.Handled = true;
        }

        private static (Color, Color) MauTrangThai(string text)
        {
            switch (text)
            {
                case "Hoàn tất": return (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);
                case "Chờ xác nhận": return (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12));
                default: return (Color.FromArgb(0xF1, 0xF1, 0xF3), GiaoDien.Muted);
            }
        }

        private static string TenTrangThai(string t)
        {
            switch (t)
            {
                case "DaHoanTat": return "Hoàn tất";
                case "ChoXacNhan": return "Chờ xác nhận";
                case "DaHuy": return "Đã hủy";
                default: return t;
            }
        }

        // ---------- Nạp dữ liệu ----------
        private async Task TaiDuLieuAsync()
        {
            if (_dangTai) return;
            _dangTai = true;
            try
            {
                TongQuanDTO d = await _service.LayAsync(_soNgay);
                HienThi(d);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
            finally { _dangTai = false; }
        }

        private void HienThi(TongQuanDTO d)
        {
            lblKhoang.Text = d.TheoThang
                ? d.TuNgay.ToString("MM/yyyy") + " – " + d.DenNgay.ToString("MM/yyyy")
                : d.TuNgay.ToString("dd/MM") + " – " + d.DenNgay.ToString("dd/MM/yyyy");
            lblBieuDoTieuDe.Text = d.TheoThang ? "Doanh thu theo tháng" : "Doanh thu theo ngày";

            lblDoanhThu.Text = d.DoanhThuKy.ToString("N0", Vi) + " ₫";
            DatSoSanh(lblDoanhThuPhu, d.DoanhThuKy, d.DoanhThuKyTruoc, "so với kỳ trước", true);

            lblDon.Text = d.SoDonKy.ToString("N0", Vi);
            int chenh = d.SoDonKy - d.SoDonKyTruoc;
            lblDonPhu.Text = (chenh >= 0 ? "+" : "") + chenh + " đơn so với kỳ trước";
            lblDonPhu.ForeColor = chenh >= 0 ? GiaoDien.Xanh : GiaoDien.Do;

            lblSanPham.Text = d.SoSanPham.ToString("N0", Vi);
            lblSanPhamPhu.Text = d.SoThuongHieu + " thương hiệu đang bán";

            lblHetHang.Text = d.BienTheDuoiDinhMuc.ToString("N0", Vi);
            lblHetHangPhu.Text = "Biến thể tồn từ " + _service.DinhMucTon + " trở xuống";
            lblHetHangPhu.ForeColor = Color.FromArgb(0x9A, 0x6B, 0x12);

            bieuDo.DatDuLieu(d.BieuDo);
            DungBanChay(d.BanChay);

            gridDon.Rows.Clear();
            foreach (DonGanDayDTO x in d.DonGanDay)
            {
                gridDon.Rows.Add("DH-" + x.MaHoaDon.ToString("D4"), x.KhachHang,
                    x.NgayLap.ToString("dd/MM/yyyy HH:mm"), x.TongTien.ToString("N0", Vi) + " ₫", TenTrangThai(x.TrangThai));
            }
        }

        private static void DatSoSanh(Label lbl, decimal ky, decimal truoc, string hau, bool phanTram)
        {
            if (truoc <= 0)
            {
                lbl.Text = ky > 0 ? "Kỳ trước chưa có doanh thu" : "Chưa có doanh thu trong kỳ";
                lbl.ForeColor = GiaoDien.Muted;
                return;
            }
            decimal pct = (ky - truoc) / truoc * 100m;
            lbl.Text = (pct >= 0 ? "▲ +" : "▼ ") + pct.ToString("0.0", Vi) + "% " + hau;
            lbl.ForeColor = pct >= 0 ? GiaoDien.Xanh : GiaoDien.Do;
        }

        private void DungBanChay(List<BanChayDTO> ds)
        {
            foreach (Control c in pnlBanChay.Controls.Cast<Control>().ToList()) { pnlBanChay.Controls.Remove(c); c.Dispose(); }

            if (ds.Count == 0)
            {
                pnlBanChay.Controls.Add(Nhan("Chưa có dữ liệu bán hàng trong kỳ.", 9.5f, FontStyle.Regular, GiaoDien.Muted, 0, 8, Color.White));
                return;
            }

            for (int i = ds.Count - 1; i >= 0; i--)   // Dock Top: thêm ngược để đúng thứ tự
            {
                BanChayDTO x = ds[i];
                var hang = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.White };
                if (i < ds.Count - 1)
                    hang.Paint += (s, e) => { using var pen = new Pen(GiaoDien.Vien); e.Graphics.DrawLine(pen, 0, hang.Height - 1, hang.Width, hang.Height - 1); };

                var so = new RoundedPanel { Size = new Size(30, 30), Location = new Point(0, 16), Radius = 6, FillColor = GiaoDien.Hong, ShowBorder = false, BackColor = Color.White };
                so.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill, Text = (i + 1).ToString("00"), TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = GiaoDien.Chu, BackColor = GiaoDien.Hong, Font = new Font(GiaoDien.Font, 8.5f)
                });
                var ten = Nhan(x.TenSanPham, 10f, FontStyle.Bold, GiaoDien.Text, 42, 10, Color.White);
                var phu = Nhan("SP-" + x.MaSanPham.ToString("D3") + " · " + x.ThuongHieu, 8.5f, FontStyle.Regular, GiaoDien.Muted, 42, 32, Color.White);
                var sl = Nhan(x.SoLuong + " SP", 9.5f, FontStyle.Bold, GiaoDien.Chu, 0, 20, Color.White);
                hang.Controls.AddRange(new Control[] { so, ten, phu, sl });
                hang.Resize += (s, e) => sl.Location = new Point(hang.Width - sl.Width, 20);
                pnlBanChay.Controls.Add(hang);
            }
        }

        // Đặt nhãn dưới ngay dưới nhãn trên theo chiều cao thật (tránh chồng chữ khi DPI/font lớn)
        private static Label Nhan(string text, float size, FontStyle style, Color mau, int x, int y, Color nen)
        {
            return new Label
            {
                Text = text, AutoSize = true, Location = new Point(x, y), BackColor = nen, ForeColor = mau,
                Font = new Font(GiaoDien.Font, size, style)
            };
        }
    }
}
