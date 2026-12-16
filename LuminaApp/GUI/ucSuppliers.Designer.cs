
namespace LuminaApp.GUI
{
    partial class ucSuppliers
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpGoc = new TableLayoutPanel();
            pnlTieuDe = new Panel();
            lblTieuDe = new Label();
            lblMoTa = new Label();
            pnlTraCuu = new Panel();
            tlpTraCuu = new TableLayoutPanel();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnHienThiTatCa = new Button();
            lblTraCuu = new Label();
            pnlThongTin = new Panel();
            tlpFormGoc = new TableLayoutPanel();
            pnlHangNut = new Panel();
            flpNutThaoTac = new FlowLayoutPanel();
            btnThemMoi = new Button();
            btnCapNhat = new Button();
            btnNgungHoatDong = new Button();
            btnDatLai = new Button();
            flpTieuDeForm = new FlowLayoutPanel();
            lblTieuDeThongTin = new Label();
            lblDangChon = new Label();
            tlpThongTin = new TableLayoutPanel();
            lblMaNCC = new Label();
            lblTenNCC = new Label();
            lblSoDienThoai = new Label();
            txtMaNCC = new TextBox();
            txtTenNCC = new TextBox();
            txtSoDienThoai = new TextBox();
            lblEmail = new Label();
            lblDiaChi = new Label();
            lblTrangThai = new Label();
            txtEmail = new TextBox();
            txtDiaChi = new TextBox();
            cboTrangThai = new ComboBox();
            pnlDanhSach = new Panel();
            tlpDanhSach = new TableLayoutPanel();
            tlpTieuDeDanhSach = new TableLayoutPanel();
            lblTieuDeDanhSach = new Label();
            lblSoLuong = new Label();
            dgvNhaCungCap = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colSdt = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            lblDaChon = new Label();
            errLoi = new ErrorProvider(components);
            tlpGoc.SuspendLayout();
            pnlTieuDe.SuspendLayout();
            pnlTraCuu.SuspendLayout();
            tlpTraCuu.SuspendLayout();
            pnlThongTin.SuspendLayout();
            tlpFormGoc.SuspendLayout();
            pnlHangNut.SuspendLayout();
            flpNutThaoTac.SuspendLayout();
            flpTieuDeForm.SuspendLayout();
            tlpThongTin.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            tlpDanhSach.SuspendLayout();
            tlpTieuDeDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errLoi).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 245, 248);
            tlpGoc.ColumnCount = 1;
            tlpGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlTieuDe, 0, 0);
            tlpGoc.Controls.Add(pnlTraCuu, 0, 1);
            tlpGoc.Controls.Add(pnlThongTin, 0, 2);
            tlpGoc.Controls.Add(pnlDanhSach, 0, 3);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.Location = new Point(0, 0);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(24);
            tlpGoc.RowCount = 4;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 264F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Size = new Size(1126, 700);
            tlpGoc.TabIndex = 0;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(lblMoTa);
            pnlTieuDe.Dock = DockStyle.Fill;
            pnlTieuDe.Location = new Point(24, 24);
            pnlTieuDe.Margin = new Padding(0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1078, 84);
            pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(45, 42, 46);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(414, 54);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý nhà cung cấp";
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Dock = DockStyle.Bottom;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(122, 112, 117);
            lblMoTa.Location = new Point(0, 59);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(408, 25);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Tra cứu và cập nhật thông tin đối tác cung ứng.";
            // 
            // pnlTraCuu
            // 
            pnlTraCuu.BackColor = Color.White;
            pnlTraCuu.Controls.Add(tlpTraCuu);
            pnlTraCuu.Dock = DockStyle.Fill;
            pnlTraCuu.Location = new Point(24, 108);
            pnlTraCuu.Margin = new Padding(0, 0, 0, 12);
            pnlTraCuu.Name = "pnlTraCuu";
            pnlTraCuu.Padding = new Padding(16);
            pnlTraCuu.Size = new Size(1078, 80);
            pnlTraCuu.TabIndex = 1;
            // 
            // tlpTraCuu
            // 
            tlpTraCuu.ColumnCount = 4;
            tlpTraCuu.ColumnStyles.Add(new ColumnStyle());
            tlpTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTraCuu.ColumnStyles.Add(new ColumnStyle());
            tlpTraCuu.ColumnStyles.Add(new ColumnStyle());
            tlpTraCuu.Controls.Add(txtTimKiem, 1, 0);
            tlpTraCuu.Controls.Add(btnTimKiem, 2, 0);
            tlpTraCuu.Controls.Add(btnHienThiTatCa, 3, 0);
            tlpTraCuu.Controls.Add(lblTraCuu, 0, 0);
            tlpTraCuu.Dock = DockStyle.Fill;
            tlpTraCuu.Location = new Point(16, 16);
            tlpTraCuu.Name = "tlpTraCuu";
            tlpTraCuu.RowCount = 1;
            tlpTraCuu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTraCuu.Size = new Size(1046, 48);
            tlpTraCuu.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(88, 7);
            txtTimKiem.Margin = new Padding(0, 0, 12, 0);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã, tên hoặc số điện thoại...";
            txtTimKiem.Size = new Size(661, 33);
            txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Left;
            btnTimKiem.AutoSize = true;
            btnTimKiem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTimKiem.Location = new Point(761, 6);
            btnTimKiem.Margin = new Padding(0, 0, 8, 0);
            btnTimKiem.MinimumSize = new Size(96, 36);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(10, 0, 10, 0);
            btnTimKiem.Size = new Size(118, 36);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnHienThiTatCa
            // 
            btnHienThiTatCa.Anchor = AnchorStyles.Left;
            btnHienThiTatCa.AutoSize = true;
            btnHienThiTatCa.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnHienThiTatCa.Location = new Point(887, 6);
            btnHienThiTatCa.Margin = new Padding(0);
            btnHienThiTatCa.MinimumSize = new Size(96, 36);
            btnHienThiTatCa.Name = "btnHienThiTatCa";
            btnHienThiTatCa.Padding = new Padding(10, 0, 10, 0);
            btnHienThiTatCa.Size = new Size(159, 36);
            btnHienThiTatCa.TabIndex = 2;
            btnHienThiTatCa.Text = "Hiển thị tất cả";
            btnHienThiTatCa.UseVisualStyleBackColor = true;
            btnHienThiTatCa.Click += btnHienThiTatCa_Click;
            // 
            // lblTraCuu
            // 
            lblTraCuu.Anchor = AnchorStyles.Left;
            lblTraCuu.AutoSize = true;
            lblTraCuu.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTraCuu.Location = new Point(0, 11);
            lblTraCuu.Margin = new Padding(0, 0, 14, 0);
            lblTraCuu.Name = "lblTraCuu";
            lblTraCuu.Size = new Size(74, 25);
            lblTraCuu.TabIndex = 0;
            lblTraCuu.Text = "Tra cứu";
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(tlpFormGoc);
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(24, 200);
            pnlThongTin.Margin = new Padding(0, 0, 0, 12);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Padding = new Padding(16);
            pnlThongTin.Size = new Size(1078, 252);
            pnlThongTin.TabIndex = 2;
            // 
            // tlpFormGoc
            // 
            tlpFormGoc.ColumnCount = 1;
            tlpFormGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFormGoc.Controls.Add(pnlHangNut, 0, 0);
            tlpFormGoc.Controls.Add(tlpThongTin, 0, 1);
            tlpFormGoc.Dock = DockStyle.Fill;
            tlpFormGoc.Location = new Point(16, 16);
            tlpFormGoc.Name = "tlpFormGoc";
            tlpFormGoc.RowCount = 2;
            tlpFormGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpFormGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFormGoc.Size = new Size(1046, 220);
            tlpFormGoc.TabIndex = 0;
            // 
            // pnlHangNut
            // 
            pnlHangNut.Controls.Add(flpNutThaoTac);
            pnlHangNut.Controls.Add(flpTieuDeForm);
            pnlHangNut.Dock = DockStyle.Fill;
            pnlHangNut.Location = new Point(0, 0);
            pnlHangNut.Margin = new Padding(0);
            pnlHangNut.Name = "pnlHangNut";
            pnlHangNut.Size = new Size(1046, 60);
            pnlHangNut.TabIndex = 0;
            // 
            // flpNutThaoTac
            // 
            flpNutThaoTac.AutoSize = true;
            flpNutThaoTac.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpNutThaoTac.Controls.Add(btnThemMoi);
            flpNutThaoTac.Controls.Add(btnCapNhat);
            flpNutThaoTac.Controls.Add(btnNgungHoatDong);
            flpNutThaoTac.Controls.Add(btnDatLai);
            flpNutThaoTac.Dock = DockStyle.Right;
            flpNutThaoTac.Location = new Point(490, 0);
            flpNutThaoTac.Name = "flpNutThaoTac";
            flpNutThaoTac.Size = new Size(556, 60);
            flpNutThaoTac.TabIndex = 1;
            flpNutThaoTac.WrapContents = false;
            // 
            // btnThemMoi
            // 
            btnThemMoi.AutoSize = true;
            btnThemMoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnThemMoi.Location = new Point(0, 0);
            btnThemMoi.Margin = new Padding(0, 0, 8, 0);
            btnThemMoi.MinimumSize = new Size(96, 36);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Padding = new Padding(10, 0, 10, 0);
            btnThemMoi.Size = new Size(126, 36);
            btnThemMoi.TabIndex = 0;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = true;
            btnThemMoi.Click += btnThemMoi_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.AutoSize = true;
            btnCapNhat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCapNhat.Location = new Point(134, 0);
            btnCapNhat.Margin = new Padding(0, 0, 8, 0);
            btnCapNhat.MinimumSize = new Size(96, 36);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Padding = new Padding(10, 0, 10, 0);
            btnCapNhat.Size = new Size(118, 36);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnNgungHoatDong
            // 
            btnNgungHoatDong.AutoSize = true;
            btnNgungHoatDong.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNgungHoatDong.Location = new Point(260, 0);
            btnNgungHoatDong.Margin = new Padding(0, 0, 8, 0);
            btnNgungHoatDong.MinimumSize = new Size(96, 36);
            btnNgungHoatDong.Name = "btnNgungHoatDong";
            btnNgungHoatDong.Padding = new Padding(10, 0, 10, 0);
            btnNgungHoatDong.Size = new Size(192, 36);
            btnNgungHoatDong.TabIndex = 2;
            btnNgungHoatDong.Text = "Ngừng hoạt động";
            btnNgungHoatDong.UseVisualStyleBackColor = true;
            btnNgungHoatDong.Click += btnNgungHoatDong_Click;
            // 
            // btnDatLai
            // 
            btnDatLai.AutoSize = true;
            btnDatLai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDatLai.Location = new Point(460, 0);
            btnDatLai.Margin = new Padding(0);
            btnDatLai.MinimumSize = new Size(96, 36);
            btnDatLai.Name = "btnDatLai";
            btnDatLai.Padding = new Padding(10, 0, 10, 0);
            btnDatLai.Size = new Size(96, 36);
            btnDatLai.TabIndex = 3;
            btnDatLai.Text = "Đặt lại";
            btnDatLai.UseVisualStyleBackColor = true;
            btnDatLai.Click += btnDatLai_Click;
            // 
            // flpTieuDeForm
            // 
            flpTieuDeForm.AutoSize = true;
            flpTieuDeForm.Controls.Add(lblTieuDeThongTin);
            flpTieuDeForm.Controls.Add(lblDangChon);
            flpTieuDeForm.Dock = DockStyle.Left;
            flpTieuDeForm.FlowDirection = FlowDirection.TopDown;
            flpTieuDeForm.Location = new Point(0, 0);
            flpTieuDeForm.Name = "flpTieuDeForm";
            flpTieuDeForm.Size = new Size(272, 60);
            flpTieuDeForm.TabIndex = 0;
            flpTieuDeForm.WrapContents = false;
            // 
            // lblTieuDeThongTin
            // 
            lblTieuDeThongTin.AutoSize = true;
            lblTieuDeThongTin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTieuDeThongTin.Location = new Point(0, 0);
            lblTieuDeThongTin.Margin = new Padding(0);
            lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            lblTieuDeThongTin.Size = new Size(272, 32);
            lblTieuDeThongTin.TabIndex = 0;
            lblTieuDeThongTin.Text = "Thông tin nhà cung cấp";
            // 
            // lblDangChon
            // 
            lblDangChon.AutoSize = true;
            lblDangChon.Font = new Font("Segoe UI", 9F);
            lblDangChon.ForeColor = Color.FromArgb(122, 112, 117);
            lblDangChon.Location = new Point(0, 34);
            lblDangChon.Margin = new Padding(0, 2, 0, 0);
            lblDangChon.Name = "lblDangChon";
            lblDangChon.Size = new Size(208, 25);
            lblDangChon.TabIndex = 1;
            lblDangChon.Text = "Chưa chọn nhà cung cấp";
            // 
            // tlpThongTin
            // 
            tlpThongTin.ColumnCount = 3;
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpThongTin.Controls.Add(lblMaNCC, 0, 0);
            tlpThongTin.Controls.Add(lblTenNCC, 1, 0);
            tlpThongTin.Controls.Add(lblSoDienThoai, 2, 0);
            tlpThongTin.Controls.Add(txtMaNCC, 0, 1);
            tlpThongTin.Controls.Add(txtTenNCC, 1, 1);
            tlpThongTin.Controls.Add(txtSoDienThoai, 2, 1);
            tlpThongTin.Controls.Add(lblEmail, 0, 2);
            tlpThongTin.Controls.Add(lblDiaChi, 1, 2);
            tlpThongTin.Controls.Add(lblTrangThai, 2, 2);
            tlpThongTin.Controls.Add(txtEmail, 0, 3);
            tlpThongTin.Controls.Add(txtDiaChi, 1, 3);
            tlpThongTin.Controls.Add(cboTrangThai, 2, 3);
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.Location = new Point(0, 60);
            tlpThongTin.Margin = new Padding(0);
            tlpThongTin.Name = "tlpThongTin";
            tlpThongTin.RowCount = 4;
            tlpThongTin.RowStyles.Add(new RowStyle());
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpThongTin.RowStyles.Add(new RowStyle());
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpThongTin.Size = new Size(1046, 160);
            tlpThongTin.TabIndex = 1;
            // 
            // lblMaNCC
            // 
            lblMaNCC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMaNCC.AutoSize = true;
            lblMaNCC.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblMaNCC.Location = new Point(0, 0);
            lblMaNCC.Margin = new Padding(0, 0, 0, 2);
            lblMaNCC.Name = "lblMaNCC";
            lblMaNCC.Size = new Size(152, 25);
            lblMaNCC.TabIndex = 0;
            lblMaNCC.Text = "Mã nhà cung cấp";
            // 
            // lblTenNCC
            // 
            lblTenNCC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTenNCC.AutoSize = true;
            lblTenNCC.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblTenNCC.Location = new Point(292, 0);
            lblTenNCC.Margin = new Padding(0, 0, 0, 2);
            lblTenNCC.Name = "lblTenNCC";
            lblTenNCC.Size = new Size(168, 25);
            lblTenNCC.TabIndex = 1;
            lblTenNCC.Text = "Tên nhà cung cấp *";
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSoDienThoai.Location = new Point(731, 0);
            lblSoDienThoai.Margin = new Padding(0, 0, 0, 2);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(122, 25);
            lblSoDienThoai.TabIndex = 2;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // txtMaNCC
            // 
            txtMaNCC.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMaNCC.BackColor = Color.FromArgb(244, 238, 241);
            txtMaNCC.Location = new Point(0, 32);
            txtMaNCC.Margin = new Padding(0, 0, 12, 0);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.ReadOnly = true;
            txtMaNCC.Size = new Size(280, 33);
            txtMaNCC.TabIndex = 3;
            txtMaNCC.TabStop = false;
            // 
            // txtTenNCC
            // 
            txtTenNCC.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenNCC.Location = new Point(292, 32);
            txtTenNCC.Margin = new Padding(0, 0, 12, 0);
            txtTenNCC.MaxLength = 150;
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(427, 33);
            txtTenNCC.TabIndex = 4;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSoDienThoai.Location = new Point(731, 32);
            txtSoDienThoai.Margin = new Padding(0);
            txtSoDienThoai.MaxLength = 20;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(315, 33);
            txtSoDienThoai.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(0, 71);
            lblEmail.Margin = new Padding(0, 0, 0, 2);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(56, 25);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // lblDiaChi
            // 
            lblDiaChi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDiaChi.Location = new Point(292, 71);
            lblDiaChi.Margin = new Padding(0, 0, 0, 2);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(67, 25);
            lblDiaChi.TabIndex = 7;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblTrangThai.Location = new Point(731, 71);
            lblTrangThai.Margin = new Padding(0, 0, 0, 2);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(95, 25);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(0, 112);
            txtEmail.Margin = new Padding(0, 0, 12, 0);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(280, 33);
            txtEmail.TabIndex = 9;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChi.Location = new Point(292, 112);
            txtDiaChi.Margin = new Padding(0, 0, 12, 0);
            txtDiaChi.MaxLength = 255;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(427, 33);
            txtDiaChi.TabIndex = 10;
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng hoạt động" });
            cboTrangThai.Location = new Point(731, 112);
            cboTrangThai.Margin = new Padding(0);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(315, 33);
            cboTrangThai.TabIndex = 11;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(tlpDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(24, 464);
            pnlDanhSach.Margin = new Padding(0);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16);
            pnlDanhSach.Size = new Size(1078, 212);
            pnlDanhSach.TabIndex = 3;
            // 
            // tlpDanhSach
            // 
            tlpDanhSach.ColumnCount = 1;
            tlpDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDanhSach.Controls.Add(tlpTieuDeDanhSach, 0, 0);
            tlpDanhSach.Controls.Add(dgvNhaCungCap, 0, 1);
            tlpDanhSach.Controls.Add(lblDaChon, 0, 2);
            tlpDanhSach.Dock = DockStyle.Fill;
            tlpDanhSach.Location = new Point(16, 16);
            tlpDanhSach.Name = "tlpDanhSach";
            tlpDanhSach.RowCount = 3;
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpDanhSach.Size = new Size(1046, 180);
            tlpDanhSach.TabIndex = 0;
            // 
            // tlpTieuDeDanhSach
            // 
            tlpTieuDeDanhSach.ColumnCount = 2;
            tlpTieuDeDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTieuDeDanhSach.ColumnStyles.Add(new ColumnStyle());
            tlpTieuDeDanhSach.Controls.Add(lblTieuDeDanhSach, 0, 0);
            tlpTieuDeDanhSach.Controls.Add(lblSoLuong, 1, 0);
            tlpTieuDeDanhSach.Dock = DockStyle.Fill;
            tlpTieuDeDanhSach.Location = new Point(0, 0);
            tlpTieuDeDanhSach.Margin = new Padding(0);
            tlpTieuDeDanhSach.Name = "tlpTieuDeDanhSach";
            tlpTieuDeDanhSach.RowCount = 1;
            tlpTieuDeDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTieuDeDanhSach.Size = new Size(1046, 40);
            tlpTieuDeDanhSach.TabIndex = 0;
            // 
            // lblTieuDeDanhSach
            // 
            lblTieuDeDanhSach.Anchor = AnchorStyles.Left;
            lblTieuDeDanhSach.AutoSize = true;
            lblTieuDeDanhSach.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTieuDeDanhSach.Location = new Point(0, 4);
            lblTieuDeDanhSach.Margin = new Padding(0);
            lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
            lblTieuDeDanhSach.Size = new Size(280, 32);
            lblTieuDeDanhSach.TabIndex = 0;
            lblTieuDeDanhSach.Text = "Danh sách nhà cung cấp";
            // 
            // lblSoLuong
            // 
            lblSoLuong.Anchor = AnchorStyles.Right;
            lblSoLuong.AutoSize = true;
            lblSoLuong.ForeColor = Color.FromArgb(122, 112, 117);
            lblSoLuong.Location = new Point(905, 7);
            lblSoLuong.Margin = new Padding(0);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(141, 25);
            lblSoLuong.TabIndex = 1;
            lblSoLuong.Text = "0 nhà cung cấp";
            // 
            // dgvNhaCungCap
            // 
            dgvNhaCungCap.AllowUserToAddRows = false;
            dgvNhaCungCap.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 220, 229);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(57, 49, 58);
            dgvNhaCungCap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 220, 229);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(57, 49, 58);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(118, 85, 104);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvNhaCungCap.ColumnHeadersHeight = 38;
            dgvNhaCungCap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNhaCungCap.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colSdt, colEmail, colDiaChi, colTrangThai });
            dgvNhaCungCap.Dock = DockStyle.Fill;
            dgvNhaCungCap.GridColor = Color.FromArgb(234, 226, 231);
            dgvNhaCungCap.Location = new Point(0, 40);
            dgvNhaCungCap.Margin = new Padding(0);
            dgvNhaCungCap.Name = "dgvNhaCungCap";
            dgvNhaCungCap.ReadOnly = true;
            dgvNhaCungCap.RowHeadersVisible = false;
            dgvNhaCungCap.RowHeadersWidth = 36;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.Size = new Size(1046, 112);
            dgvNhaCungCap.TabIndex = 1;
            // 
            // colMa
            // 
            colMa.DataPropertyName = "MaNhaCungCap";
            colMa.FillWeight = 12F;
            colMa.HeaderText = "Mã NCC";
            colMa.MinimumWidth = 8;
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.DataPropertyName = "TenNhaCungCap";
            colTen.FillWeight = 24F;
            colTen.HeaderText = "Tên nhà cung cấp";
            colTen.MinimumWidth = 8;
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colSdt
            // 
            colSdt.DataPropertyName = "Sdt";
            colSdt.FillWeight = 14F;
            colSdt.HeaderText = "Số điện thoại";
            colSdt.MinimumWidth = 8;
            colSdt.Name = "colSdt";
            colSdt.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 20F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 8;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colDiaChi
            // 
            colDiaChi.DataPropertyName = "DiaChi";
            colDiaChi.FillWeight = 30F;
            colDiaChi.HeaderText = "Địa chỉ";
            colDiaChi.MinimumWidth = 8;
            colDiaChi.Name = "colDiaChi";
            colDiaChi.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.FillWeight = 16F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 8;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // lblDaChon
            // 
            lblDaChon.Anchor = AnchorStyles.Left;
            lblDaChon.AutoSize = true;
            lblDaChon.ForeColor = Color.FromArgb(122, 112, 117);
            lblDaChon.Location = new Point(0, 153);
            lblDaChon.Margin = new Padding(0);
            lblDaChon.Name = "lblDaChon";
            lblDaChon.Size = new Size(189, 25);
            lblDaChon.TabIndex = 2;
            lblDaChon.Text = "Chưa chọn dòng nào";
            // 
            // errLoi
            // 
            errLoi.ContainerControl = this;
            // 
            // ucSuppliers
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(253, 245, 248);
            Controls.Add(tlpGoc);
            Font = new Font("Segoe UI", 9.5F);
            Name = "ucSuppliers";
            Size = new Size(1126, 700);
            tlpGoc.ResumeLayout(false);
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            pnlTraCuu.ResumeLayout(false);
            tlpTraCuu.ResumeLayout(false);
            tlpTraCuu.PerformLayout();
            pnlThongTin.ResumeLayout(false);
            tlpFormGoc.ResumeLayout(false);
            pnlHangNut.ResumeLayout(false);
            pnlHangNut.PerformLayout();
            flpNutThaoTac.ResumeLayout(false);
            flpNutThaoTac.PerformLayout();
            flpTieuDeForm.ResumeLayout(false);
            flpTieuDeForm.PerformLayout();
            tlpThongTin.ResumeLayout(false);
            tlpThongTin.PerformLayout();
            pnlDanhSach.ResumeLayout(false);
            tlpDanhSach.ResumeLayout(false);
            tlpDanhSach.PerformLayout();
            tlpTieuDeDanhSach.ResumeLayout(false);
            tlpTieuDeDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)errLoi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Panel pnlTraCuu;
        private System.Windows.Forms.TableLayoutPanel tlpTraCuu;
        private System.Windows.Forms.Label lblTraCuu;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienThiTatCa;
        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.TableLayoutPanel tlpFormGoc;
        private System.Windows.Forms.Panel pnlHangNut;
        private System.Windows.Forms.FlowLayoutPanel flpTieuDeForm;
        private System.Windows.Forms.Label lblTieuDeThongTin;
        private System.Windows.Forms.Label lblDangChon;
        private System.Windows.Forms.FlowLayoutPanel flpNutThaoTac;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnNgungHoatDong;
        private System.Windows.Forms.Button btnDatLai;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Label lblMaNCC;
        private System.Windows.Forms.Label lblTenNCC;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.TextBox txtTenNCC;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.TableLayoutPanel tlpDanhSach;
        private System.Windows.Forms.TableLayoutPanel tlpTieuDeDanhSach;
        private System.Windows.Forms.Label lblTieuDeDanhSach;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.DataGridView dgvNhaCungCap;
        private System.Windows.Forms.Label lblDaChon;
        private System.Windows.Forms.ErrorProvider errLoi;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colSdt;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colDiaChi;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}

