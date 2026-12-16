using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BaoCao
{
    // Báo cáo cửa hàng: doanh thu theo kỳ, hàng bán chạy, tồn theo màu/cỡ và đơn theo trạng thái.
    // Giao diện nằm trong UcBaoCao.Designer.cs (kéo thả được).
    public partial class UcBaoCao : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private BaoCaoService _service = null!;

        // Các kỳ chọn nhanh: số ngày (0 = từ đầu năm đến nay)
        private static readonly int[] KyNgay = { 7, 30, 90, 0 };
        private string _nhom = "Ngay";
        private readonly Dictionary<string, RoundedButton> _nutNhom = new Dictionary<string, RoundedButton>();
        private BaoCaoDTO? _dl;

        public UcBaoCao()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            DungChung.KieuLuoiThietKe(gridBanChay, 44);
            DungChung.KieuLuoiThietKe(gridTon, 44);
            DungChung.GanHop(pnlKy, cboKy);
            foreach (var g in new[] { gridBanChay, gridTon })
            {
                g.DefaultCellStyle.SelectionBackColor = Color.White;
                g.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            }
            _nutNhom["Ngay"] = btnNgay; _nutNhom["Thang"] = btnThang; _nutNhom["Nam"] = btnNam;
            if (DesignMode) return;

            foreach (int n in KyNgay)
            {
                var (tu, den) = KhoangNgay(n);
                string ten = n == 0 ? "Năm nay" : n + " ngày gần nhất";
                cboKy.Items.Add(tu.ToString("dd/MM") + " – " + den.ToString("dd/MM/yyyy") + "  ·  " + ten);
            }
            cboKy.SelectedIndex = 0;
            btnApDung.Click += async (s, e) => await TaiAsync();
            btnXuatExcel.Click += (s, e) => XuatExcel();
            btnXuatPDF.Click += (s, e) => XuatPdf();
            foreach (var (ma, b) in _nutNhom)
            {
                string m = ma;
                b.Click += async (s, e) => { _nhom = m; DanhDauNhom(); await TaiAsync(); };
            }
            DanhDauNhom();
            Load += async (s, e) => { ActiveControl = bieuDo; await TaiAsync(); };
        }

        public UcBaoCao(BaoCaoService service) : this()
        {
            _service = service;
        }

        private static (DateTime tu, DateTime den) KhoangNgay(int soNgay)
        {
            DateTime den = DateTime.Today;
            return soNgay == 0 ? (new DateTime(den.Year, 1, 1), den) : (den.AddDays(-(soNgay - 1)), den);
        }

        private void DanhDauNhom()
        {
            foreach (var (ma, b) in _nutNhom)
            {
                bool chon = ma == _nhom;
                b.NormalColor = chon ? GiaoDien.Chu : Color.White;
                b.HoverColor = chon ? GiaoDien.ChuDam : Color.FromArgb(0xFD, 0xF1, 0xF4);
                b.ForeColor = chon ? Color.White : GiaoDien.Text;
                b.BorderColor = chon ? Color.Empty : GiaoDien.VienNut;
                b.Invalidate();
            }
        }

        // ---------- Dữ liệu ----------
        private async Task TaiAsync()
        {
            var (tu, den) = KhoangNgay(KyNgay[Math.Max(0, cboKy.SelectedIndex)]);
            try { _dl = await _service.LayAsync(tu, den, _nhom); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }
            var d = _dl;

            lblTieuDeBieuDo.Text = _nhom == "Ngay" ? "Doanh thu theo ngày" : _nhom == "Thang" ? "Doanh thu theo tháng" : "Doanh thu theo năm";
            lblPhuBieuDo.Text = d.TongDoanhThu.ToString("N0", Vi) + " ₫ trong kỳ · Đơn vị: triệu ₫";
            bieuDo.DatDuLieu(d.BieuDo);

            gridBanChay.Rows.Clear();
            foreach (var b in d.BanChay) gridBanChay.Rows.Add(b.SanPham, b.SoLuong);
            gridBanChay.ClearSelection();

            gridTon.Columns.Clear();
            gridTon.Columns.Add("Mau", "Màu");
            foreach (string co in d.KichCo) gridTon.Columns.Add("c" + co, co);
            gridTon.Columns.Add("Tong", "Tổng");
            gridTon.Columns[0].FillWeight = 34;
            for (int i = 1; i < gridTon.Columns.Count; i++) gridTon.Columns[i].FillWeight = 66f / (gridTon.Columns.Count - 1);
            gridTon.Rows.Clear();
            foreach (var m in d.TonTheoMau)
            {
                var cells = new List<object> { m.MauSac };
                foreach (string co in d.KichCo) cells.Add(m.TheoCo[co]);
                cells.Add(m.Tong);
                gridTon.Rows.Add(cells.ToArray());
            }
            gridTon.ClearSelection();

            lblPhuDon.Text = d.TongDon + " đơn trong kỳ";
            thanhDon.DatDuLieu(d.DonHoanTat, d.DonChoXacNhan, d.DonDaHuy);
        }

        // ---------- Xuất báo cáo ----------
        private void XuatExcel()
        {
            if (_dl == null) return;
            using var dlg = new SaveFileDialog { Filter = "Tệp CSV (mở được bằng Excel)|*.csv", FileName = "BaoCao_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                var d = _dl;
                var sb = new StringBuilder();
                string Q(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";
                sb.AppendLine("BÁO CÁO CỬA HÀNG," + Q(d.TuNgay.ToString("dd/MM/yyyy") + " - " + d.DenNgay.ToString("dd/MM/yyyy")));
                sb.AppendLine("Tổng doanh thu (VND)," + d.TongDoanhThu.ToString("0"));
                sb.AppendLine();
                sb.AppendLine("Doanh thu," + "Giá trị (VND)");
                foreach (var p in d.BieuDo) sb.AppendLine(Q(p.Nhan) + "," + p.GiaTri.ToString("0"));
                sb.AppendLine();
                sb.AppendLine("Sản phẩm bán chạy,Số lượng bán");
                foreach (var b in d.BanChay) sb.AppendLine(Q(b.SanPham) + "," + b.SoLuong);
                sb.AppendLine();
                sb.AppendLine("Màu," + string.Join(",", d.KichCo.Select(Q)) + ",Tổng");
                foreach (var m in d.TonTheoMau) sb.AppendLine(Q(m.MauSac) + "," + string.Join(",", d.KichCo.Select(c => m.TheoCo[c])) + "," + m.Tong);
                sb.AppendLine();
                sb.AppendLine("Trạng thái đơn,Số đơn");
                sb.AppendLine("Hoàn tất," + d.DonHoanTat); sb.AppendLine("Chờ xác nhận," + d.DonChoXacNhan); sb.AppendLine("Đã hủy," + d.DonDaHuy);
                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                GiaoDien.ThongBao("Đã xuất báo cáo: " + dlg.FileName);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private void XuatPdf()
        {
            if (tlpGoc == null) return;
            using var dlg = new SaveFileDialog { Filter = "Tệp PDF|*.pdf", FileName = "BaoCao_" + DateTime.Today.ToString("yyyyMMdd") + ".pdf" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                using var anhDay = new Bitmap(tlpGoc.Width, tlpGoc.Height);
                tlpGoc.DrawToBitmap(anhDay, new Rectangle(Point.Empty, anhDay.Size));
                // Cắt bỏ thanh lọc (có nút Xuất Excel / Xuất PDF) khỏi ảnh báo cáo
                var loc = tlpGoc.GetControlFromPosition(0, 1)!.Bounds;
                int cao = anhDay.Height - loc.Height - 12;
                using var anh = new Bitmap(anhDay.Width, cao);
                using (var g = Graphics.FromImage(anh))
                {
                    g.DrawImage(anhDay, new Rectangle(0, 0, anhDay.Width, loc.Top), new Rectangle(0, 0, anhDay.Width, loc.Top), GraphicsUnit.Pixel);
                    g.DrawImage(anhDay, new Rectangle(0, loc.Top, anhDay.Width, anhDay.Height - loc.Bottom - 12), new Rectangle(0, loc.Bottom + 12, anhDay.Width, anhDay.Height - loc.Bottom - 12), GraphicsUnit.Pixel);
                }
                var pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!pd.PrinterSettings.IsValid) { MessageBox.Show("Máy chưa có máy in \"Microsoft Print to PDF\" nên không xuất PDF được.\nHãy dùng Xuất Excel.", "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = dlg.FileName;
                pd.DefaultPageSettings.Landscape = true;
                pd.PrintPage += (s, e) =>
                {
                    RectangleF vung = e.MarginBounds;
                    float tiLe = Math.Min(vung.Width / anh.Width, vung.Height / anh.Height);
                    e.Graphics!.DrawImage(anh, vung.Left, vung.Top, anh.Width * tiLe, anh.Height * tiLe);
                };
                pd.Print();
                GiaoDien.ThongBao("Đã xuất báo cáo: " + dlg.FileName);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

    }
}
