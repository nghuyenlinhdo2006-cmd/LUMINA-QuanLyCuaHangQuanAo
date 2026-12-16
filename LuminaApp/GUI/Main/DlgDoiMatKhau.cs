using LuminaApp.BLL;
using LuminaApp.Common;

namespace LuminaApp.GUI.Main
{
    // Mọi vai trò đều đổi được mật khẩu của chính mình
    public class DlgDoiMatKhau : Form
    {
        private readonly NguoiDungService _service;
        private readonly TextBox txtCu = new TextBox { UseSystemPasswordChar = true, Width = 260 };
        private readonly TextBox txtMoi = new TextBox { UseSystemPasswordChar = true, Width = 260 };
        private readonly TextBox txtXacNhan = new TextBox { UseSystemPasswordChar = true, Width = 260 };

        public DlgDoiMatKhau(NguoiDungService service)
        {
            _service = service;
            Text = "Đổi mật khẩu";
            ClientSize = new Size(320, 290);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            Font = new Font(GiaoDien.Font, 10f);

            int y = 15;
            void Dong(string nhan, TextBox o)
            {
                Controls.Add(new Label { Text = nhan, Left = 30, Top = y, AutoSize = true });
                o.Left = 30; o.Top = y + 22; Controls.Add(o); y += 62;
            }
            Dong("Mật khẩu hiện tại", txtCu);
            Dong("Mật khẩu mới (≥ 6 ký tự)", txtMoi);
            Dong("Nhập lại mật khẩu mới", txtXacNhan);

            var luu = GiaoDien.TaoNut("Lưu", GiaoDien.Chu, 120); luu.Location = new Point(30, y + 5);
            var huy = GiaoDien.TaoNut("Hủy", GiaoDien.Muted, 120); huy.Location = new Point(170, y + 5);
            huy.DialogResult = DialogResult.Cancel;
            luu.Click += async (s, e) =>
            {
                try
                {
                    await _service.DoiMatKhauAsync(txtCu.Text, txtMoi.Text, txtXacNhan.Text);
                    GiaoDien.ThongBao("Đổi mật khẩu thành công.");
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { GiaoDien.Loi(ex); }
            };
            Controls.AddRange(new Control[] { luu, huy });
            AcceptButton = luu; CancelButton = huy;
        }
    }
}
