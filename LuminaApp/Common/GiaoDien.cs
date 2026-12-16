namespace LuminaApp.Common
{
    // Màu sắc / kiểu dáng dùng chung cho các màn hình nội dung (cùng bảng màu với FrmLogin/FrmMain)
    public static class GiaoDien
    {
        public static readonly Color Hong = Color.FromArgb(0xFA, 0xDC, 0xE5);
        public static readonly Color Chu = Color.FromArgb(0xA8, 0x5F, 0x77);
        public static readonly Color ChuDam = Color.FromArgb(0x94, 0x50, 0x68);
        public static readonly Color Text = Color.FromArgb(0x2B, 0x2B, 0x33);
        public static readonly Color Muted = Color.FromArgb(0x7A, 0x7A, 0x85);
        public static readonly Color Vien = Color.FromArgb(0xF3, 0xDC, 0xE3);
        public static readonly Color VienNut = Color.FromArgb(0xE2, 0xBF, 0xCC);   // viền nút phụ (đậm hơn Vien để thấy rõ)
        public static readonly Color Nen = Color.FromArgb(0xFD, 0xF6, 0xF8);
        public static readonly Color Xanh = Color.FromArgb(0x3C, 0x8C, 0x5A);
        public static readonly Color Do = Color.FromArgb(0xC8, 0x37, 0x37);
        // Font chữ của toàn app: dùng Inter nếu máy đã cài, nếu chưa thì dùng Segoe UI.
        public static readonly string Font = ChonFont();

        private static string ChonFont()
        {
            try
            {
                using var ds = new System.Drawing.Text.InstalledFontCollection();
                if (ds.Families.Any(f => f.Name == "Inter")) return "Inter";
            }
            catch { }
            return "Segoe UI";
        }

        // Đổi các control đã đặt font "Segoe UI" (trong Designer) sang font chung của app
        public static void ApDungFont(Control goc)
        {
            if (goc.Font.FontFamily.Name == "Segoe UI" && Font != "Segoe UI")
                goc.Font = new Font(Font, goc.Font.Size, goc.Font.Style);
            foreach (Control con in goc.Controls) ApDungFont(con);
        }

        public static Button TaoNut(string text, Color mau, int rong = 110)
        {
            var b = new Button
            {
                Text = text, BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Size = new Size(rong, 34), Cursor = Cursors.Hand, Font = new Font(Font, 9.5f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static void TaoKieuLuoi(DataGridView g)
        {
            g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None; g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; g.EnableHeadersVisualStyles = false;
            g.GridColor = Vien; g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersDefaultCellStyle.BackColor = Hong;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;   // tiêu đề cột không xuống dòng
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Hong;   // không đổi màu xanh khi ô thuộc cột được chọn
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(Font, 9.5f, FontStyle.Bold);
            g.ColumnHeadersHeight = 36; g.RowTemplate.Height = 30;
            g.DefaultCellStyle.Font = new Font(Font, 9.5f);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xF6, 0xE3, 0xEA);
            g.DefaultCellStyle.SelectionForeColor = Text;
        }

        public static void Loi(Exception ex)
        {
            var icon = ex is InvalidOperationException || ex is UnauthorizedAccessException
                ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Lumina", MessageBoxButtons.OK, icon);
        }

        public static void ThongBao(string s) =>
            MessageBox.Show(s, "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
