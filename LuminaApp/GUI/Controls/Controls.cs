using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace LuminaApp.GUI.Controls
{
    public static class Gfx
    {
        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // Panel bo góc có viền (khung ô nhập, logo)
    public class RoundedPanel : Panel
    {
        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius { get; set; } = 6;

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FillColor { get; set; } = Color.White;

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.FromArgb(0xF3, 0xDC, 0xE3);

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowBorder { get; set; } = true;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Gfx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (var fill = new SolidBrush(FillColor))
            {
                e.Graphics.FillPath(fill, path);
                if (ShowBorder)
                {
                    using (var pen = new Pen(BorderColor))
                        e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }

    // Nút bo góc, đổi màu khi rê chuột
    public class RoundedButton : Button
    {
        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius { get; set; } = 6;

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color NormalColor { get; set; } = Color.FromArgb(0xA8, 0x5F, 0x77);

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverColor { get; set; } = Color.FromArgb(0x94, 0x50, 0x68);

        [Category("Lumina"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.Empty;   // Empty = không viền
        private bool _hover;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            DoubleBuffered = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Gfx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (var b = new SolidBrush(_hover ? HoverColor : NormalColor))
            {
                e.Graphics.FillPath(b, path);
                if (BorderColor != Color.Empty) { using var pen = new Pen(BorderColor, 1.2f) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset }; e.Graphics.DrawPath(pen, path); }
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Enabled ? ForeColor : Color.FromArgb(0xB5, 0xB5, 0xBD),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
