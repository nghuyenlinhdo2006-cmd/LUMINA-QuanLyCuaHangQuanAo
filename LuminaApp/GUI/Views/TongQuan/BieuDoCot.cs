using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TongQuan
{
    // Biểu đồ cột doanh thu tự vẽ (public để Visual Studio Designer nạp được).
    public class BieuDoCot : Control
    {
        private List<DiemBieuDoDTO> _diem = new List<DiemBieuDoDTO>();
        private int _dangChon = -1;
        private readonly ToolTip _tip = new ToolTip();
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private static readonly Color HongNhat = Color.FromArgb(0xF8, 0xD7, 0xE1);

        public BieuDoCot()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void DatDuLieu(List<DiemBieuDoDTO> diem)
        {
            _diem = diem;
            Invalidate();
        }

        private const int LeTrai = 40, LeDuoi = 28, LeTren = 8, LePhai = 8;

        private static decimal BuocChia(decimal maxTrieu)
        {
            decimal[] buoc = { 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000 };
            foreach (decimal b in buoc) if (maxTrieu / b <= 4) return b;
            return 10000;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            decimal max = _diem.Count == 0 ? 0 : _diem.Max(x => x.GiaTri) / 1_000_000m;
            decimal buoc = max <= 0 ? 10 : BuocChia(max);
            decimal tran = max <= 0 ? 30 : Math.Ceiling(max / buoc) * buoc;
            if (max <= 0) buoc = 10;

            int rong = Width - LeTrai - LePhai, cao = Height - LeTren - LeDuoi;
            if (rong <= 0 || cao <= 0) return;

            using var penLuoi = new Pen(Color.FromArgb(0xEE, 0xE2, 0xE6));
            using var fontNho = new Font(GiaoDien.Font, 8.5f);
            using var cuMuted = new SolidBrush(GiaoDien.Muted);

            for (decimal v = 0; v <= tran; v += buoc)
            {
                float y = LeTren + cao - (float)(v / tran) * cao;
                g.DrawLine(penLuoi, LeTrai, y, LeTrai + rong, y);
                string nhan = v.ToString("0");
                SizeF kt = g.MeasureString(nhan, fontNho);
                g.DrawString(nhan, fontNho, cuMuted, LeTrai - kt.Width - 6, y - kt.Height / 2);
            }

            if (_diem.Count == 0) return;

            float o = (float)rong / _diem.Count;
            float rongCot = Math.Min(o * 0.6f, 46f);
            int cotMax = 0;
            for (int i = 1; i < _diem.Count; i++) if (_diem[i].GiaTri > _diem[cotMax].GiaTri) cotMax = i;
            // Bước nhãn theo độ rộng chữ thật: nhãn nào rộng hơn ô thì bỏ cách để không đè nhau
            float rongNhan = 0;
            foreach (var d in _diem) rongNhan = Math.Max(rongNhan, g.MeasureString(d.Nhan, fontNho).Width);
            int buocNhan = Math.Max(1, (int)Math.Ceiling((rongNhan + 10) / o));

            for (int i = 0; i < _diem.Count; i++)
            {
                float x = LeTrai + i * o + (o - rongCot) / 2;
                float h = (float)((_diem[i].GiaTri / 1_000_000m) / tran) * cao;
                if (_diem[i].GiaTri > 0 && h < 3) h = 3;
                if (h > 0)
                {
                    var r = new RectangleF(x, LeTren + cao - h, rongCot, h);
                    bool noiBat = _diem[i].GiaTri > 0 && i == cotMax;
                    using var b = new SolidBrush(noiBat ? GiaoDien.Chu : (i == _dangChon ? Color.FromArgb(0xF1, 0xBC, 0xCC) : HongNhat));
                    using var path = HinhCotTronDinh(r, 4);
                    g.FillPath(b, path);
                }
                if (i % buocNhan == 0)
                {
                    SizeF kt = g.MeasureString(_diem[i].Nhan, fontNho);
                    g.DrawString(_diem[i].Nhan, fontNho, cuMuted, x + rongCot / 2 - kt.Width / 2, LeTren + cao + 6);
                }
            }

            if (_diem.All(d => d.GiaTri == 0))
            {
                const string s = "Chưa có doanh thu trong kỳ này";
                SizeF kt = g.MeasureString(s, fontNho);
                g.DrawString(s, fontNho, cuMuted, LeTrai + (rong - kt.Width) / 2, LeTren + cao / 2 - kt.Height / 2);
            }
        }

        private static GraphicsPath HinhCotTronDinh(RectangleF r, float bk)
        {
            var p = new GraphicsPath();
            bk = Math.Min(bk, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, bk * 2, bk * 2, 180, 90);
            p.AddArc(r.Right - bk * 2, r.Y, bk * 2, bk * 2, 270, 90);
            p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            p.CloseFigure();
            return p;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int rong = Width - LeTrai - LePhai;
            int idx = -1;
            if (_diem.Count > 0 && e.X >= LeTrai && e.X < LeTrai + rong)
                idx = (int)((e.X - LeTrai) / ((float)rong / _diem.Count));
            if (idx == _dangChon) return;
            _dangChon = idx;
            if (idx >= 0 && idx < _diem.Count)
                _tip.SetToolTip(this, _diem[idx].Nhan + ": " + _diem[idx].GiaTri.ToString("N0", Vi) + " ₫");
            else
                _tip.SetToolTip(this, "");
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _dangChon = -1;
            Invalidate();
        }
    }
}
