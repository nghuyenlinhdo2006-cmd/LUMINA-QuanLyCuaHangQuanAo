namespace LuminaApp.GUI.LOGIN
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblLogo = new Label();
            lblLogoText = new Label();
            pnlTagline = new Panel();
            lblSlogan = new Label();
            lblTieuDe = new Label();
            lblMoTa = new Label();
            lblFooter = new Label();
            pnlRight = new Panel();
            pnlForm = new Panel();
            lblDangNhap = new Label();
            lblHuongDan = new Label();
            lblTenDN = new Label();
            txtUser = new TextBox();
            lblMatKhau = new Label();
            txtPass = new TextBox();
            btnShow = new Button();
            btnLogin = new Button();
            lblLienHe = new Label();
            pnlLeft.SuspendLayout();
            pnlTagline.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlForm.SuspendLayout();
            SuspendLayout();
            //
            // pnlLeft
            //
            pnlLeft.BackColor = Color.FromArgb(250, 220, 229);
            pnlLeft.Controls.Add(lblLogo);
            pnlLeft.Controls.Add(lblLogoText);
            pnlLeft.Controls.Add(pnlTagline);
            pnlLeft.Controls.Add(lblFooter);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(640, 720);
            pnlLeft.TabIndex = 1;
            //
            // lblLogo
            //
            lblLogo.BackColor = Color.FromArgb(168, 95, 119);
            lblLogo.Font = new Font("Segoe UI", 12F);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(64, 56);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(38, 38);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "✦";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblLogoText
            //
            lblLogoText.AutoSize = true;
            lblLogoText.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLogoText.ForeColor = Color.FromArgb(43, 43, 51);
            lblLogoText.Location = new Point(114, 65);
            lblLogoText.Name = "lblLogoText";
            lblLogoText.TabIndex = 1;
            lblLogoText.Text = "LUMINA";
            //
            // pnlTagline
            //
            pnlTagline.Controls.Add(lblSlogan);
            pnlTagline.Controls.Add(lblTieuDe);
            pnlTagline.Controls.Add(lblMoTa);
            pnlTagline.Location = new Point(64, 260);
            pnlTagline.Name = "pnlTagline";
            pnlTagline.Size = new Size(500, 150);
            pnlTagline.TabIndex = 2;
            //
            // lblSlogan
            //
            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSlogan.ForeColor = Color.FromArgb(168, 64, 94);
            lblSlogan.Location = new Point(0, 0);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.TabIndex = 0;
            lblSlogan.Text = "QUẢN LÝ CỬA HÀNG THỜI TRANG";
            //
            // lblTieuDe
            //
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F);
            lblTieuDe.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDe.Location = new Point(0, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Quản lý cửa hàng\r\ntừ một nơi";
            //
            // lblMoTa
            //
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(122, 122, 133);
            lblMoTa.Location = new Point(0, 108);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.TabIndex = 2;
            lblMoTa.Text = "Bán hàng, nhập kho và theo dõi tồn kho tại chi nhánh.";
            //
            // lblFooter
            //
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFooter.ForeColor = Color.FromArgb(168, 64, 94);
            lblFooter.Location = new Point(64, 668);
            lblFooter.Name = "lblFooter";
            lblFooter.TabIndex = 3;
            lblFooter.Text = "LUMINA  /  DESKTOP";
            //
            // pnlRight
            //
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(pnlForm);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(640, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(640, 720);
            pnlRight.TabIndex = 0;
            //
            // pnlForm
            //
            pnlForm.Controls.Add(lblDangNhap);
            pnlForm.Controls.Add(lblHuongDan);
            pnlForm.Controls.Add(lblTenDN);
            pnlForm.Controls.Add(txtUser);
            pnlForm.Controls.Add(lblMatKhau);
            pnlForm.Controls.Add(txtPass);
            pnlForm.Controls.Add(btnShow);
            pnlForm.Controls.Add(btnLogin);
            pnlForm.Controls.Add(lblLienHe);
            pnlForm.Location = new Point(130, 200);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(380, 310);
            pnlForm.TabIndex = 0;
            //
            // lblDangNhap
            //
            lblDangNhap.AutoSize = true;
            lblDangNhap.Font = new Font("Segoe UI", 16F);
            lblDangNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblDangNhap.Location = new Point(0, 0);
            lblDangNhap.Name = "lblDangNhap";
            lblDangNhap.TabIndex = 0;
            lblDangNhap.Text = "Đăng nhập";
            //
            // lblHuongDan
            //
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 9.5F);
            lblHuongDan.ForeColor = Color.FromArgb(122, 122, 133);
            lblHuongDan.Location = new Point(0, 40);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = "Nhập thông tin tài khoản để vào cửa hàng.";
            //
            // lblTenDN
            //
            lblTenDN.AutoSize = true;
            lblTenDN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenDN.ForeColor = Color.FromArgb(43, 43, 51);
            lblTenDN.Location = new Point(0, 80);
            lblTenDN.Name = "lblTenDN";
            lblTenDN.TabIndex = 2;
            lblTenDN.Text = "Tên đăng nhập";
            //
            // txtUser
            //
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(0, 102);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Nhập tên đăng nhập";
            txtUser.Size = new Size(380, 30);
            txtUser.TabIndex = 0;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(43, 43, 51);
            lblMatKhau.Location = new Point(0, 152);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.TabIndex = 4;
            lblMatKhau.Text = "Mật khẩu";
            //
            // txtPass
            //
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(0, 174);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Nhập mật khẩu";
            txtPass.Size = new Size(340, 30);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;
            //
            // btnShow
            //
            btnShow.BackColor = Color.White;
            btnShow.Cursor = Cursors.Hand;
            btnShow.FlatAppearance.BorderColor = Color.FromArgb(243, 220, 227);
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Font = new Font("Segoe UI", 9.5F);
            btnShow.Location = new Point(340, 174);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(40, 30);
            btnShow.TabIndex = 2;
            btnShow.TabStop = false;
            btnShow.Text = "";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            btnShow.Paint += btnShow_Paint;
            //
            // btnLogin
            //
            btnLogin.BackColor = Color.FromArgb(168, 95, 119);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(0, 232);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(380, 40);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            //
            // lblLienHe
            //
            lblLienHe.AutoSize = true;
            lblLienHe.Font = new Font("Segoe UI", 8.5F);
            lblLienHe.ForeColor = Color.FromArgb(122, 122, 133);
            lblLienHe.Location = new Point(0, 288);
            lblLienHe.Name = "lblLienHe";
            lblLienHe.TabIndex = 8;
            lblLienHe.Text = "Liên hệ quản trị viên nếu bạn không thể đăng nhập.";
            //
            // FrmLogin
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lumina - Đăng nhập";
            Load += FrmLogin_Load;
            Resize += FrmLogin_Resize;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlTagline.ResumeLayout(false);
            pnlTagline.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Panel pnlRight;
        private Panel pnlTagline;
        private Panel pnlForm;
        private Label lblLogo;
        private Label lblLogoText;
        private Label lblSlogan;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Label lblFooter;
        private Label lblDangNhap;
        private Label lblHuongDan;
        private Label lblTenDN;
        private Label lblMatKhau;
        private Label lblLienHe;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnShow;
        private Button btnLogin;
    }
}
