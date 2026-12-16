using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.NguoiDung
{
    partial class UcNguoiDung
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpGoc = new TableLayoutPanel();
            pnlDau = new Panel();
            lblQuanLyNguoiDung = new Label();
            lblQuanLyTaiKhoanVaiTroVa = new Label();
            cardTim = new RoundedPanel();
            pnlTim = new RoundedPanel();
            lblKinhLup = new Label();
            txtTim = new TextBox();
            pnlLocVaiTro = new RoundedPanel();
            cboLocVaiTro = new ComboBox();
            pnlLocTrangThai = new RoundedPanel();
            cboLocTrangThai = new ComboBox();
            btnTimKiem = new RoundedButton();
            tlpThan = new TableLayoutPanel();
            cardDanhSach = new RoundedPanel();
            lblDanhSachTaiKhoan = new Label();
            grid = new DataGridView();
            pnlChan = new Panel();
            lblDemTaiKhoan = new Label();
            cardForm = new RoundedPanel();
            lblThongTinTaiKhoan = new Label();
            lblHoVaTen = new Label();
            pnlHoTen = new RoundedPanel();
            txtHoTen = new TextBox();
            lblTenDangNhap = new Label();
            boTenDangNhap = new RoundedPanel();
            txtTenDangNhap = new TextBox();
            lblVaiTro = new Label();
            pnlVaiTro = new RoundedPanel();
            cboVaiTro = new ComboBox();
            lblTrangThai = new Label();
            pnlTrangThai = new RoundedPanel();
            cboTrangThai = new ComboBox();
            lblMatKhau = new Label();
            boMatKhau = new RoundedPanel();
            txtMatKhau = new TextBox();
            lnkDatLai = new LinkLabel();
            lnkXoa = new LinkLabel();
            flpNut = new FlowLayoutPanel();
            btnThem = new RoundedButton();
            btnCapNhat = new RoundedButton();
            btnNgung = new RoundedButton();
            colHoTen = new DataGridViewTextBoxColumn();
            colTenDangNhap = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardTim.SuspendLayout();
            pnlTim.SuspendLayout();
            pnlLocVaiTro.SuspendLayout();
            pnlLocTrangThai.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDanhSach.SuspendLayout();
            pnlChan.SuspendLayout();
            cardForm.SuspendLayout();
            pnlHoTen.SuspendLayout();
            boTenDangNhap.SuspendLayout();
            pnlVaiTro.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            boMatKhau.SuspendLayout();
            flpNut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 3;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(cardTim, 0, 1);
            tlpGoc.Controls.Add(tlpThan, 0, 2);
            tlpGoc.MinimumSize = new Size(1000, 672);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblQuanLyNguoiDung);
            pnlDau.Controls.Add(lblQuanLyTaiKhoanVaiTroVa);
            pnlDau.Name = "pnlDau";
            // 
            // lblQuanLyNguoiDung
            // 
            lblQuanLyNguoiDung.AutoSize = true;
            lblQuanLyNguoiDung.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyNguoiDung.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLyNguoiDung.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLyNguoiDung.Name = "lblQuanLyNguoiDung";
            lblQuanLyNguoiDung.Location = new Point(0, 0);
            lblQuanLyNguoiDung.Text = "Quản lý người dùng";
            // 
            // lblQuanLyTaiKhoanVaiTroVa
            // 
            lblQuanLyTaiKhoanVaiTroVa.AutoSize = true;
            lblQuanLyTaiKhoanVaiTroVa.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyTaiKhoanVaiTroVa.Font = new Font("Segoe UI", 10F);
            lblQuanLyTaiKhoanVaiTroVa.ForeColor = Color.FromArgb(122, 122, 133);
            lblQuanLyTaiKhoanVaiTroVa.Name = "lblQuanLyTaiKhoanVaiTroVa";
            lblQuanLyTaiKhoanVaiTroVa.Location = new Point(0, 38);
            lblQuanLyTaiKhoanVaiTroVa.Text = "";
            // 
            // cardTim
            // 
            cardTim.BackColor = Color.FromArgb(253, 246, 248);
            cardTim.Radius = 8;
            cardTim.Dock = DockStyle.Fill;
            cardTim.Controls.Add(pnlTim);
            cardTim.Controls.Add(pnlLocVaiTro);
            cardTim.Controls.Add(pnlLocTrangThai);
            cardTim.Controls.Add(btnTimKiem);
            cardTim.Margin = new Padding(0, 0, 0, 10);
            cardTim.Name = "cardTim";
            // 
            // pnlTim
            // 
            pnlTim.BackColor = Color.White;
            pnlTim.BorderColor = Color.FromArgb(168, 95, 119);
            pnlTim.Controls.Add(lblKinhLup);
            pnlTim.Controls.Add(txtTim);
            pnlTim.Name = "pnlTim";
            pnlTim.Location = new Point(12, 10);
            pnlTim.Size = new Size(330, 36);
            // 
            // lblKinhLup
            // 
            lblKinhLup.AutoSize = true;
            lblKinhLup.BackColor = Color.White;
            lblKinhLup.Font = new Font("Segoe UI Symbol", 11F);
            lblKinhLup.ForeColor = Color.FromArgb(122, 122, 133);
            lblKinhLup.Name = "lblKinhLup";
            lblKinhLup.Location = new Point(8, 5);
            lblKinhLup.Text = "⌕";
            // 
            // txtTim
            // 
            txtTim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTim.BackColor = Color.White;
            txtTim.BorderStyle = BorderStyle.None;
            txtTim.PlaceholderText = "Nhập họ tên hoặc tên đăng nhập...";
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Name = "txtTim";
            txtTim.Location = new Point(42, 9);
            txtTim.Size = new Size(278, 18);
            // 
            // pnlLocVaiTro
            // 
            pnlLocVaiTro.BackColor = Color.White;
            pnlLocVaiTro.Controls.Add(cboLocVaiTro);
            pnlLocVaiTro.Name = "pnlLocVaiTro";
            pnlLocVaiTro.Location = new Point(352, 10);
            pnlLocVaiTro.Size = new Size(190, 36);
            // 
            // cboLocVaiTro
            // 
            cboLocVaiTro.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLocVaiTro.BackColor = Color.White;
            cboLocVaiTro.Items.AddRange(new object[] { "Mọi vai trò", "Admin", "Nhân viên kho", "Nhân viên bán hàng", "Kế toán" });
            cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocVaiTro.Font = new Font("Segoe UI", 10F);
            cboLocVaiTro.Name = "cboLocVaiTro";
            cboLocVaiTro.Location = new Point(5, 6);
            cboLocVaiTro.Size = new Size(142, 25);
            cboLocVaiTro.Text = "Mọi vai trò";
            // 
            // pnlLocTrangThai
            // 
            pnlLocTrangThai.BackColor = Color.White;
            pnlLocTrangThai.Controls.Add(cboLocTrangThai);
            pnlLocTrangThai.Name = "pnlLocTrangThai";
            pnlLocTrangThai.Location = new Point(552, 10);
            pnlLocTrangThai.Size = new Size(170, 36);
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLocTrangThai.BackColor = Color.White;
            cboLocTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Đang hoạt động", "Ngừng hoạt động" });
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 10F);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Location = new Point(5, 6);
            cboLocTrangThai.Size = new Size(126, 25);
            cboLocTrangThai.Text = "Mọi trạng thái";
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(253, 246, 248);
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Location = new Point(732, 10);
            btnTimKiem.Size = new Size(108, 36);
            btnTimKiem.Text = "Tìm kiếm";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.FromArgb(253, 246, 248);
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.ColumnCount = 2;
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520F));
            tlpThan.RowCount = 1;
            tlpThan.Controls.Add(cardDanhSach, 0, 0);
            tlpThan.Controls.Add(cardForm, 1, 0);
            tlpThan.Name = "tlpThan";
            // 
            // cardDanhSach
            // 
            cardDanhSach.BackColor = Color.FromArgb(253, 246, 248);
            cardDanhSach.Radius = 8;
            cardDanhSach.Dock = DockStyle.Fill;
            cardDanhSach.Controls.Add(lblDanhSachTaiKhoan);
            cardDanhSach.Controls.Add(grid);
            cardDanhSach.Controls.Add(pnlChan);
            cardDanhSach.Margin = new Padding(0, 0, 11, 0);
            cardDanhSach.Name = "cardDanhSach";
            cardDanhSach.Padding = new Padding(13, 43, 13, 0);
            // 
            // lblDanhSachTaiKhoan
            // 
            lblDanhSachTaiKhoan.AutoSize = true;
            lblDanhSachTaiKhoan.BackColor = Color.White;
            lblDanhSachTaiKhoan.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDanhSachTaiKhoan.ForeColor = Color.FromArgb(43, 43, 51);
            lblDanhSachTaiKhoan.Name = "lblDanhSachTaiKhoan";
            lblDanhSachTaiKhoan.Location = new Point(13, 13);
            lblDanhSachTaiKhoan.Text = "Danh sách tài khoản";
            // 
            // grid
            // 
            grid.BackColor = Color.FromArgb(253, 246, 248);
            grid.Columns.AddRange(new DataGridViewColumn[] { colHoTen, colTenDangNhap, colVaiTro, colTrangThai });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // pnlChan
            // 
            pnlChan.BackColor = Color.White;
            pnlChan.Dock = DockStyle.Bottom;
            pnlChan.Height = 44;
            pnlChan.Controls.Add(lblDemTaiKhoan);
            pnlChan.Name = "pnlChan";
            // 
            // lblDemTaiKhoan
            // 
            lblDemTaiKhoan.AutoSize = true;
            lblDemTaiKhoan.BackColor = Color.White;
            lblDemTaiKhoan.Font = new Font("Segoe UI", 9F);
            lblDemTaiKhoan.ForeColor = Color.FromArgb(122, 122, 133);
            lblDemTaiKhoan.Name = "lblDemTaiKhoan";
            lblDemTaiKhoan.Location = new Point(13, 11);
            lblDemTaiKhoan.Text = "5 tài khoản";
            // 
            // cardForm
            // 
            cardForm.BackColor = Color.FromArgb(253, 246, 248);
            cardForm.Radius = 8;
            cardForm.Dock = DockStyle.Fill;
            cardForm.Controls.Add(lblThongTinTaiKhoan);
            cardForm.Controls.Add(lblHoVaTen);
            cardForm.Controls.Add(pnlHoTen);
            cardForm.Controls.Add(lblTenDangNhap);
            cardForm.Controls.Add(boTenDangNhap);
            cardForm.Controls.Add(lblVaiTro);
            cardForm.Controls.Add(pnlVaiTro);
            cardForm.Controls.Add(lblTrangThai);
            cardForm.Controls.Add(pnlTrangThai);
            cardForm.Controls.Add(lblMatKhau);
            cardForm.Controls.Add(boMatKhau);
            cardForm.Controls.Add(lnkDatLai);
            cardForm.Controls.Add(lnkXoa);
            cardForm.Controls.Add(flpNut);
            cardForm.Margin = new Padding(0, 0, 0, 0);
            cardForm.Name = "cardForm";
            // 
            // lblThongTinTaiKhoan
            // 
            lblThongTinTaiKhoan.AutoSize = true;
            lblThongTinTaiKhoan.BackColor = Color.White;
            lblThongTinTaiKhoan.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblThongTinTaiKhoan.ForeColor = Color.FromArgb(43, 43, 51);
            lblThongTinTaiKhoan.Name = "lblThongTinTaiKhoan";
            lblThongTinTaiKhoan.Location = new Point(13, 13);
            lblThongTinTaiKhoan.Text = "Thông tin tài khoản";
            // 
            // lblHoVaTen
            // 
            lblHoVaTen.AutoSize = true;
            lblHoVaTen.BackColor = Color.White;
            lblHoVaTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoVaTen.ForeColor = Color.FromArgb(43, 43, 51);
            lblHoVaTen.Name = "lblHoVaTen";
            lblHoVaTen.Location = new Point(16, 52);
            lblHoVaTen.Text = "Họ và tên *";
            // 
            // pnlHoTen
            // 
            pnlHoTen.BackColor = Color.White;
            pnlHoTen.Controls.Add(txtHoTen);
            pnlHoTen.Name = "pnlHoTen";
            pnlHoTen.Location = new Point(16, 74);
            pnlHoTen.Size = new Size(488, 36);
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.BackColor = Color.White;
            txtHoTen.BorderStyle = BorderStyle.None;
            txtHoTen.PlaceholderText = "Nhập họ và tên";
            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Location = new Point(8, 9);
            txtHoTen.Size = new Size(472, 18);
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.BackColor = Color.White;
            lblTenDangNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenDangNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Location = new Point(16, 116);
            lblTenDangNhap.Text = "Tên đăng nhập *";
            // 
            // boTenDangNhap
            // 
            boTenDangNhap.BackColor = Color.White;
            boTenDangNhap.Controls.Add(txtTenDangNhap);
            boTenDangNhap.Name = "boTenDangNhap";
            boTenDangNhap.Location = new Point(16, 138);
            boTenDangNhap.Size = new Size(488, 36);
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenDangNhap.BackColor = Color.White;
            txtTenDangNhap.BorderStyle = BorderStyle.None;
            txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập";
            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Location = new Point(8, 9);
            txtTenDangNhap.Size = new Size(472, 18);
            // 
            // lblVaiTro
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.BackColor = Color.White;
            lblVaiTro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVaiTro.ForeColor = Color.FromArgb(43, 43, 51);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Location = new Point(16, 180);
            lblVaiTro.Text = "Vai trò";
            // 
            // pnlVaiTro
            // 
            pnlVaiTro.BackColor = Color.White;
            pnlVaiTro.Controls.Add(cboVaiTro);
            pnlVaiTro.Name = "pnlVaiTro";
            pnlVaiTro.Location = new Point(16, 202);
            pnlVaiTro.Size = new Size(488, 36);
            // 
            // cboVaiTro
            // 
            cboVaiTro.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboVaiTro.BackColor = Color.White;
            cboVaiTro.Items.AddRange(new object[] { "Admin", "Nhân viên kho", "Nhân viên bán hàng", "Kế toán" });
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Font = new Font("Segoe UI", 10F);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Location = new Point(5, 6);
            cboVaiTro.Size = new Size(478, 25);
            cboVaiTro.Text = "Admin";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.BackColor = Color.White;
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(43, 43, 51);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Location = new Point(16, 244);
            lblTrangThai.Text = "Trạng thái";
            // 
            // pnlTrangThai
            // 
            pnlTrangThai.BackColor = Color.White;
            pnlTrangThai.Controls.Add(cboTrangThai);
            pnlTrangThai.Name = "pnlTrangThai";
            pnlTrangThai.Location = new Point(16, 266);
            pnlTrangThai.Size = new Size(488, 36);
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.BackColor = Color.White;
            cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng hoạt động" });
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Location = new Point(5, 6);
            cboTrangThai.Size = new Size(478, 25);
            cboTrangThai.Text = "Đang hoạt động";
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.BackColor = Color.White;
            lblMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(43, 43, 51);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Location = new Point(16, 308);
            lblMatKhau.Text = "Mật khẩu *";
            // 
            // boMatKhau
            // 
            boMatKhau.BackColor = Color.White;
            boMatKhau.Controls.Add(txtMatKhau);
            boMatKhau.Name = "boMatKhau";
            boMatKhau.Location = new Point(16, 330);
            boMatKhau.Size = new Size(488, 36);
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMatKhau.BackColor = Color.White;
            txtMatKhau.BorderStyle = BorderStyle.None;
            txtMatKhau.PlaceholderText = "Từ 6 ký tự";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Location = new Point(8, 9);
            txtMatKhau.Size = new Size(472, 18);
            // 
            // lnkDatLai
            // 
            lnkDatLai.AutoSize = true;
            lnkDatLai.BackColor = Color.White;
            lnkDatLai.LinkColor = Color.FromArgb(168, 95, 119);
            lnkDatLai.ActiveLinkColor = Color.FromArgb(148, 80, 104);
            lnkDatLai.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkDatLai.Font = new Font("Segoe UI", 9F);
            lnkDatLai.Name = "lnkDatLai";
            lnkDatLai.Location = new Point(16, 316);
            lnkDatLai.Text = "Đặt lại mật khẩu";
            // 
            // lnkXoa
            // 
            lnkXoa.AutoSize = true;
            lnkXoa.BackColor = Color.White;
            lnkXoa.LinkColor = Color.FromArgb(200, 55, 55);
            lnkXoa.ActiveLinkColor = Color.FromArgb(148, 80, 104);
            lnkXoa.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkXoa.Font = new Font("Segoe UI", 9F);
            lnkXoa.Name = "lnkXoa";
            lnkXoa.Location = new Point(150, 316);
            lnkXoa.Text = "Xóa tài khoản";
            // 
            // flpNut
            // 
            flpNut.BackColor = Color.White;
            flpNut.Dock = DockStyle.Bottom;
            flpNut.Height = 64;
            flpNut.FlowDirection = FlowDirection.LeftToRight;
            flpNut.WrapContents = false;
            flpNut.Controls.Add(btnThem);
            flpNut.Controls.Add(btnCapNhat);
            flpNut.Controls.Add(btnNgung);
            flpNut.Name = "flpNut";
            flpNut.Padding = new Padding(16, 0, 0, 14);
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Radius = 8;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.Margin = new Padding(0, 0, 8, 0);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 40);
            btnThem.Text = "Thêm mới";
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.White;
            btnCapNhat.BorderColor = Color.FromArgb(226, 191, 204);
            btnCapNhat.NormalColor = Color.White;
            btnCapNhat.HoverColor = Color.FromArgb(253, 241, 244);
            btnCapNhat.Radius = 8;
            btnCapNhat.Enabled = false;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.FromArgb(43, 43, 51);
            btnCapNhat.Margin = new Padding(0, 0, 8, 0);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(112, 40);
            btnCapNhat.Text = "Cập nhật";
            // 
            // btnNgung
            // 
            btnNgung.BackColor = Color.White;
            btnNgung.BorderColor = Color.FromArgb(226, 191, 204);
            btnNgung.NormalColor = Color.White;
            btnNgung.HoverColor = Color.FromArgb(253, 241, 244);
            btnNgung.Radius = 8;
            btnNgung.Enabled = false;
            btnNgung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNgung.ForeColor = Color.FromArgb(168, 95, 119);
            btnNgung.Margin = new Padding(0, 0, 0, 0);
            btnNgung.Name = "btnNgung";
            btnNgung.Size = new Size(160, 40);
            btnNgung.Text = "Ngừng hoạt động";
            // 
            // colHoTen
            // 
            colHoTen.FillWeight = 28F;
            colHoTen.HeaderText = "Họ và tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colTenDangNhap
            // 
            colTenDangNhap.FillWeight = 22F;
            colTenDangNhap.HeaderText = "Tên đăng nhập";
            colTenDangNhap.Name = "colTenDangNhap";
            colTenDangNhap.ReadOnly = true;
            // 
            // colVaiTro
            // 
            colVaiTro.FillWeight = 22F;
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.FillWeight = 28F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // UcNguoiDung
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcNguoiDung";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlLocVaiTro.ResumeLayout(false);
            pnlLocTrangThai.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardDanhSach.ResumeLayout(false);
            pnlChan.ResumeLayout(false);
            cardForm.ResumeLayout(false);
            pnlHoTen.ResumeLayout(false);
            boTenDangNhap.ResumeLayout(false);
            pnlVaiTro.ResumeLayout(false);
            pnlTrangThai.ResumeLayout(false);
            boMatKhau.ResumeLayout(false);
            flpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThan;
        private Panel pnlDau, pnlChan;
        private Label lblQuanLyNguoiDung, lblQuanLyTaiKhoanVaiTroVa, lblKinhLup, lblDanhSachTaiKhoan, lblDemTaiKhoan, lblThongTinTaiKhoan, lblHoVaTen, lblTenDangNhap, lblVaiTro, lblTrangThai, lblMatKhau;
        private RoundedPanel cardTim, pnlTim, pnlLocVaiTro, pnlLocTrangThai, cardDanhSach, cardForm, pnlHoTen, boTenDangNhap, pnlVaiTro, pnlTrangThai, boMatKhau;
        private TextBox txtTim, txtHoTen, txtTenDangNhap, txtMatKhau;
        private ComboBox cboLocVaiTro, cboLocTrangThai, cboVaiTro, cboTrangThai;
        private RoundedButton btnTimKiem, btnThem, btnCapNhat, btnNgung;
        private DataGridView grid;
        private LinkLabel lnkDatLai, lnkXoa;
        private FlowLayoutPanel flpNut;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colTenDangNhap;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}
