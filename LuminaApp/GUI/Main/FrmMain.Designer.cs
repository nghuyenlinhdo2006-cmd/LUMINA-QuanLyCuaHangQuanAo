using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Main
{
    partial class FrmMain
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
            pnlNoiDung = new Panel();
            pnlTop = new Panel();
            lblDuongDan = new Label();
            lblNguoiDung = new Label();
            btnDoiMatKhau = new Button();
            pnlMenu = new Panel();
            flpMenu = new FlowLayoutPanel();
            lblNhomCuaHang = new Label();
            mnuTongQuan = new MucMenu();
            mnuSanPham = new MucMenu();
            mnuDanhMuc = new MucMenu();
            mnuKhachHang = new MucMenu();
            mnuNhaCungCap = new MucMenu();
            lblNhomGiaoDich = new Label();
            mnuNhapKho = new MucMenu();
            mnuBanHang = new MucMenu();
            mnuDonHang = new MucMenu();
            mnuDoiTra = new MucMenu();
            lblNhomVanHanh = new Label();
            mnuTonKho = new MucMenu();
            mnuBaoCao = new MucMenu();
            mnuNguoiDung = new MucMenu();
            pnlChan = new Panel();
            btnDangXuat = new MucMenu();
            pnlLogo = new Panel();
            lblLogoIcon = new Label();
            lblLogoTen = new Label();
            lblLogoMoTa = new Label();
            pnlTrangThai = new Panel();
            lblKetNoi = new Label();
            lblBanQuyen = new Label();
            pnlTop.SuspendLayout();
            pnlMenu.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlChan.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            SuspendLayout();
            //
            // pnlNoiDung
            //
            pnlNoiDung.BackColor = Color.FromArgb(253, 246, 248);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(224, 52);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(1056, 640);
            pnlNoiDung.TabIndex = 0;
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblDuongDan);
            pnlTop.Controls.Add(lblNguoiDung);
            pnlTop.Controls.Add(btnDoiMatKhau);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(224, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1056, 52);
            pnlTop.TabIndex = 1;
            //
            // lblDuongDan
            //
            lblDuongDan.AutoSize = true;
            lblDuongDan.Font = new Font("Segoe UI", 9.5F);
            lblDuongDan.ForeColor = Color.FromArgb(122, 122, 133);
            lblDuongDan.Location = new Point(24, 17);
            lblDuongDan.Name = "lblDuongDan";
            lblDuongDan.TabIndex = 0;
            lblDuongDan.Text = "Cửa hàng  /  Tổng quan";
            //
            // lblNguoiDung
            //
            lblNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNguoiDung.ForeColor = Color.FromArgb(43, 43, 51);
            lblNguoiDung.Location = new Point(800, 17);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.TabIndex = 1;
            lblNguoiDung.Text = "Người dùng";
            //
            // btnDoiMatKhau
            //
            btnDoiMatKhau.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDoiMatKhau.BackColor = Color.White;
            btnDoiMatKhau.Cursor = Cursors.Hand;
            btnDoiMatKhau.FlatAppearance.BorderColor = Color.FromArgb(243, 220, 227);
            btnDoiMatKhau.FlatStyle = FlatStyle.Flat;
            btnDoiMatKhau.Font = new Font("Segoe UI", 9F);
            btnDoiMatKhau.ForeColor = Color.FromArgb(122, 122, 133);
            btnDoiMatKhau.Location = new Point(922, 11);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(110, 30);
            btnDoiMatKhau.TabIndex = 2;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = false;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            //
            // pnlMenu
            //
            pnlMenu.BackColor = Color.White;
            pnlMenu.Controls.Add(flpMenu);
            pnlMenu.Controls.Add(pnlChan);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(224, 692);
            pnlMenu.TabIndex = 2;
            //
            // flpMenu
            //
            flpMenu.AutoScroll = true;
            flpMenu.BackColor = Color.White;
            flpMenu.Controls.Add(lblNhomCuaHang);
            flpMenu.Controls.Add(mnuTongQuan);
            flpMenu.Controls.Add(mnuSanPham);
            flpMenu.Controls.Add(mnuDanhMuc);
            flpMenu.Controls.Add(mnuKhachHang);
            flpMenu.Controls.Add(mnuNhaCungCap);
            flpMenu.Controls.Add(lblNhomGiaoDich);
            flpMenu.Controls.Add(mnuNhapKho);
            flpMenu.Controls.Add(mnuBanHang);
            flpMenu.Controls.Add(mnuDonHang);
            flpMenu.Controls.Add(mnuDoiTra);
            flpMenu.Controls.Add(lblNhomVanHanh);
            flpMenu.Controls.Add(mnuTonKho);
            flpMenu.Controls.Add(mnuBaoCao);
            flpMenu.Controls.Add(mnuNguoiDung);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 78);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(12, 4, 12, 0);
            flpMenu.Size = new Size(224, 556);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            //
            // lblNhomCuaHang
            //
            lblNhomCuaHang.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNhomCuaHang.ForeColor = Color.FromArgb(122, 122, 133);
            lblNhomCuaHang.Margin = new Padding(0, 10, 0, 2);
            lblNhomCuaHang.Name = "lblNhomCuaHang";
            lblNhomCuaHang.Padding = new Padding(4, 0, 0, 0);
            lblNhomCuaHang.Size = new Size(196, 28);
            lblNhomCuaHang.TabIndex = 0;
            lblNhomCuaHang.Text = "CỬA HÀNG";
            lblNhomCuaHang.TextAlign = ContentAlignment.BottomLeft;
            //
            // mnuTongQuan
            //
            mnuTongQuan.BieuTuongChu = "tongquan";
            mnuTongQuan.Margin = new Padding(0, 0, 0, 2);
            mnuTongQuan.Name = "mnuTongQuan";
            mnuTongQuan.TabIndex = 1;
            mnuTongQuan.Text = "Tổng quan";
            //
            // mnuSanPham
            //
            mnuSanPham.BieuTuongChu = "sanpham";
            mnuSanPham.Margin = new Padding(0, 0, 0, 2);
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.TabIndex = 2;
            mnuSanPham.Text = "Sản phẩm";
            //
            // mnuDanhMuc
            //
            mnuDanhMuc.BieuTuongChu = "danhmuc";
            mnuDanhMuc.Margin = new Padding(0, 0, 0, 2);
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.TabIndex = 21;
            mnuDanhMuc.Text = "Danh mục";
            //
            // mnuKhachHang
            //
            mnuKhachHang.BieuTuongChu = "khachhang";
            mnuKhachHang.Margin = new Padding(0, 0, 0, 2);
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.TabIndex = 3;
            mnuKhachHang.Text = "Khách hàng";
            //
            // mnuNhaCungCap
            //
            mnuNhaCungCap.BieuTuongChu = "nhacungcap";
            mnuNhaCungCap.Margin = new Padding(0, 0, 0, 2);
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.TabIndex = 4;
            mnuNhaCungCap.Text = "Nhà cung cấp";
            //
            // lblNhomGiaoDich
            //
            lblNhomGiaoDich.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNhomGiaoDich.ForeColor = Color.FromArgb(122, 122, 133);
            lblNhomGiaoDich.Margin = new Padding(0, 10, 0, 2);
            lblNhomGiaoDich.Name = "lblNhomGiaoDich";
            lblNhomGiaoDich.Padding = new Padding(4, 0, 0, 0);
            lblNhomGiaoDich.Size = new Size(196, 28);
            lblNhomGiaoDich.TabIndex = 5;
            lblNhomGiaoDich.Text = "GIAO DỊCH";
            lblNhomGiaoDich.TextAlign = ContentAlignment.BottomLeft;
            //
            // mnuNhapKho
            //
            mnuNhapKho.BieuTuongChu = "nhapkho";
            mnuNhapKho.Margin = new Padding(0, 0, 0, 2);
            mnuNhapKho.Name = "mnuNhapKho";
            mnuNhapKho.TabIndex = 6;
            mnuNhapKho.Text = "Nhập kho";
            //
            // mnuBanHang
            //
            mnuBanHang.BieuTuongChu = "banhang";
            mnuBanHang.Margin = new Padding(0, 0, 0, 2);
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.TabIndex = 7;
            mnuBanHang.Text = "Bán hàng";
            //
            // mnuDonHang
            //
            mnuDonHang.BieuTuongChu = "donhang";
            mnuDonHang.Margin = new Padding(0, 0, 0, 2);
            mnuDonHang.Name = "mnuDonHang";
            mnuDonHang.TabIndex = 20;
            mnuDonHang.Text = "Đơn hàng";
            //
            // mnuDoiTra
            //
            mnuDoiTra.BieuTuongChu = "doitra";
            mnuDoiTra.Margin = new Padding(0, 0, 0, 2);
            mnuDoiTra.Name = "mnuDoiTra";
            mnuDoiTra.TabIndex = 8;
            mnuDoiTra.Text = "Đổi hàng";
            //
            // lblNhomVanHanh
            //
            lblNhomVanHanh.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNhomVanHanh.ForeColor = Color.FromArgb(122, 122, 133);
            lblNhomVanHanh.Margin = new Padding(0, 10, 0, 2);
            lblNhomVanHanh.Name = "lblNhomVanHanh";
            lblNhomVanHanh.Padding = new Padding(4, 0, 0, 0);
            lblNhomVanHanh.Size = new Size(196, 28);
            lblNhomVanHanh.TabIndex = 9;
            lblNhomVanHanh.Text = "VẬN HÀNH";
            lblNhomVanHanh.TextAlign = ContentAlignment.BottomLeft;
            //
            // mnuTonKho
            //
            mnuTonKho.BieuTuongChu = "tonkho";
            mnuTonKho.Margin = new Padding(0, 0, 0, 2);
            mnuTonKho.Name = "mnuTonKho";
            mnuTonKho.TabIndex = 10;
            mnuTonKho.Text = "Tồn kho";
            //
            // mnuBaoCao
            //
            mnuBaoCao.BieuTuongChu = "baocao";
            mnuBaoCao.Margin = new Padding(0, 0, 0, 2);
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.TabIndex = 11;
            mnuBaoCao.Text = "Báo cáo / thống kê";
            //
            // mnuNguoiDung
            //
            mnuNguoiDung.BieuTuongChu = "nguoidung";
            mnuNguoiDung.Margin = new Padding(0, 0, 0, 2);
            mnuNguoiDung.Name = "mnuNguoiDung";
            mnuNguoiDung.TabIndex = 12;
            mnuNguoiDung.Text = "Quản lý người dùng";
            //
            // pnlChan
            //
            pnlChan.BackColor = Color.White;
            pnlChan.Controls.Add(btnDangXuat);
            pnlChan.Dock = DockStyle.Bottom;
            pnlChan.Location = new Point(0, 634);
            pnlChan.Name = "pnlChan";
            pnlChan.Size = new Size(224, 58);
            pnlChan.TabIndex = 1;
            //
            // btnDangXuat
            //
            btnDangXuat.BieuTuongChu = "dangxuat";
            btnDangXuat.Location = new Point(12, 10);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.TabIndex = 0;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Click += btnDangXuat_Click;
            //
            // pnlLogo
            //
            pnlLogo.BackColor = Color.White;
            pnlLogo.Controls.Add(lblLogoIcon);
            pnlLogo.Controls.Add(lblLogoTen);
            pnlLogo.Controls.Add(lblLogoMoTa);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(224, 78);
            pnlLogo.TabIndex = 2;
            //
            // lblLogoIcon
            //
            lblLogoIcon.BackColor = Color.FromArgb(168, 95, 119);
            lblLogoIcon.Font = new Font("Segoe UI Symbol", 13F);
            lblLogoIcon.ForeColor = Color.White;
            lblLogoIcon.Location = new Point(16, 18);
            lblLogoIcon.Name = "lblLogoIcon";
            lblLogoIcon.Size = new Size(38, 38);
            lblLogoIcon.TabIndex = 0;
            lblLogoIcon.Text = "✦";
            lblLogoIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblLogoTen
            //
            lblLogoTen.AutoSize = true;
            lblLogoTen.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblLogoTen.ForeColor = Color.FromArgb(43, 43, 51);
            lblLogoTen.Location = new Point(64, 16);
            lblLogoTen.Name = "lblLogoTen";
            lblLogoTen.TabIndex = 1;
            lblLogoTen.Text = "LUMINA";
            //
            // lblLogoMoTa
            //
            lblLogoMoTa.AutoSize = true;
            lblLogoMoTa.Font = new Font("Segoe UI", 8F);
            lblLogoMoTa.ForeColor = Color.FromArgb(122, 122, 133);
            lblLogoMoTa.Location = new Point(64, 38);
            lblLogoMoTa.Name = "lblLogoMoTa";
            lblLogoMoTa.TabIndex = 2;
            lblLogoMoTa.Text = "Quản lý cửa hàng thời trang";
            //
            // pnlTrangThai
            //
            pnlTrangThai.BackColor = Color.White;
            pnlTrangThai.Controls.Add(lblKetNoi);
            pnlTrangThai.Controls.Add(lblBanQuyen);
            pnlTrangThai.Dock = DockStyle.Bottom;
            pnlTrangThai.Location = new Point(0, 692);
            pnlTrangThai.Name = "pnlTrangThai";
            pnlTrangThai.Size = new Size(1280, 28);
            pnlTrangThai.TabIndex = 3;
            //
            // lblKetNoi
            //
            lblKetNoi.AutoSize = true;
            lblKetNoi.Font = new Font("Segoe UI", 8.5F);
            lblKetNoi.ForeColor = Color.FromArgb(122, 122, 133);
            lblKetNoi.Location = new Point(16, 6);
            lblKetNoi.Name = "lblKetNoi";
            lblKetNoi.TabIndex = 0;
            lblKetNoi.Text = "●  Đã kết nối  •  Cửa hàng Lumina";
            //
            // lblBanQuyen
            //
            lblBanQuyen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBanQuyen.AutoSize = true;
            lblBanQuyen.Font = new Font("Segoe UI", 8.5F);
            lblBanQuyen.ForeColor = Color.FromArgb(122, 122, 133);
            lblBanQuyen.Location = new Point(1148, 6);
            lblBanQuyen.Name = "lblBanQuyen";
            lblBanQuyen.TabIndex = 1;
            lblBanQuyen.Text = "LUMINA  /  Desktop";
            //
            // FrmMain
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 246, 248);
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlTop);
            Controls.Add(pnlMenu);
            Controls.Add(pnlTrangThai);
            MinimumSize = new Size(1100, 680);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lumina";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlMenu.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlChan.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlTrangThai.ResumeLayout(false);
            pnlTrangThai.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlNoiDung;
        private Panel pnlTop;
        private Label lblDuongDan;
        private Label lblNguoiDung;
        private Button btnDoiMatKhau;
        private Panel pnlMenu;
        private FlowLayoutPanel flpMenu;
        private Label lblNhomCuaHang;
        private MucMenu mnuTongQuan;
        private MucMenu mnuSanPham;
        private MucMenu mnuDanhMuc;
        private MucMenu mnuKhachHang;
        private MucMenu mnuNhaCungCap;
        private Label lblNhomGiaoDich;
        private MucMenu mnuNhapKho;
        private MucMenu mnuBanHang;
        private MucMenu mnuDoiTra;
        private MucMenu mnuDonHang;
        private Label lblNhomVanHanh;
        private MucMenu mnuTonKho;
        private MucMenu mnuBaoCao;
        private MucMenu mnuNguoiDung;
        private Panel pnlChan;
        private MucMenu btnDangXuat;
        private Panel pnlLogo;
        private Label lblLogoIcon;
        private Label lblLogoTen;
        private Label lblLogoMoTa;
        private Panel pnlTrangThai;
        private Label lblKetNoi;
        private Label lblBanQuyen;
    }
}
