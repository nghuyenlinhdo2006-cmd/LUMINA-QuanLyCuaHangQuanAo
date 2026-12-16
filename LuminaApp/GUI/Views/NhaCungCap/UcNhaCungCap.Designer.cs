using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.NhaCungCap
{
    partial class UcNhaCungCap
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
            tlp1 = new TableLayoutPanel();
            pnl1 = new Panel();
            lblQuanLyNhaCungCap = new Label();
            lblTraCuuVaCapNhatThongTi = new Label();
            card1 = new RoundedPanel();
            tlp2 = new TableLayoutPanel();
            lblTraCuu = new Label();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            btnTimKiem = new RoundedButton();
            btnHienThiTatCa = new RoundedButton();
            card2 = new RoundedPanel();
            tlp3 = new TableLayoutPanel();
            tlp4 = new TableLayoutPanel();
            pnl2 = new Panel();
            lblThongTinNhaCungCap = new Label();
            lblDangChon = new Label();
            flp1 = new FlowLayoutPanel();
            btnDatLai = new RoundedButton();
            btnNgung = new RoundedButton();
            btnCapNhat = new RoundedButton();
            btnThemMoi = new RoundedButton();
            tlp5 = new TableLayoutPanel();
            pnl3 = new Panel();
            lblTuTao = new Label();
            lblMaNhaCungCap = new Label();
            pnlMa = new RoundedPanel();
            txtMa = new TextBox();
            lblTenNhaCungCap = new Label();
            pnlTen = new RoundedPanel();
            txtTen = new TextBox();
            lblSoDienThoai = new Label();
            pnlSdt = new RoundedPanel();
            txtSdt = new TextBox();
            lblEmail = new Label();
            pnlEmail = new RoundedPanel();
            txtEmail = new TextBox();
            lblDiaChi = new Label();
            pnlDiaChi = new RoundedPanel();
            txtDiaChi = new TextBox();
            lblTrangThai = new Label();
            pnlTrangThai = new RoundedPanel();
            cboTrangThai = new ComboBox();
            card3 = new RoundedPanel();
            tlp6 = new TableLayoutPanel();
            pnl4 = new Panel();
            lblDanhSachNhaCungCap = new Label();
            lblDemTren = new Label();
            grid = new DataGridView();
            colcolMa = new DataGridViewTextBoxColumn();
            colcolTen = new DataGridViewTextBoxColumn();
            colcolSdt = new DataGridViewTextBoxColumn();
            colcolEmail = new DataGridViewTextBoxColumn();
            colcolDiaChi = new DataGridViewTextBoxColumn();
            colcolTT = new DataGridViewTextBoxColumn();
            lblDemDuoi = new Label();
            tlp1.SuspendLayout();
            pnl1.SuspendLayout();
            card1.SuspendLayout();
            tlp2.SuspendLayout();
            pnlTim.SuspendLayout();
            card2.SuspendLayout();
            tlp3.SuspendLayout();
            tlp4.SuspendLayout();
            pnl2.SuspendLayout();
            flp1.SuspendLayout();
            tlp5.SuspendLayout();
            pnl3.SuspendLayout();
            pnlMa.SuspendLayout();
            pnlTen.SuspendLayout();
            pnlSdt.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlDiaChi.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            card3.SuspendLayout();
            tlp6.SuspendLayout();
            pnl4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // tlp1
            // 
            tlp1.BackColor = Color.FromArgb(253, 246, 248);
            tlp1.ColumnCount = 1;
            tlp1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlp1.Controls.Add(pnl1, 0, 0);
            tlp1.Controls.Add(card1, 0, 1);
            tlp1.Controls.Add(card2, 0, 2);
            tlp1.Controls.Add(card3, 0, 3);
            tlp1.Dock = DockStyle.Fill;
            tlp1.Location = new Point(0, 0);
            tlp1.Margin = new Padding(4);
            tlp1.MinimumSize = new Size(1200, 940);
            tlp1.Name = "tlp1";
            tlp1.Padding = new Padding(24, 16, 24, 16);
            tlp1.RowCount = 4;
            tlp1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlp1.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            tlp1.RowStyles.Add(new RowStyle(SizeType.Absolute, 325F));
            tlp1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp1.Size = new Size(1375, 940);
            tlp1.TabIndex = 0;
            // 
            // pnl1
            // 
            pnl1.BackColor = Color.FromArgb(253, 246, 248);
            pnl1.Controls.Add(lblQuanLyNhaCungCap);
            pnl1.Controls.Add(lblTraCuuVaCapNhatThongTi);
            pnl1.Dock = DockStyle.Fill;
            pnl1.Location = new Point(28, 20);
            pnl1.Margin = new Padding(4);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(1319, 62);
            pnl1.TabIndex = 0;
            // 
            // lblQuanLyNhaCungCap
            // 
            lblQuanLyNhaCungCap.AutoSize = true;
            lblQuanLyNhaCungCap.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyNhaCungCap.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLyNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLyNhaCungCap.Location = new Point(0, 0);
            lblQuanLyNhaCungCap.Margin = new Padding(4, 0, 4, 0);
            lblQuanLyNhaCungCap.Name = "lblQuanLyNhaCungCap";
            lblQuanLyNhaCungCap.Size = new Size(363, 46);
            lblQuanLyNhaCungCap.TabIndex = 0;
            lblQuanLyNhaCungCap.Text = "Quản lý nhà cung cấp";
            // 
            // lblTraCuuVaCapNhatThongTi
            // 
            lblTraCuuVaCapNhatThongTi.AutoSize = true;
            lblTraCuuVaCapNhatThongTi.BackColor = Color.FromArgb(253, 246, 248);
            lblTraCuuVaCapNhatThongTi.Font = new Font("Segoe UI", 10F);
            lblTraCuuVaCapNhatThongTi.ForeColor = Color.FromArgb(122, 122, 133);
            lblTraCuuVaCapNhatThongTi.Location = new Point(0, 48);
            lblTraCuuVaCapNhatThongTi.Margin = new Padding(4, 0, 4, 0);
            lblTraCuuVaCapNhatThongTi.Name = "lblTraCuuVaCapNhatThongTi";
            lblTraCuuVaCapNhatThongTi.Size = new Size(0, 23);
            lblTraCuuVaCapNhatThongTi.TabIndex = 1;
            // 
            // card1
            // 
            card1.BackColor = Color.FromArgb(253, 246, 248);
            card1.BorderColor = Color.FromArgb(243, 220, 227);
            card1.Controls.Add(tlp2);
            card1.Dock = DockStyle.Fill;
            card1.FillColor = Color.White;
            card1.Location = new Point(24, 86);
            card1.Margin = new Padding(0, 0, 0, 12);
            card1.Name = "card1";
            card1.Radius = 6;
            card1.ShowBorder = true;
            card1.Size = new Size(1327, 83);
            card1.TabIndex = 1;
            // 
            // tlp2
            // 
            tlp2.BackColor = Color.White;
            tlp2.ColumnCount = 4;
            tlp2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            tlp2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            tlp2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 188F));
            tlp2.Controls.Add(lblTraCuu, 0, 0);
            tlp2.Controls.Add(pnlTim, 1, 0);
            tlp2.Controls.Add(btnTimKiem, 2, 0);
            tlp2.Controls.Add(btnHienThiTatCa, 3, 0);
            tlp2.Dock = DockStyle.Fill;
            tlp2.Location = new Point(0, 0);
            tlp2.Margin = new Padding(4);
            tlp2.Name = "tlp2";
            tlp2.Padding = new Padding(16, 10, 12, 10);
            tlp2.RowCount = 1;
            tlp2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp2.Size = new Size(1327, 83);
            tlp2.TabIndex = 0;
            // 
            // lblTraCuu
            // 
            lblTraCuu.Anchor = AnchorStyles.Left;
            lblTraCuu.AutoSize = true;
            lblTraCuu.BackColor = Color.White;
            lblTraCuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTraCuu.ForeColor = Color.FromArgb(43, 43, 51);
            lblTraCuu.Location = new Point(20, 31);
            lblTraCuu.Margin = new Padding(4, 0, 4, 0);
            lblTraCuu.Name = "lblTraCuu";
            lblTraCuu.Size = new Size(61, 20);
            lblTraCuu.TabIndex = 0;
            lblTraCuu.Text = "Tra cứu";
            // 
            // pnlTim
            // 
            pnlTim.BackColor = Color.White;
            pnlTim.BorderColor = Color.FromArgb(243, 220, 227);
            pnlTim.Controls.Add(txtTim);
            pnlTim.Dock = DockStyle.Fill;
            pnlTim.FillColor = Color.White;
            pnlTim.Location = new Point(104, 10);
            pnlTim.Margin = new Padding(0, 0, 10, 0);
            pnlTim.Name = "pnlTim";
            pnlTim.Radius = 6;
            pnlTim.ShowBorder = true;
            pnlTim.Size = new Size(875, 63);
            pnlTim.TabIndex = 1;
            // 
            // txtTim
            // 
            txtTim.BackColor = Color.White;
            txtTim.BorderStyle = BorderStyle.None;
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Location = new Point(12, 20);
            txtTim.Margin = new Padding(4);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Nhập mã, tên hoặc số điện thoại...";
            txtTim.Size = new Size(1126, 23);
            txtTim.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.BorderColor = Color.Empty;
            btnTimKiem.Dock = DockStyle.Fill;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.HoverColor = Color.FromArgb(148, 80, 104);
            btnTimKiem.Location = new Point(989, 10);
            btnTimKiem.Margin = new Padding(0, 0, 10, 0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.NormalColor = Color.FromArgb(168, 95, 119);
            btnTimKiem.Radius = 6;
            btnTimKiem.Size = new Size(128, 63);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnHienThiTatCa
            // 
            btnHienThiTatCa.BackColor = Color.White;
            btnHienThiTatCa.BorderColor = Color.Empty;
            btnHienThiTatCa.Dock = DockStyle.Fill;
            btnHienThiTatCa.FlatStyle = FlatStyle.Flat;
            btnHienThiTatCa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHienThiTatCa.ForeColor = Color.White;
            btnHienThiTatCa.HoverColor = Color.FromArgb(148, 80, 104);
            btnHienThiTatCa.Location = new Point(1127, 10);
            btnHienThiTatCa.Margin = new Padding(0);
            btnHienThiTatCa.Name = "btnHienThiTatCa";
            btnHienThiTatCa.NormalColor = Color.FromArgb(168, 95, 119);
            btnHienThiTatCa.Radius = 6;
            btnHienThiTatCa.Size = new Size(188, 63);
            btnHienThiTatCa.TabIndex = 3;
            btnHienThiTatCa.Text = "Hiển thị tất cả";
            btnHienThiTatCa.UseVisualStyleBackColor = false;
            // 
            // card2
            // 
            card2.BackColor = Color.FromArgb(253, 246, 248);
            card2.BorderColor = Color.FromArgb(243, 220, 227);
            card2.Controls.Add(tlp3);
            card2.Dock = DockStyle.Fill;
            card2.FillColor = Color.White;
            card2.Location = new Point(24, 181);
            card2.Margin = new Padding(0, 0, 0, 12);
            card2.Name = "card2";
            card2.Radius = 6;
            card2.ShowBorder = true;
            card2.Size = new Size(1327, 313);
            card2.TabIndex = 2;
            // 
            // tlp3
            // 
            tlp3.BackColor = Color.White;
            tlp3.ColumnCount = 1;
            tlp3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlp3.Controls.Add(tlp4, 0, 0);
            tlp3.Controls.Add(tlp5, 0, 1);
            tlp3.Dock = DockStyle.Fill;
            tlp3.Location = new Point(0, 0);
            tlp3.Margin = new Padding(4);
            tlp3.Name = "tlp3";
            tlp3.Padding = new Padding(16, 12, 16, 10);
            tlp3.RowCount = 2;
            tlp3.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlp3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp3.Size = new Size(1327, 313);
            tlp3.TabIndex = 0;
            // 
            // tlp4
            // 
            tlp4.BackColor = Color.White;
            tlp4.ColumnCount = 2;
            tlp4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 625F));
            tlp4.Controls.Add(pnl2, 0, 0);
            tlp4.Controls.Add(flp1, 1, 0);
            tlp4.Dock = DockStyle.Fill;
            tlp4.Location = new Point(20, 16);
            tlp4.Margin = new Padding(4);
            tlp4.Name = "tlp4";
            tlp4.RowCount = 1;
            tlp4.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlp4.Size = new Size(1287, 64);
            tlp4.TabIndex = 0;
            // 
            // pnl2
            // 
            pnl2.BackColor = Color.White;
            pnl2.Controls.Add(lblThongTinNhaCungCap);
            pnl2.Controls.Add(lblDangChon);
            pnl2.Dock = DockStyle.Fill;
            pnl2.Location = new Point(4, 4);
            pnl2.Margin = new Padding(4);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(654, 56);
            pnl2.TabIndex = 0;
            // 
            // lblThongTinNhaCungCap
            // 
            lblThongTinNhaCungCap.AutoSize = true;
            lblThongTinNhaCungCap.BackColor = Color.White;
            lblThongTinNhaCungCap.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblThongTinNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblThongTinNhaCungCap.Location = new Point(0, 0);
            lblThongTinNhaCungCap.Margin = new Padding(4, 0, 4, 0);
            lblThongTinNhaCungCap.Name = "lblThongTinNhaCungCap";
            lblThongTinNhaCungCap.Size = new Size(236, 28);
            lblThongTinNhaCungCap.TabIndex = 0;
            lblThongTinNhaCungCap.Text = "Thông tin nhà cung cấp";
            // 
            // lblDangChon
            // 
            lblDangChon.AutoSize = true;
            lblDangChon.BackColor = Color.White;
            lblDangChon.Font = new Font("Segoe UI", 8.5F);
            lblDangChon.ForeColor = Color.FromArgb(122, 122, 133);
            lblDangChon.Location = new Point(0, 30);
            lblDangChon.Margin = new Padding(4, 0, 4, 0);
            lblDangChon.Name = "lblDangChon";
            lblDangChon.Size = new Size(171, 20);
            lblDangChon.TabIndex = 1;
            lblDangChon.Text = "Chưa chọn nhà cung cấp";
            // 
            // flp1
            // 
            flp1.BackColor = Color.White;
            flp1.Controls.Add(btnDatLai);
            flp1.Controls.Add(btnNgung);
            flp1.Controls.Add(btnCapNhat);
            flp1.Controls.Add(btnThemMoi);
            flp1.Dock = DockStyle.Fill;
            flp1.FlowDirection = FlowDirection.RightToLeft;
            flp1.Location = new Point(666, 4);
            flp1.Margin = new Padding(4);
            flp1.Name = "flp1";
            flp1.Size = new Size(617, 56);
            flp1.TabIndex = 1;
            flp1.WrapContents = false;
            // 
            // btnDatLai
            // 
            btnDatLai.BackColor = Color.White;
            btnDatLai.BorderColor = Color.Empty;
            btnDatLai.FlatStyle = FlatStyle.Flat;
            btnDatLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDatLai.ForeColor = Color.White;
            btnDatLai.HoverColor = Color.FromArgb(148, 80, 104);
            btnDatLai.Location = new Point(505, 0);
            btnDatLai.Margin = new Padding(10, 0, 0, 0);
            btnDatLai.Name = "btnDatLai";
            btnDatLai.NormalColor = Color.FromArgb(168, 95, 119);
            btnDatLai.Radius = 6;
            btnDatLai.Size = new Size(112, 48);
            btnDatLai.TabIndex = 0;
            btnDatLai.Text = "Đặt lại";
            btnDatLai.UseVisualStyleBackColor = false;
            // 
            // btnNgung
            // 
            btnNgung.BackColor = Color.White;
            btnNgung.BorderColor = Color.Empty;
            btnNgung.Enabled = false;
            btnNgung.FlatStyle = FlatStyle.Flat;
            btnNgung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNgung.ForeColor = Color.FromArgb(200, 55, 55);
            btnNgung.HoverColor = Color.FromArgb(148, 80, 104);
            btnNgung.Location = new Point(307, 0);
            btnNgung.Margin = new Padding(10, 0, 0, 0);
            btnNgung.Name = "btnNgung";
            btnNgung.NormalColor = Color.FromArgb(168, 95, 119);
            btnNgung.Radius = 6;
            btnNgung.Size = new Size(188, 48);
            btnNgung.TabIndex = 1;
            btnNgung.Text = "Ngừng hoạt động";
            btnNgung.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.White;
            btnCapNhat.BorderColor = Color.Empty;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.HoverColor = Color.FromArgb(148, 80, 104);
            btnCapNhat.Location = new Point(172, 0);
            btnCapNhat.Margin = new Padding(10, 0, 0, 0);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.NormalColor = Color.FromArgb(168, 95, 119);
            btnCapNhat.Radius = 6;
            btnCapNhat.Size = new Size(125, 48);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // btnThemMoi
            // 
            btnThemMoi.BackColor = Color.White;
            btnThemMoi.BorderColor = Color.Empty;
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemMoi.ForeColor = Color.White;
            btnThemMoi.HoverColor = Color.FromArgb(148, 80, 104);
            btnThemMoi.Location = new Point(24, 0);
            btnThemMoi.Margin = new Padding(0);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.NormalColor = Color.FromArgb(168, 95, 119);
            btnThemMoi.Radius = 6;
            btnThemMoi.Size = new Size(138, 48);
            btnThemMoi.TabIndex = 3;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = false;
            // 
            // tlp5
            // 
            tlp5.BackColor = Color.White;
            tlp5.ColumnCount = 3;
            tlp5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlp5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlp5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlp5.Controls.Add(pnl3, 0, 0);
            tlp5.Controls.Add(pnlMa, 0, 1);
            tlp5.Controls.Add(lblTenNhaCungCap, 1, 0);
            tlp5.Controls.Add(pnlTen, 1, 1);
            tlp5.Controls.Add(lblSoDienThoai, 2, 0);
            tlp5.Controls.Add(pnlSdt, 2, 1);
            tlp5.Controls.Add(lblEmail, 0, 2);
            tlp5.Controls.Add(pnlEmail, 0, 3);
            tlp5.Controls.Add(lblDiaChi, 1, 2);
            tlp5.Controls.Add(pnlDiaChi, 1, 3);
            tlp5.Controls.Add(lblTrangThai, 2, 2);
            tlp5.Controls.Add(pnlTrangThai, 2, 3);
            tlp5.Dock = DockStyle.Fill;
            tlp5.Location = new Point(20, 88);
            tlp5.Margin = new Padding(4);
            tlp5.Name = "tlp5";
            tlp5.RowCount = 5;
            tlp5.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlp5.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlp5.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlp5.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlp5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp5.Size = new Size(1287, 211);
            tlp5.TabIndex = 1;
            // 
            // pnl3
            // 
            pnl3.BackColor = Color.White;
            pnl3.Controls.Add(lblTuTao);
            pnl3.Controls.Add(lblMaNhaCungCap);
            pnl3.Dock = DockStyle.Fill;
            pnl3.Location = new Point(0, 0);
            pnl3.Margin = new Padding(0, 0, 12, 0);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(348, 30);
            pnl3.TabIndex = 0;
            // 
            // lblTuTao
            // 
            lblTuTao.AutoSize = true;
            lblTuTao.BackColor = Color.White;
            lblTuTao.Dock = DockStyle.Right;
            lblTuTao.Font = new Font("Segoe UI", 8.5F);
            lblTuTao.ForeColor = Color.FromArgb(122, 122, 133);
            lblTuTao.Location = new Point(296, 0);
            lblTuTao.Margin = new Padding(4, 0, 4, 0);
            lblTuTao.Name = "lblTuTao";
            lblTuTao.Size = new Size(52, 20);
            lblTuTao.TabIndex = 0;
            lblTuTao.Text = "Tự tạo";
            // 
            // lblMaNhaCungCap
            // 
            lblMaNhaCungCap.AutoSize = true;
            lblMaNhaCungCap.BackColor = Color.White;
            lblMaNhaCungCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblMaNhaCungCap.Location = new Point(0, 5);
            lblMaNhaCungCap.Margin = new Padding(4, 0, 4, 0);
            lblMaNhaCungCap.Name = "lblMaNhaCungCap";
            lblMaNhaCungCap.Size = new Size(127, 20);
            lblMaNhaCungCap.TabIndex = 1;
            lblMaNhaCungCap.Text = "Mã nhà cung cấp";
            // 
            // pnlMa
            // 
            pnlMa.BackColor = Color.White;
            pnlMa.BorderColor = Color.FromArgb(243, 220, 227);
            pnlMa.Controls.Add(txtMa);
            pnlMa.Dock = DockStyle.Fill;
            pnlMa.FillColor = Color.White;
            pnlMa.Location = new Point(0, 30);
            pnlMa.Margin = new Padding(0, 0, 12, 4);
            pnlMa.Name = "pnlMa";
            pnlMa.Radius = 6;
            pnlMa.ShowBorder = true;
            pnlMa.Size = new Size(348, 54);
            pnlMa.TabIndex = 1;
            // 
            // txtMa
            // 
            txtMa.BackColor = Color.FromArgb(248, 245, 246);
            txtMa.BorderStyle = BorderStyle.None;
            txtMa.Font = new Font("Segoe UI", 10F);
            txtMa.ForeColor = Color.FromArgb(122, 122, 133);
            txtMa.Location = new Point(12, 15);
            txtMa.Margin = new Padding(4);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(401, 23);
            txtMa.TabIndex = 0;
            // 
            // lblTenNhaCungCap
            // 
            lblTenNhaCungCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTenNhaCungCap.AutoSize = true;
            lblTenNhaCungCap.BackColor = Color.White;
            lblTenNhaCungCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblTenNhaCungCap.Location = new Point(360, 8);
            lblTenNhaCungCap.Margin = new Padding(0, 0, 0, 2);
            lblTenNhaCungCap.Name = "lblTenNhaCungCap";
            lblTenNhaCungCap.Size = new Size(141, 20);
            lblTenNhaCungCap.TabIndex = 2;
            lblTenNhaCungCap.Text = "Tên nhà cung cấp *";
            // 
            // pnlTen
            // 
            pnlTen.BackColor = Color.White;
            pnlTen.BorderColor = Color.FromArgb(243, 220, 227);
            pnlTen.Controls.Add(txtTen);
            pnlTen.Dock = DockStyle.Fill;
            pnlTen.FillColor = Color.White;
            pnlTen.Location = new Point(360, 30);
            pnlTen.Margin = new Padding(0, 0, 12, 4);
            pnlTen.Name = "pnlTen";
            pnlTen.Radius = 6;
            pnlTen.ShowBorder = true;
            pnlTen.Size = new Size(528, 54);
            pnlTen.TabIndex = 3;
            // 
            // txtTen
            // 
            txtTen.BackColor = Color.White;
            txtTen.BorderStyle = BorderStyle.None;
            txtTen.Font = new Font("Segoe UI", 10F);
            txtTen.Location = new Point(12, 15);
            txtTen.Margin = new Padding(4);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(620, 23);
            txtTen.TabIndex = 0;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.BackColor = Color.White;
            lblSoDienThoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoDienThoai.ForeColor = Color.FromArgb(43, 43, 51);
            lblSoDienThoai.Location = new Point(900, 8);
            lblSoDienThoai.Margin = new Padding(0, 0, 0, 2);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(100, 20);
            lblSoDienThoai.TabIndex = 4;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // pnlSdt
            // 
            pnlSdt.BackColor = Color.White;
            pnlSdt.BorderColor = Color.FromArgb(243, 220, 227);
            pnlSdt.Controls.Add(txtSdt);
            pnlSdt.Dock = DockStyle.Fill;
            pnlSdt.FillColor = Color.White;
            pnlSdt.Location = new Point(900, 30);
            pnlSdt.Margin = new Padding(0, 0, 0, 4);
            pnlSdt.Name = "pnlSdt";
            pnlSdt.Radius = 6;
            pnlSdt.ShowBorder = true;
            pnlSdt.Size = new Size(387, 54);
            pnlSdt.TabIndex = 5;
            // 
            // txtSdt
            // 
            txtSdt.BackColor = Color.White;
            txtSdt.BorderStyle = BorderStyle.None;
            txtSdt.Font = new Font("Segoe UI", 10F);
            txtSdt.Location = new Point(12, 15);
            txtSdt.Margin = new Padding(4);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(445, 23);
            txtSdt.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.White;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(43, 43, 51);
            lblEmail.Location = new Point(0, 96);
            lblEmail.Margin = new Padding(0, 0, 0, 2);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(47, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // pnlEmail
            // 
            pnlEmail.BackColor = Color.White;
            pnlEmail.BorderColor = Color.FromArgb(243, 220, 227);
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.Dock = DockStyle.Fill;
            pnlEmail.FillColor = Color.White;
            pnlEmail.Location = new Point(0, 118);
            pnlEmail.Margin = new Padding(0, 0, 12, 4);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Radius = 6;
            pnlEmail.ShowBorder = true;
            pnlEmail.Size = new Size(348, 54);
            pnlEmail.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(12, 15);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(401, 23);
            txtEmail.TabIndex = 0;
            // 
            // lblDiaChi
            // 
            lblDiaChi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDiaChi.AutoSize = true;
            lblDiaChi.BackColor = Color.White;
            lblDiaChi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiaChi.ForeColor = Color.FromArgb(43, 43, 51);
            lblDiaChi.Location = new Point(360, 96);
            lblDiaChi.Margin = new Padding(0, 0, 0, 2);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(56, 20);
            lblDiaChi.TabIndex = 8;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // pnlDiaChi
            // 
            pnlDiaChi.BackColor = Color.White;
            pnlDiaChi.BorderColor = Color.FromArgb(243, 220, 227);
            pnlDiaChi.Controls.Add(txtDiaChi);
            pnlDiaChi.Dock = DockStyle.Fill;
            pnlDiaChi.FillColor = Color.White;
            pnlDiaChi.Location = new Point(360, 118);
            pnlDiaChi.Margin = new Padding(0, 0, 12, 4);
            pnlDiaChi.Name = "pnlDiaChi";
            pnlDiaChi.Radius = 6;
            pnlDiaChi.ShowBorder = true;
            pnlDiaChi.Size = new Size(528, 54);
            pnlDiaChi.TabIndex = 9;
            // 
            // txtDiaChi
            // 
            txtDiaChi.BackColor = Color.White;
            txtDiaChi.BorderStyle = BorderStyle.None;
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(12, 15);
            txtDiaChi.Margin = new Padding(4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(620, 23);
            txtDiaChi.TabIndex = 0;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTrangThai.AutoSize = true;
            lblTrangThai.BackColor = Color.White;
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(43, 43, 51);
            lblTrangThai.Location = new Point(900, 96);
            lblTrangThai.Margin = new Padding(0, 0, 0, 2);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(80, 20);
            lblTrangThai.TabIndex = 10;
            lblTrangThai.Text = "Trạng thái";
            // 
            // pnlTrangThai
            // 
            pnlTrangThai.BackColor = Color.White;
            pnlTrangThai.BorderColor = Color.FromArgb(243, 220, 227);
            pnlTrangThai.Controls.Add(cboTrangThai);
            pnlTrangThai.Dock = DockStyle.Fill;
            pnlTrangThai.FillColor = Color.White;
            pnlTrangThai.Location = new Point(900, 118);
            pnlTrangThai.Margin = new Padding(0, 0, 0, 4);
            pnlTrangThai.Name = "pnlTrangThai";
            pnlTrangThai.Radius = 6;
            pnlTrangThai.ShowBorder = true;
            pnlTrangThai.Size = new Size(387, 54);
            pnlTrangThai.TabIndex = 11;
            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = Color.White;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng hoạt động" });
            cboTrangThai.Location = new Point(12, 11);
            cboTrangThai.Margin = new Padding(4);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(444, 31);
            cboTrangThai.TabIndex = 0;
            // 
            // card3
            // 
            card3.BackColor = Color.FromArgb(253, 246, 248);
            card3.BorderColor = Color.FromArgb(243, 220, 227);
            card3.Controls.Add(tlp6);
            card3.Dock = DockStyle.Fill;
            card3.FillColor = Color.White;
            card3.Location = new Point(24, 506);
            card3.Margin = new Padding(0);
            card3.Name = "card3";
            card3.Radius = 6;
            card3.ShowBorder = true;
            card3.Size = new Size(1327, 418);
            card3.TabIndex = 3;
            // 
            // tlp6
            // 
            tlp6.BackColor = Color.White;
            tlp6.ColumnCount = 1;
            tlp6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlp6.Controls.Add(pnl4, 0, 0);
            tlp6.Controls.Add(grid, 0, 1);
            tlp6.Controls.Add(lblDemDuoi, 0, 2);
            tlp6.Dock = DockStyle.Fill;
            tlp6.Location = new Point(0, 0);
            tlp6.Margin = new Padding(4);
            tlp6.Name = "tlp6";
            tlp6.Padding = new Padding(16, 12, 16, 8);
            tlp6.RowCount = 3;
            tlp6.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlp6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlp6.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlp6.Size = new Size(1327, 418);
            tlp6.TabIndex = 0;
            // 
            // pnl4
            // 
            pnl4.BackColor = Color.White;
            pnl4.Controls.Add(lblDanhSachNhaCungCap);
            pnl4.Controls.Add(lblDemTren);
            pnl4.Dock = DockStyle.Fill;
            pnl4.Location = new Point(20, 16);
            pnl4.Margin = new Padding(4);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(1287, 34);
            pnl4.TabIndex = 0;
            // 
            // lblDanhSachNhaCungCap
            // 
            lblDanhSachNhaCungCap.AutoSize = true;
            lblDanhSachNhaCungCap.BackColor = Color.White;
            lblDanhSachNhaCungCap.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDanhSachNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblDanhSachNhaCungCap.Location = new Point(0, 0);
            lblDanhSachNhaCungCap.Margin = new Padding(4, 0, 4, 0);
            lblDanhSachNhaCungCap.Name = "lblDanhSachNhaCungCap";
            lblDanhSachNhaCungCap.Size = new Size(242, 28);
            lblDanhSachNhaCungCap.TabIndex = 0;
            lblDanhSachNhaCungCap.Text = "Danh sách nhà cung cấp";
            // 
            // lblDemTren
            // 
            lblDemTren.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDemTren.AutoSize = true;
            lblDemTren.BackColor = Color.White;
            lblDemTren.Font = new Font("Segoe UI", 8.5F);
            lblDemTren.ForeColor = Color.FromArgb(122, 122, 133);
            lblDemTren.Location = new Point(2239, 8);
            lblDemTren.Margin = new Padding(4, 0, 4, 0);
            lblDemTren.Name = "lblDemTren";
            lblDemTren.Size = new Size(109, 20);
            lblDemTren.TabIndex = 1;
            lblDemTren.Text = "3 nhà cung cấp";
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ColumnHeadersHeight = 29;
            grid.Columns.AddRange(new DataGridViewColumn[] { colcolMa, colcolTen, colcolSdt, colcolEmail, colcolDiaChi, colcolTT });
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(20, 58);
            grid.Margin = new Padding(4);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 51;
            grid.Size = new Size(1287, 316);
            grid.TabIndex = 1;
            // 
            // colcolMa
            // 
            colcolMa.FillWeight = 11F;
            colcolMa.HeaderText = "Mã NCC";
            colcolMa.MinimumWidth = 6;
            colcolMa.Name = "colcolMa";
            colcolMa.ReadOnly = true;
            colcolMa.Width = 125;
            // 
            // colcolTen
            // 
            colcolTen.FillWeight = 20F;
            colcolTen.HeaderText = "Tên nhà cung cấp";
            colcolTen.MinimumWidth = 6;
            colcolTen.Name = "colcolTen";
            colcolTen.ReadOnly = true;
            colcolTen.Width = 125;
            // 
            // colcolSdt
            // 
            colcolSdt.FillWeight = 14F;
            colcolSdt.HeaderText = "Số điện thoại";
            colcolSdt.MinimumWidth = 6;
            colcolSdt.Name = "colcolSdt";
            colcolSdt.ReadOnly = true;
            colcolSdt.Width = 125;
            // 
            // colcolEmail
            // 
            colcolEmail.FillWeight = 19F;
            colcolEmail.HeaderText = "Email";
            colcolEmail.MinimumWidth = 6;
            colcolEmail.Name = "colcolEmail";
            colcolEmail.ReadOnly = true;
            colcolEmail.Width = 125;
            // 
            // colcolDiaChi
            // 
            colcolDiaChi.FillWeight = 22F;
            colcolDiaChi.HeaderText = "Địa chỉ";
            colcolDiaChi.MinimumWidth = 6;
            colcolDiaChi.Name = "colcolDiaChi";
            colcolDiaChi.ReadOnly = true;
            colcolDiaChi.Width = 125;
            // 
            // colcolTT
            // 
            colcolTT.FillWeight = 14F;
            colcolTT.HeaderText = "Trạng thái";
            colcolTT.MinimumWidth = 6;
            colcolTT.Name = "colcolTT";
            colcolTT.ReadOnly = true;
            colcolTT.Width = 125;
            // 
            // lblDemDuoi
            // 
            lblDemDuoi.BackColor = Color.White;
            lblDemDuoi.Dock = DockStyle.Fill;
            lblDemDuoi.Font = new Font("Segoe UI", 8.5F);
            lblDemDuoi.ForeColor = Color.FromArgb(122, 122, 133);
            lblDemDuoi.Location = new Point(20, 378);
            lblDemDuoi.Margin = new Padding(4, 0, 4, 0);
            lblDemDuoi.Name = "lblDemDuoi";
            lblDemDuoi.Size = new Size(1287, 32);
            lblDemDuoi.TabIndex = 2;
            lblDemDuoi.Text = "Chưa chọn nhà cung cấp";
            lblDemDuoi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UcNhaCungCap
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlp1);
            Margin = new Padding(4);
            Name = "UcNhaCungCap";
            Size = new Size(1375, 875);
            tlp1.ResumeLayout(false);
            pnl1.ResumeLayout(false);
            pnl1.PerformLayout();
            card1.ResumeLayout(false);
            tlp2.ResumeLayout(false);
            tlp2.PerformLayout();
            pnlTim.ResumeLayout(false);
            pnlTim.PerformLayout();
            card2.ResumeLayout(false);
            tlp3.ResumeLayout(false);
            tlp4.ResumeLayout(false);
            pnl2.ResumeLayout(false);
            pnl2.PerformLayout();
            flp1.ResumeLayout(false);
            tlp5.ResumeLayout(false);
            tlp5.PerformLayout();
            pnl3.ResumeLayout(false);
            pnl3.PerformLayout();
            pnlMa.ResumeLayout(false);
            pnlMa.PerformLayout();
            pnlTen.ResumeLayout(false);
            pnlTen.PerformLayout();
            pnlSdt.ResumeLayout(false);
            pnlSdt.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlDiaChi.ResumeLayout(false);
            pnlDiaChi.PerformLayout();
            pnlTrangThai.ResumeLayout(false);
            card3.ResumeLayout(false);
            tlp6.ResumeLayout(false);
            pnl4.ResumeLayout(false);
            pnl4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlp1, tlp2, tlp3, tlp4, tlp5, tlp6;
        private Panel pnl1, pnl2, pnl3, pnl4;
        private Label lblQuanLyNhaCungCap, lblTraCuuVaCapNhatThongTi, lblTraCuu, lblThongTinNhaCungCap, lblDangChon, lblTuTao, lblMaNhaCungCap, lblTenNhaCungCap, lblSoDienThoai, lblEmail, lblDiaChi, lblTrangThai, lblDanhSachNhaCungCap, lblDemTren, lblDemDuoi;
        private RoundedPanel card1, pnlTim, card2, pnlMa, pnlTen, pnlSdt, pnlEmail, pnlDiaChi, pnlTrangThai, card3;
        private TextBox txtTim, txtMa, txtTen, txtSdt, txtEmail, txtDiaChi;
        private RoundedButton btnTimKiem, btnHienThiTatCa, btnDatLai, btnNgung, btnCapNhat, btnThemMoi;
        private FlowLayoutPanel flp1;
        private ComboBox cboTrangThai;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colcolMa;
        private DataGridViewTextBoxColumn colcolTen;
        private DataGridViewTextBoxColumn colcolSdt;
        private DataGridViewTextBoxColumn colcolEmail;
        private DataGridViewTextBoxColumn colcolDiaChi;
        private DataGridViewTextBoxColumn colcolTT;
    }
}
