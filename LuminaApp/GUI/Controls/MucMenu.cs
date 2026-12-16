using System.ComponentModel;
using System.Drawing.Drawing2D;
using LuminaApp.Common;

namespace LuminaApp.GUI.Controls
{
    // Mục menu bên trái: icon (font biểu tượng) + chữ (font chung của app), bo góc,
    // đổi màu khi rê chuột / đang chọn. Kéo thả được trong Designer.
    public class MucMenu : Button
    {
        private static readonly Color MauChon = Color.FromArgb(0xA8, 0x5F, 0x77);
        private static readonly Color MauHover = Color.FromArgb(0xFB, 0xEC, 0xF0);

        private bool _hover;

        // Ký tự icon hiển thị bên trái chữ
        [DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string BieuTuongChu { get; set; } = "";

        // Mục đang được mở (tô màu hồng đậm)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DangChon { get; set; }

        public MucMenu()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(0x2B, 0x2B, 0x33);
            Size = new Size(196, 38);
            Font = new Font(GiaoDien.Font, 10f);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color nen = DangChon ? MauChon : _hover ? MauHover : Color.White;
            using (var path = Gfx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 6))
            using (var b = new SolidBrush(nen))
                e.Graphics.FillPath(b, path);

            Color chu = DangChon ? Color.White : ForeColor;
            if (BieuTuongVe.CoIcon(BieuTuongChu))
                BieuTuongVe.Ve(e.Graphics, BieuTuongChu, new Rectangle(14, (Height - 20) / 2, 20, 20), DangChon ? Color.White : MauChon);
            else
                using (var fIcon = new Font("Segoe UI Symbol", 10.5f))
                    TextRenderer.DrawText(e.Graphics, BieuTuongChu, fIcon, new Rectangle(10, 0, 28, Height), chu,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(46, 0, Width - 46, Height), chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
