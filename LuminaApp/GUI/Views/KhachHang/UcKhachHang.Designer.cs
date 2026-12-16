using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.KhachHang
{
    partial class UcKhachHang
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
            lblTieuDe = new Label();
            lblMoTa = new Label();
            cardTim = new RoundedPanel();
            tlpTim = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            btnTim = new RoundedButton();
            btnTatCa = new RoundedButton();
            tlpThan = new TableLayoutPanel();
            cardDanhSach = new RoundedPanel();
            tlpDanhSach = new TableLayoutPanel();
            lblDanhSach = new Label();
            grid = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colSdt = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            lblDem = new Label();
            cardForm = new RoundedPanel();
            tlpForm = new TableLayoutPanel();
            lblThongTin = new Label();
            tlpTruong = new TableLayoutPanel();
            lblTen = new Label();
            pnlTen = new RoundedPanel();
            txtTen = new TextBox();
            lblSdt = new Label();
            pnlSdt = new RoundedPanel();
            txtSdt = new TextBox();
            lblEmail = new Label();
            pnlEmail = new RoundedPanel();
            txtEmail = new TextBox();
            lblDiaChi = new Label();
            pnlDiaChi = new RoundedPanel();
            txtDiaChi = new TextBox();
            btnLichSu = new RoundedButton();
            flpNut = new FlowLayoutPanel();
            btnThem = new RoundedButton();
            btnCapNhat = new RoundedButton();
            btnXoa = new RoundedButton();
            btnDatLai = new RoundedButton();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardTim.SuspendLayout();
            tlpTim.SuspendLayout();
            pnlTim.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDanhSach.SuspendLayout();
            tlpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            cardForm.SuspendLayout();
            tlpForm.SuspendLayout();
            tlpTruong.SuspendLayout();
            pnlTen.SuspendLayout();
            pnlSdt.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlDiaChi.SuspendLayout();
            flpNut.SuspendLayout();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.ColumnCount = 1;
            tlpGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(cardTim, 0, 1);
            tlpGoc.Controls.Add(tlpThan, 0, 2);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.MinimumSize = new Size(900, 612);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(24, 16, 24, 16);
            tlpGoc.RowCount = 3;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.TabIndex = 0;
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Controls.Add(lblTieuDe);
            pnlDau.Controls.Add(lblMoTa);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Name = "pnlDau";
            pnlDau.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.FromArgb(253, 246, 248);
            lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "Quản lý khách hàng";
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.BackColor = Color.FromArgb(253, 246, 248);
            lblMoTa.Font = new Font("Segoe UI", 10F);
            lblMoTa.ForeColor = Color.FromArgb(122, 122, 133);
            lblMoTa.Location = new Point(0, 46);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "";
            // 
            // cardTim
            // 
            cardTim.BackColor = Color.FromArgb(253, 246, 248);
            cardTim.BorderColor = Color.FromArgb(243, 220, 227);
            cardTim.Controls.Add(tlpTim);
            cardTim.Dock = DockStyle.Fill;
            cardTim.FillColor = Color.White;
            cardTim.Margin = new Padding(0, 0, 0, 12);
            cardTim.Name = "cardTim";
            cardTim.Radius = 8;
            cardTim.TabIndex = 1;
            // 
            // tlpTim
            // 
            tlpTim.BackColor = Color.White;
            tlpTim.ColumnCount = 3;
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpTim.Controls.Add(pnlTim, 0, 0);
            tlpTim.Controls.Add(btnTim, 1, 0);
            tlpTim.Controls.Add(btnTatCa, 2, 0);
            tlpTim.Dock = DockStyle.Fill;
            tlpTim.Name = "tlpTim";
            tlpTim.Padding = new Padding(12, 10, 12, 10);
            tlpTim.RowCount = 1;
            tlpTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTim.TabIndex = 0;
            // 
            // pnlTim
            // 
            pnlTim.BackColor = Color.White;
            pnlTim.BorderColor = Color.FromArgb(243, 220, 227);
            pnlTim.Controls.Add(txtTim);
            pnlTim.Dock = DockStyle.Fill;
            pnlTim.FillColor = Color.White;
            pnlTim.Margin = new Padding(0, 0, 10, 0);
            pnlTim.Name = "pnlTim";
            pnlTim.Radius = 6;
            pnlTim.TabIndex = 0;
            // 
            // txtTim
            // 
            txtTim.BackColor = Color.White;
            txtTim.BorderStyle = BorderStyle.None;
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Location = new Point(10, 12);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Nhập tên, mã hoặc số điện thoại...";
            txtTim.Size = new Size(400, 19);
            txtTim.TabIndex = 0;
            // 
            // btnTim
            // 
            btnTim.Dock = DockStyle.Fill;
            btnTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTim.Margin = new Padding(0, 0, 10, 0);
            btnTim.Name = "btnTim";
            btnTim.Radius = 8;
            btnTim.TabIndex = 1;
            btnTim.Text = "Tìm kiếm";
            // 
            // btnTatCa
            // 
            btnTatCa.BorderColor = Color.FromArgb(226, 191, 204);
            btnTatCa.Dock = DockStyle.Fill;
            btnTatCa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTatCa.ForeColor = Color.FromArgb(43, 43, 51);
            btnTatCa.HoverColor = Color.FromArgb(253, 241, 244);
            btnTatCa.Margin = new Padding(0);
            btnTatCa.Name = "btnTatCa";
            btnTatCa.NormalColor = Color.White;
            btnTatCa.Radius = 8;
            btnTatCa.TabIndex = 2;
            btnTatCa.Text = "Hiển thị tất cả";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.FromArgb(253, 246, 248);
            tlpThan.ColumnCount = 2;
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpThan.Controls.Add(cardDanhSach, 0, 0);
            tlpThan.Controls.Add(cardForm, 1, 0);
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.Name = "tlpThan";
            tlpThan.RowCount = 1;
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThan.TabIndex = 2;
            // 
            // cardDanhSach
            // 
            cardDanhSach.BackColor = Color.FromArgb(253, 246, 248);
            cardDanhSach.BorderColor = Color.FromArgb(243, 220, 227);
            cardDanhSach.Controls.Add(tlpDanhSach);
            cardDanhSach.Dock = DockStyle.Fill;
            cardDanhSach.FillColor = Color.White;
            cardDanhSach.Margin = new Padding(0, 0, 14, 0);
            cardDanhSach.Name = "cardDanhSach";
            cardDanhSach.Radius = 8;
            cardDanhSach.TabIndex = 0;
            // 
            // tlpDanhSach
            // 
            tlpDanhSach.BackColor = Color.White;
            tlpDanhSach.ColumnCount = 1;
            tlpDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDanhSach.Controls.Add(lblDanhSach, 0, 0);
            tlpDanhSach.Controls.Add(grid, 0, 1);
            tlpDanhSach.Controls.Add(lblDem, 0, 2);
            tlpDanhSach.Dock = DockStyle.Fill;
            tlpDanhSach.Name = "tlpDanhSach";
            tlpDanhSach.Padding = new Padding(16, 12, 16, 10);
            tlpDanhSach.RowCount = 3;
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpDanhSach.TabIndex = 0;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.BackColor = Color.White;
            lblDanhSach.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(43, 43, 51);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Text = "Danh sách khách hàng";
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colSdt, colEmail, colDiaChi });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.TabIndex = 1;
            // 
            // colMa
            // 
            colMa.FillWeight = 11F;
            colMa.HeaderText = "Mã KH";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 21F;
            colTen.HeaderText = "Họ và tên";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colSdt
            // 
            colSdt.FillWeight = 16F;
            colSdt.HeaderText = "Điện thoại";
            colSdt.Name = "colSdt";
            colSdt.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.FillWeight = 24F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colDiaChi
            // 
            colDiaChi.FillWeight = 28F;
            colDiaChi.HeaderText = "Địa chỉ";
            colDiaChi.Name = "colDiaChi";
            colDiaChi.ReadOnly = true;
            // 
            // lblDem
            // 
            lblDem.BackColor = Color.White;
            lblDem.Dock = DockStyle.Fill;
            lblDem.Font = new Font("Segoe UI", 8.5F);
            lblDem.ForeColor = Color.FromArgb(122, 122, 133);
            lblDem.Name = "lblDem";
            lblDem.Text = "0 khách hàng";
            lblDem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardForm
            // 
            cardForm.BackColor = Color.FromArgb(253, 246, 248);
            cardForm.BorderColor = Color.FromArgb(243, 220, 227);
            cardForm.Controls.Add(tlpForm);
            cardForm.Dock = DockStyle.Fill;
            cardForm.FillColor = Color.White;
            cardForm.Margin = new Padding(0);
            cardForm.Name = "cardForm";
            cardForm.Radius = 8;
            cardForm.TabIndex = 1;
            // 
            // tlpForm
            // 
            tlpForm.BackColor = Color.White;
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblThongTin, 0, 0);
            tlpForm.Controls.Add(tlpTruong, 0, 1);
            tlpForm.Controls.Add(btnLichSu, 0, 2);
            tlpForm.Controls.Add(flpNut, 0, 3);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Name = "tlpForm";
            tlpForm.Padding = new Padding(16, 12, 16, 14);
            tlpForm.RowCount = 4;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 296F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpForm.TabIndex = 0;
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.BackColor = Color.White;
            lblThongTin.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblThongTin.ForeColor = Color.FromArgb(43, 43, 51);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Text = "Thông tin khách hàng";
            // 
            // tlpTruong
            // 
            tlpTruong.BackColor = Color.White;
            tlpTruong.ColumnCount = 1;
            tlpTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTruong.Controls.Add(lblTen, 0, 0);
            tlpTruong.Controls.Add(pnlTen, 0, 1);
            tlpTruong.Controls.Add(lblSdt, 0, 2);
            tlpTruong.Controls.Add(pnlSdt, 0, 3);
            tlpTruong.Controls.Add(lblEmail, 0, 4);
            tlpTruong.Controls.Add(pnlEmail, 0, 5);
            tlpTruong.Controls.Add(lblDiaChi, 0, 6);
            tlpTruong.Controls.Add(pnlDiaChi, 0, 7);
            tlpTruong.Dock = DockStyle.Fill;
            tlpTruong.Name = "tlpTruong";
            tlpTruong.RowCount = 8;
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTruong.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTen.AutoSize = true;
            lblTen.BackColor = Color.White;
            lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTen.ForeColor = Color.FromArgb(43, 43, 51);
            lblTen.Margin = new Padding(0, 0, 0, 3);
            lblTen.Name = "lblTen";
            lblTen.Text = "Họ và tên *";
            // 
            // pnlTen
            // 
            pnlTen.BackColor = Color.White;
            pnlTen.BorderColor = Color.FromArgb(243, 220, 227);
            pnlTen.Controls.Add(txtTen);
            pnlTen.Dock = DockStyle.Fill;
            pnlTen.FillColor = Color.White;
            pnlTen.Margin = new Padding(0, 0, 0, 6);
            pnlTen.Name = "pnlTen";
            pnlTen.Radius = 6;
            // 
            // txtTen
            // 
            txtTen.BackColor = Color.White;
            txtTen.BorderStyle = BorderStyle.None;
            txtTen.Font = new Font("Segoe UI", 10F);
            txtTen.Location = new Point(10, 12);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(260, 19);
            txtTen.TabIndex = 0;
            // 
            // lblSdt
            // 
            lblSdt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSdt.AutoSize = true;
            lblSdt.BackColor = Color.White;
            lblSdt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSdt.ForeColor = Color.FromArgb(43, 43, 51);
            lblSdt.Margin = new Padding(0, 0, 0, 3);
            lblSdt.Name = "lblSdt";
            lblSdt.Text = "Số điện thoại *";
            // 
            // pnlSdt
            // 
            pnlSdt.BackColor = Color.White;
            pnlSdt.BorderColor = Color.FromArgb(243, 220, 227);
            pnlSdt.Controls.Add(txtSdt);
            pnlSdt.Dock = DockStyle.Fill;
            pnlSdt.FillColor = Color.White;
            pnlSdt.Margin = new Padding(0, 0, 0, 6);
            pnlSdt.Name = "pnlSdt";
            pnlSdt.Radius = 6;
            // 
            // txtSdt
            // 
            txtSdt.BackColor = Color.White;
            txtSdt.BorderStyle = BorderStyle.None;
            txtSdt.Font = new Font("Segoe UI", 10F);
            txtSdt.Location = new Point(10, 12);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(260, 19);
            txtSdt.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.White;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(43, 43, 51);
            lblEmail.Margin = new Padding(0, 0, 0, 3);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            // 
            // pnlEmail
            // 
            pnlEmail.BackColor = Color.White;
            pnlEmail.BorderColor = Color.FromArgb(243, 220, 227);
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.Dock = DockStyle.Fill;
            pnlEmail.FillColor = Color.White;
            pnlEmail.Margin = new Padding(0, 0, 0, 6);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Radius = 6;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(10, 12);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(260, 19);
            txtEmail.TabIndex = 0;
            // 
            // lblDiaChi
            // 
            lblDiaChi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDiaChi.AutoSize = true;
            lblDiaChi.BackColor = Color.White;
            lblDiaChi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiaChi.ForeColor = Color.FromArgb(43, 43, 51);
            lblDiaChi.Margin = new Padding(0, 0, 0, 3);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Text = "Địa chỉ";
            // 
            // pnlDiaChi
            // 
            pnlDiaChi.BackColor = Color.White;
            pnlDiaChi.BorderColor = Color.FromArgb(243, 220, 227);
            pnlDiaChi.Controls.Add(txtDiaChi);
            pnlDiaChi.Dock = DockStyle.Fill;
            pnlDiaChi.FillColor = Color.White;
            pnlDiaChi.Margin = new Padding(0, 0, 0, 6);
            pnlDiaChi.Name = "pnlDiaChi";
            pnlDiaChi.Radius = 6;
            // 
            // txtDiaChi
            // 
            txtDiaChi.BackColor = Color.White;
            txtDiaChi.BorderStyle = BorderStyle.None;
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(10, 12);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(260, 19);
            txtDiaChi.TabIndex = 0;
            // 
            // btnLichSu
            // 
            btnLichSu.BorderColor = Color.FromArgb(226, 191, 204);
            btnLichSu.Dock = DockStyle.Fill;
            btnLichSu.Enabled = false;
            btnLichSu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLichSu.ForeColor = Color.FromArgb(43, 43, 51);
            btnLichSu.HoverColor = Color.FromArgb(253, 241, 244);
            btnLichSu.Margin = new Padding(0, 4, 0, 8);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.NormalColor = Color.White;
            btnLichSu.Radius = 8;
            btnLichSu.TabIndex = 2;
            btnLichSu.Text = "Xem lịch sử mua hàng";
            // 
            // flpNut
            // 
            flpNut.BackColor = Color.White;
            flpNut.Controls.Add(btnThem);
            flpNut.Controls.Add(btnCapNhat);
            flpNut.Controls.Add(btnXoa);
            flpNut.Controls.Add(btnDatLai);
            flpNut.Dock = DockStyle.Fill;
            flpNut.FlowDirection = FlowDirection.RightToLeft;
            flpNut.Name = "flpNut";
            flpNut.Padding = new Padding(0, 6, 0, 0);
            flpNut.TabIndex = 3;
            flpNut.WrapContents = false;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.Margin = new Padding(0);
            btnThem.Name = "btnThem";
            btnThem.Radius = 8;
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm mới";
            // 
            // btnCapNhat
            // 
            btnCapNhat.BorderColor = Color.FromArgb(226, 191, 204);
            btnCapNhat.Enabled = false;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.FromArgb(43, 43, 51);
            btnCapNhat.HoverColor = Color.FromArgb(253, 241, 244);
            btnCapNhat.Margin = new Padding(0, 0, 10, 0);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.NormalColor = Color.White;
            btnCapNhat.Radius = 8;
            btnCapNhat.Size = new Size(110, 40);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật";
            // 
            // btnXoa
            // 
            btnXoa.BorderColor = Color.FromArgb(226, 191, 204);
            btnXoa.Enabled = false;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.FromArgb(180, 35, 24);
            btnXoa.HoverColor = Color.FromArgb(253, 241, 244);
            btnXoa.Margin = new Padding(0, 0, 10, 0);
            btnXoa.Name = "btnXoa";
            btnXoa.NormalColor = Color.White;
            btnXoa.Radius = 8;
            btnXoa.Size = new Size(90, 40);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            // 
            // btnDatLai
            // 
            btnDatLai.BorderColor = Color.FromArgb(226, 191, 204);
            btnDatLai.Enabled = false;
            btnDatLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDatLai.ForeColor = Color.FromArgb(43, 43, 51);
            btnDatLai.HoverColor = Color.FromArgb(253, 241, 244);
            btnDatLai.Margin = new Padding(0, 0, 10, 0);
            btnDatLai.Name = "btnDatLai";
            btnDatLai.NormalColor = Color.White;
            btnDatLai.Radius = 8;
            btnDatLai.Size = new Size(90, 40);
            btnDatLai.TabIndex = 3;
            btnDatLai.Text = "Đặt lại";
            // 
            // UcKhachHang
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcKhachHang";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            pnlDau.PerformLayout();
            cardTim.ResumeLayout(false);
            tlpTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlTim.PerformLayout();
            tlpThan.ResumeLayout(false);
            cardDanhSach.ResumeLayout(false);
            tlpDanhSach.ResumeLayout(false);
            tlpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            cardForm.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            tlpTruong.ResumeLayout(false);
            tlpTruong.PerformLayout();
            pnlTen.ResumeLayout(false);
            pnlTen.PerformLayout();
            pnlSdt.ResumeLayout(false);
            pnlSdt.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlDiaChi.ResumeLayout(false);
            pnlDiaChi.PerformLayout();
            flpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpTim, tlpThan, tlpDanhSach, tlpForm, tlpTruong;
        private Panel pnlDau;
        private Label lblTieuDe, lblMoTa, lblDanhSach, lblDem, lblThongTin, lblTen, lblSdt, lblEmail, lblDiaChi;
        private RoundedPanel cardTim, pnlTim, cardDanhSach, cardForm, pnlTen, pnlSdt, pnlEmail, pnlDiaChi;
        private TextBox txtTim, txtTen, txtSdt, txtEmail, txtDiaChi;
        private RoundedButton btnTim, btnTatCa, btnLichSu, btnThem, btnCapNhat, btnXoa, btnDatLai;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colMa, colTen, colSdt, colEmail, colDiaChi;
        private FlowLayoutPanel flpNut;
    }
}
