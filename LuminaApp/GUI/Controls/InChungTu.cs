using System.Drawing.Printing;
using LuminaApp.DTO;

namespace LuminaApp.GUI.Controls
{
    // In chứng từ: mở cửa sổ xem trước, từ đó chọn máy in hoặc "Microsoft Print to PDF" để lưu PDF.
    public static class InChungTu
    {
        // Gán một lần ở FrmMain
        public static LuminaApp.BLL.InChungTuService? DichVu { get; set; }

        // Lấy dữ liệu chứng từ qua service (có kiểm tra quyền) rồi mở xem trước / in
        public static async Task InAsync(IWin32Window? chu, Func<LuminaApp.BLL.InChungTuService, Task<ChungTuInDTO>> lay)
        {
            try { Xem(chu, await lay(DichVu ?? throw new InvalidOperationException("Chưa cấu hình dịch vụ in."))); }
            catch (Exception ex) { LuminaApp.Common.GiaoDien.Loi(ex); }
        }

        // Hỏi người dùng có muốn in ngay không (dùng sau khi lập chứng từ)
        public static bool HoiIn(IWin32Window? chu, string ten) =>
            MessageBox.Show(chu, "In " + ten + " ngay bây giờ?", "In chứng từ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static PrintDocument TaoTaiLieu(ChungTuInDTO d)
        {
            if (d.KhoK80) return TaoTaiLieuK80(d);
            var doc = new PrintDocument { DocumentName = d.MaChungTu };
            doc.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            int dongDaIn = 0; bool dauTrang = true;
            // Mỗi lần in/xem trước/lưu PDF là một lượt mới: phải đặt lại trạng thái, nếu không lượt in thật sẽ bỏ qua phần đầu và các dòng hàng
            doc.BeginPrint += (s, e) => { dongDaIn = 0; dauTrang = true; };

            doc.PrintPage += (s, e) =>
            {
                var g = e.Graphics!; var vung = e.MarginBounds;
                float x = vung.Left, y = vung.Top, w = vung.Width;
                using var fTen = new Font("Segoe UI", 16, FontStyle.Bold);
                using var fTieuDe = new Font("Segoe UI", 14, FontStyle.Bold);
                using var f = new Font("Segoe UI", 10);
                using var fd = new Font("Segoe UI", 10, FontStyle.Bold);
                using var but = new Pen(Color.Gray, 1);
                var giua = new StringFormat { Alignment = StringAlignment.Center };

                if (dauTrang)
                {
                    g.DrawString("LUMINA FASHION STORE", fTen, Brushes.Black, new RectangleF(x, y, w, 30), giua); y += 30;
                    g.DrawString("Cửa hàng thời trang Lumina", f, Brushes.Gray, new RectangleF(x, y, w, 20), giua); y += 34;
                    g.DrawString(d.TieuDe, fTieuDe, Brushes.Black, new RectangleF(x, y, w, 28), giua); y += 38;
                    foreach (var (nhan, gt) in d.ThongTin)
                    {
                        g.DrawString(nhan + ":", f, Brushes.Gray, x, y);
                        g.DrawString(gt, fd, Brushes.Black, x + 130, y); y += 22;
                    }
                    y += 10;
                }

                // Tiêu đề cột
                float[] cx = new float[d.TyLeCot.Length + 1]; cx[0] = x;
                for (int i = 0; i < d.TyLeCot.Length; i++) cx[i + 1] = cx[i] + d.TyLeCot[i] * w;
                void Dong(string[] o, Font ft, float cao)
                {
                    for (int i = 0; i < o.Length; i++)
                    {
                        var sf = new StringFormat { Alignment = d.CanPhai[i] ? StringAlignment.Far : StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
                        g.DrawString(o[i], ft, Brushes.Black, new RectangleF(cx[i] + 3, y + 3, cx[i + 1] - cx[i] - 6, cao - 4), sf);
                    }
                    y += cao; g.DrawLine(but, x, y, x + w, y);
                }
                g.DrawLine(but, x, y, x + w, y);
                Dong(d.Cot, fd, 26);

                while (dongDaIn < d.Dong.Count)
                {
                    if (y + 30 > vung.Bottom - 120) { dauTrang = false; e.HasMorePages = true; return; }
                    Dong(d.Dong[dongDaIn++], f, 26);
                }
                dauTrang = false;

                y += 10;
                foreach (var (nhan, gt, dam) in d.Tong)
                {
                    var ft = dam ? fd : f;
                    g.DrawString(nhan, ft, Brushes.Black, x + w * 0.45f, y);
                    g.DrawString(gt, ft, Brushes.Black, new RectangleF(x + w * 0.45f, y, w * 0.55f, 22), new StringFormat { Alignment = StringAlignment.Far });
                    y += 24;
                }
                if (!string.IsNullOrWhiteSpace(d.GhiChu)) { y += 6; g.DrawString("Ghi chú: " + d.GhiChu, f, Brushes.Gray, new RectangleF(x, y, w, 40)); y += 40; }
                foreach (var dong in d.GhiChuDoiHang)
                {
                    var kt = g.MeasureString(dong, f, (int)w);
                    g.DrawString(dong, dong.StartsWith("Đã đổi") ? fd : f, Brushes.Black, new RectangleF(x, y, w, kt.Height + 2)); y += kt.Height + 4;
                }
                y += 24;
                g.DrawString("Người lập phiếu", fd, Brushes.Black, new RectangleF(x, y, w / 2, 20), giua);
                g.DrawString("Khách hàng / Người nhận", fd, Brushes.Black, new RectangleF(x + w / 2, y, w / 2, 20), giua);
                y += 70;
                g.DrawString("Cảm ơn quý khách!  In lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), new Font("Segoe UI", 9, FontStyle.Italic), Brushes.Gray, new RectangleF(x, y, w, 20), giua);
                e.HasMorePages = false;
            };

            return doc;
        }

        // Giấy bill 80 mm (in nhiệt): một trang liên tục, mỗi mặt hàng 2 dòng (tên; SL x đơn giá ... thành tiền)
        public static PrintDocument TaoTaiLieuK80(ChungTuInDTO d)
        {
            const int rong = 315;                       // 80 mm = 3,15 inch (đơn vị 1/100 inch)
            const int le = 10;
            int cao = 150 + d.ThongTin.Count * 17 + d.Dong.Count * 38 + d.Tong.Count * 20 + d.GhiChuDoiHang.Count * 34 + 150;
            var doc = new PrintDocument { DocumentName = d.MaChungTu };
            doc.DefaultPageSettings.PaperSize = new PaperSize("K80", rong, Math.Max(cao, 400));
            doc.DefaultPageSettings.Margins = new Margins(le, le, 10, 10);
            doc.PrintPage += (s, e) =>
            {
                var g = e.Graphics!;
                float x = le, w = rong - 2 * le, y = 10;
                using var fTen = new Font("Segoe UI", 11, FontStyle.Bold);
                using var fTieuDe = new Font("Segoe UI", 10, FontStyle.Bold);
                using var f = new Font("Segoe UI", 8);
                using var fd = new Font("Segoe UI", 8, FontStyle.Bold);
                using var net = new Pen(Color.Black, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                var giua = new StringFormat { Alignment = StringAlignment.Center };
                var phai = new StringFormat { Alignment = StringAlignment.Far };
                var cat = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

                g.DrawString("LUMINA FASHION STORE", fTen, Brushes.Black, new RectangleF(x, y, w, 22), giua); y += 22;
                g.DrawString("Cửa hàng thời trang Lumina", f, Brushes.Black, new RectangleF(x, y, w, 16), giua); y += 24;
                g.DrawString(d.TieuDe, fTieuDe, Brushes.Black, new RectangleF(x, y, w, 20), giua); y += 26;
                foreach (var (nhan, gt) in d.ThongTin)
                {
                    g.DrawString(nhan + ":", f, Brushes.Black, x, y);
                    g.DrawString(gt, fd, Brushes.Black, new RectangleF(x + 92, y, w - 92, 16), cat); y += 16;
                }
                y += 4; g.DrawLine(net, x, y, x + w, y); y += 4;
                g.DrawString("Sản phẩm", fd, Brushes.Black, x, y);
                g.DrawString("Thành tiền", fd, Brushes.Black, new RectangleF(x, y, w, 16), phai); y += 18;
                g.DrawLine(net, x, y, x + w, y); y += 4;
                foreach (var o in d.Dong)
                {
                    // cột chuẩn của hóa đơn: [STT, Sản phẩm, SL, Đơn giá, Thành tiền]
                    string ten = o.Length > 1 ? o[1] : o[0];
                    string ct = o.Length >= 5 ? o[2] + " x " + o[3] : "";
                    string tien = o[^1];
                    g.DrawString(ten, f, Brushes.Black, new RectangleF(x, y, w, 16), cat); y += 15;
                    g.DrawString(ct, f, Brushes.Black, new RectangleF(x + 8, y, w - 8, 16), cat);
                    g.DrawString(tien, fd, Brushes.Black, new RectangleF(x, y, w, 16), phai); y += 20;
                }
                g.DrawLine(net, x, y, x + w, y); y += 6;
                foreach (var (nhan, gt, dam) in d.Tong)
                {
                    var ft = dam ? fd : f;
                    g.DrawString(nhan, ft, Brushes.Black, x, y);
                    g.DrawString(gt, ft, Brushes.Black, new RectangleF(x, y, w, 18), phai); y += 19;
                }
                if (!string.IsNullOrWhiteSpace(d.GhiChu)) { y += 4; g.DrawString("Ghi chú: " + d.GhiChu, f, Brushes.Black, new RectangleF(x, y, w, 30)); y += 30; }
                foreach (var dong in d.GhiChuDoiHang)
                {
                    var kt = g.MeasureString(dong, f, (int)w);
                    g.DrawString(dong, dong.StartsWith("Đã đổi") ? fd : f, Brushes.Black, new RectangleF(x, y, w, kt.Height + 2)); y += kt.Height + 3;
                }
                y += 8;
                using var fn = new Font("Segoe UI", 8, FontStyle.Italic);
                g.DrawString("Cảm ơn quý khách!", fn, Brushes.Black, new RectangleF(x, y, w, 16), giua); y += 16;
                g.DrawString("In lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fn, Brushes.Black, new RectangleF(x, y, w, 16), giua);
                e.HasMorePages = false;
            };
            return doc;
        }

        public static void Xem(IWin32Window? chu, ChungTuInDTO d)
        {
            using var doc = TaoTaiLieu(d);
            using var xem = new PrintPreviewDialog { Document = doc, Width = 900, Height = 820, StartPosition = FormStartPosition.CenterParent, Text = "In " + d.MaChungTu };
            xem.ShowDialog(chu);
        }
    }
}
