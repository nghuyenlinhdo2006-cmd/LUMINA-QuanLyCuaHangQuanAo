using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BaoCao
{
        // ---------- Biểu đồ cột doanh thu ----------
        public sealed class BieuDoCotBaoCao : Control
        {
            private List<DiemBieuDoDTO> _diem = new List<DiemBieuDoDTO>();
            private readonly ToolTip _tip = new ToolTip();
            private int _dangTro = -1;

            public BieuDoCotBaoCao()
            {
                DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White;
            }

            public void DatDuLieu(List<DiemBieuDoDTO> diem) { _diem = diem; Invalidate(); }

            private Rectangle VungVe()
            {
                float k = DeviceDpi / 96f;
                return new Rectangle(0, (int)(8 * k), Width, Height - (int)(8 * k) - (int)(30 * k));
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (_diem.Count == 0) return;
                int o = (int)(e.X / ((float)Width / _diem.Count));
                o = Math.Clamp(o, 0, _diem.Count - 1);
                if (o == _dangTro) return;
                _dangTro = o;
                _tip.SetToolTip(this, _diem[o].Nhan + ": " + _diem[o].GiaTri.ToString("N0", new CultureInfo("vi-VN")) + " ₫");
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float k = DeviceDpi / 96f;
                Rectangle v = VungVe();
                using var fontNho = new Font(GiaoDien.Font, 8.5f);
                using var cuMuted = new SolidBrush(GiaoDien.Muted);
                using var penDay = new Pen(Color.FromArgb(0xEE, 0xE2, 0xE6));
                int yDay = v.Bottom;
                g.DrawLine(penDay, 0, yDay, Width, yDay);

                if (_diem.Count == 0 || _diem.All(d => d.GiaTri <= 0))
                {
                    TextRenderer.DrawText(g, "Chưa có doanh thu trong kỳ này", fontNho, new Rectangle(0, v.Top, Width, v.Height), GiaoDien.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    decimal max = _diem.Max(d => d.GiaTri);
                    float slot = (float)Width / _diem.Count;
                    float rong = Math.Min(slot * 0.5f, 44 * k);
                    int iMax = _diem.FindIndex(d => d.GiaTri == max);
                    using var cuHong = new SolidBrush(GiaoDien.Hong);
                    using var cuDam = new SolidBrush(GiaoDien.Chu);
                    for (int i = 0; i < _diem.Count; i++)
                    {
                        float cao = (float)(_diem[i].GiaTri / max) * (v.Height - 6 * k);
                        if (_diem[i].GiaTri > 0 && cao < 3 * k) cao = 3 * k;
                        if (cao <= 0) continue;
                        var r = new RectangleF(slot * i + (slot - rong) / 2, yDay - cao, rong, cao);
                        g.FillRectangle(i == iMax ? cuDam : cuHong, r);
                    }
                }

                // Nhãn trục X: bỏ bớt khi quá dày
                if (_diem.Count > 0)
                {
                    float slot = (float)Width / _diem.Count;
                    int rongNhan = _diem.Max(d => TextRenderer.MeasureText(d.Nhan, fontNho).Width) + (int)(12 * k);
                    int buoc = Math.Max(1, (int)Math.Ceiling(rongNhan / slot));
                    for (int i = 0; i < _diem.Count; i += buoc)
                        TextRenderer.DrawText(g, _diem[i].Nhan, fontNho, new Rectangle((int)(slot * i), yDay + (int)(6 * k), (int)(slot * buoc), (int)(22 * k)),
                            GiaoDien.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
                }
            }
        }

        // ---------- Thanh đơn hàng theo trạng thái ----------
        public sealed class ThanhTrangThaiDon : Control
        {
            private int _xong, _cho, _huy;

            public ThanhTrangThaiDon()
            {
                DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White;
            }

            public void DatDuLieu(int xong, int cho, int huy) { _xong = xong; _cho = cho; _huy = huy; Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float k = DeviceDpi / 96f;
                var dong = new[]
                {
                    ("Hoàn tất", _xong, GiaoDien.Chu),
                    ("Chờ xác nhận", _cho, Color.FromArgb(0xD9, 0xA4, 0x41)),
                    ("Đã hủy", _huy, Color.FromArgb(0xD9, 0x5B, 0x78))
                };
                int tong = Math.Max(1, _xong + _cho + _huy);
                using var f = new Font(GiaoDien.Font, 9.5f);
                using var fd = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);
                int cot = (int)(118 * k), cotSo = (int)(46 * k), cao = (int)(10 * k);
                int buoc = Math.Max((int)(40 * k), Math.Min((int)(54 * k), Height / dong.Length));
                for (int i = 0; i < dong.Length; i++)
                {
                    int y = (int)(6 * k) + i * buoc, tam = y + buoc / 2;
                    TextRenderer.DrawText(g, dong[i].Item1, f, new Rectangle(0, tam - (int)(12 * k), cot, (int)(24 * k)), GiaoDien.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    var nen = new Rectangle(cot, tam - cao / 2, Width - cot - cotSo, cao);
                    if (nen.Width < 10) continue;
                    using (var p = Gfx.RoundRect(nen, cao / 2)) using (var b = new SolidBrush(Color.FromArgb(0xF8, 0xEE, 0xF1))) g.FillPath(b, p);
                    int w = dong[i].Item2 == 0 ? 0 : Math.Max(cao, (int)((long)nen.Width * dong[i].Item2 / tong));
                    if (w > 0)
                    {
                        using var p = Gfx.RoundRect(new Rectangle(nen.X, nen.Y, w, cao), cao / 2);
                        using var b = new SolidBrush(dong[i].Item3);
                        g.FillPath(b, p);
                    }
                    TextRenderer.DrawText(g, dong[i].Item2.ToString(), fd, new Rectangle(Width - cotSo, tam - (int)(12 * k), cotSo, (int)(24 * k)), GiaoDien.Text, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }
}
