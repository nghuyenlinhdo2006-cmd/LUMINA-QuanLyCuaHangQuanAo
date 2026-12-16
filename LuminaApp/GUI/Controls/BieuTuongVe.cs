using System.Drawing.Drawing2D;

namespace LuminaApp.GUI.Controls
{
    // Vẽ icon nét mảnh (kiểu Lucide/Feather, lưới 24x24) bằng GDI+, không cần font hay file ảnh.
    public static class BieuTuongVe
    {
        public static readonly string[] CacKhoa =
        {
            "tongquan", "sanpham", "danhmuc", "khachhang", "nhacungcap", "nhapkho",
            "banhang", "donhang", "doitra", "tonkho", "baocao", "nguoidung", "dangxuat"
        };

        public static bool CoIcon(string khoa) => Array.IndexOf(CacKhoa, khoa) >= 0;

        // Vẽ icon vào hình vuông r (cạnh = r.Width)
        public static void Ve(Graphics g, string khoa, Rectangle r, Color mau)
        {
            var cu = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = r.Width / 24f;
            PointF P(float x, float y) => new PointF(r.X + x * k, r.Y + y * k);
            RectangleF R(float x, float y, float w, float h) => new RectangleF(r.X + x * k, r.Y + y * k, w * k, h * k);

            using var pen = new Pen(mau, Math.Max(1.5f, 1.75f * k))
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
            };

            void Duong(params float[] xy)
            {
                var pts = new PointF[xy.Length / 2];
                for (int i = 0; i < pts.Length; i++) pts[i] = P(xy[2 * i], xy[2 * i + 1]);
                g.DrawLines(pen, pts);
            }
            void Khung(float x, float y, float w, float h, float bk)
            {
                using var p = Gfx.RoundRect(Rectangle.Round(R(x, y, w, h)), (int)Math.Round(bk * 2 * k));
                g.DrawPath(pen, p);
            }
            void Bezier(float x1, float y1, float c1x, float c1y, float c2x, float c2y, float x2, float y2)
                => g.DrawBezier(pen, P(x1, y1), P(c1x, c1y), P(c2x, c2y), P(x2, y2));

            switch (khoa)
            {
                case "tongquan":
                    Khung(3, 3, 7, 7, 1.5f); Khung(14, 3, 7, 7, 1.5f);
                    Khung(3, 14, 7, 7, 1.5f); Khung(14, 14, 7, 7, 1.5f);
                    break;
                case "sanpham": // áo thun
                    Duong(8, 3, 3, 6.5f, 5.5f, 10, 8, 8.5f, 8, 20.5f, 16, 20.5f, 16, 8.5f, 18.5f, 10, 21, 6.5f, 16, 3);
                    Bezier(8, 3, 9, 6, 15, 6, 16, 3);
                    break;
                case "danhmuc": // khung vuông bo góc, cột dọc bên trái, các dòng bên phải
                    Khung(3.5f, 3.5f, 17, 17, 1.5f);
                    Duong(9, 3.5f, 9, 20.5f);
                    Duong(12.5f, 8.5f, 16.5f, 8.5f); Duong(12.5f, 12, 16.5f, 12); Duong(12.5f, 15.5f, 16.5f, 15.5f);
                    break;
                case "khachhang": // hai người
                    g.DrawEllipse(pen, R(5.5f, 3.5f, 7, 7));
                    Bezier(2.5f, 20.5f, 2.5f, 16.5f, 5.5f, 14.5f, 9, 14.5f);
                    Bezier(9, 14.5f, 12.5f, 14.5f, 15.5f, 16.5f, 15.5f, 20.5f);
                    Bezier(15.5f, 3.5f, 18.5f, 4.2f, 18.5f, 9.8f, 15.5f, 10.5f);
                    Bezier(18.5f, 14.8f, 20.5f, 15.6f, 21.5f, 17.5f, 21.5f, 20.5f);
                    break;
                case "nhacungcap": // nhà máy
                    Duong(3, 21, 3, 10, 9, 14, 9, 10, 15, 14, 15, 6, 21, 6, 21, 21, 3, 21);
                    break;
                case "nhapkho": // khay + mũi tên xuống
                    Duong(4, 14.5f, 4, 19, 5.5f, 20.5f, 18.5f, 20.5f, 20, 19, 20, 14.5f);
                    Duong(12, 3.5f, 12, 15); Duong(7.5f, 10.5f, 12, 15, 16.5f, 10.5f);
                    break;
                case "banhang": // ví / cặp
                    Khung(3, 7.5f, 18, 12.5f, 2.5f);
                    Duong(8, 7.5f, 8, 5.5f, 9.5f, 4, 14.5f, 4, 16, 5.5f, 16, 7.5f);
                    Duong(3, 13, 21, 13);
                    Duong(11, 13, 13, 13);
                    break;
                case "donhang": // bảng ghi chú (clipboard)
                    Khung(5, 4.5f, 14, 17, 2.5f);
                    Khung(9, 2, 6, 4, 1.2f);
                    Duong(9, 11, 15, 11); Duong(9, 15, 15, 15);
                    break;
                case "doitra": // hai mũi tên ngược chiều
                    Duong(4, 8, 20, 8); Duong(16, 4, 20, 8, 16, 12);
                    Duong(20, 16, 4, 16); Duong(8, 12, 4, 16, 8, 20);
                    break;
                case "tonkho": // hộp
                    Duong(12, 2.5f, 20.5f, 7, 20.5f, 17, 12, 21.5f, 3.5f, 17, 3.5f, 7, 12, 2.5f);
                    Duong(3.5f, 7, 12, 11.5f, 20.5f, 7); Duong(12, 11.5f, 12, 21.5f);
                    break;
                case "baocao": // biểu đồ cột
                    Duong(3.5f, 3.5f, 3.5f, 20.5f, 20.5f, 20.5f);
                    Duong(8, 16, 8, 11); Duong(12.5f, 16, 12.5f, 7.5f); Duong(17, 16, 17, 13);
                    break;
                case "nguoidung": // một người
                    g.DrawEllipse(pen, R(8, 3.5f, 8, 8));
                    Bezier(4, 21, 4, 16.5f, 7.5f, 14.5f, 12, 14.5f);
                    Bezier(12, 14.5f, 16.5f, 14.5f, 20, 16.5f, 20, 21);
                    break;
                case "dangxuat": // thoát
                    Duong(9.5f, 21, 5, 21, 3, 19, 3, 5, 5, 3, 9.5f, 3);
                    Duong(10, 12, 21, 12); Duong(16, 7, 21, 12, 16, 17);
                    break;
            }
            g.SmoothingMode = cu;
        }
    }
}
