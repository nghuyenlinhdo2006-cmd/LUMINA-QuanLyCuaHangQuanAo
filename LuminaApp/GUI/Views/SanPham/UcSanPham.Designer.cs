using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.SanPham
{
    partial class UcSanPham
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
            lblQuanLySanPham = new Label();
            lblTraCuuMauChinhSuaSanPh = new Label();
            cardTim = new RoundedPanel();
            tlpTim = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            pnlThuongHieuLoc = new RoundedPanel();
            cboThuongHieuLoc = new ComboBox();
            pnlTrangThai = new RoundedPanel();
            cboTrangThai = new ComboBox();
            btnTimKiem = new RoundedButton();
            tlpThan = new TableLayoutPanel();
            cardDanhSach = new RoundedPanel();
            tlpDanhSach = new TableLayoutPanel();
            pnlDauDanhSach = new Panel();
            lblTieuDeDS = new Label();
            lblPhuDS = new Label();
            grid = new DataGridView();
            flpNutDanhSach = new FlowLayoutPanel();
            btnNgung = new RoundedButton();
            btnXoa = new RoundedButton();
            btnThem = new RoundedButton();
            cardThongTin = new RoundedPanel();
            tlpThongTin = new TableLayoutPanel();
            lblThongTinSanPham = new Label();
            tlpForm = new TableLayoutPanel();
            lblMaSanPham = new Label();
            lblThuongHieu = new Label();
            pnlMa = new RoundedPanel();
            txtMa = new TextBox();
            pnlThuongHieu = new RoundedPanel();
            cboThuongHieu = new ComboBox();
            txtThuongHieu = new TextBox();
            btnBoChon = new RoundedButton();
            lblTenSanPham = new Label();
            lblGiaBan = new Label();
            pnlTen = new RoundedPanel();
            txtTen = new TextBox();
            pnlGia = new RoundedPanel();
            txtGia = new TextBox();
            lblBienThe = new Label();
            gridBT = new DataGridView();
            flpNutLuu = new FlowLayoutPanel();
            btnLuu = new RoundedButton();
            btnThemBT = new RoundedButton();
            btnSuaGia = new RoundedButton();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colTH = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colSoBT = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            colMau = new DataGridViewTextBoxColumn();
            colCo = new DataGridViewTextBoxColumn();
            colTon = new DataGridViewTextBoxColumn();
            colGB = new DataGridViewTextBoxColumn();
            colGN = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardTim.SuspendLayout();
            tlpTim.SuspendLayout();
            pnlTim.SuspendLayout();
            pnlThuongHieuLoc.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDanhSach.SuspendLayout();
            tlpDanhSach.SuspendLayout();
            pnlDauDanhSach.SuspendLayout();
            flpNutDanhSach.SuspendLayout();
            cardThongTin.SuspendLayout();
            tlpThongTin.SuspendLayout();
            tlpForm.SuspendLayout();
            pnlMa.SuspendLayout();
            pnlThuongHieu.SuspendLayout();
            pnlTen.SuspendLayout();
            pnlGia.SuspendLayout();
            flpNutLuu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridBT).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 3;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(cardTim, 0, 1);
            tlpGoc.Controls.Add(tlpThan, 0, 2);
            tlpGoc.MinimumSize = new Size(980, 632);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblQuanLySanPham);
            pnlDau.Controls.Add(lblTraCuuMauChinhSuaSanPh);
            pnlDau.Name = "pnlDau";
            // 
            // lblQuanLySanPham
            // 
            lblQuanLySanPham.AutoSize = true;
            lblQuanLySanPham.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLySanPham.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLySanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLySanPham.Name = "lblQuanLySanPham";
            lblQuanLySanPham.Location = new Point(0, 0);
            lblQuanLySanPham.Text = "Quản lý sản phẩm";
            // 
            // lblTraCuuMauChinhSuaSanPh
            // 
            lblTraCuuMauChinhSuaSanPh.AutoSize = true;
            lblTraCuuMauChinhSuaSanPh.BackColor = Color.FromArgb(253, 246, 248);
            lblTraCuuMauChinhSuaSanPh.Font = new Font("Segoe UI", 10F);
            lblTraCuuMauChinhSuaSanPh.ForeColor = Color.FromArgb(122, 122, 133);
            lblTraCuuMauChinhSuaSanPh.Name = "lblTraCuuMauChinhSuaSanPh";
            lblTraCuuMauChinhSuaSanPh.Location = new Point(0, 38);
            lblTraCuuMauChinhSuaSanPh.Text = "";
            // 
            // cardTim
            // 
            cardTim.BackColor = Color.FromArgb(253, 246, 248);
            cardTim.Radius = 8;
            cardTim.Dock = DockStyle.Fill;
            cardTim.Controls.Add(tlpTim);
            cardTim.Margin = new Padding(0, 0, 0, 10);
            cardTim.Name = "cardTim";
            // 
            // tlpTim
            // 
            tlpTim.BackColor = Color.White;
            tlpTim.Dock = DockStyle.Fill;
            tlpTim.ColumnCount = 5;
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTim.RowCount = 1;
            tlpTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTim.Controls.Add(pnlTim, 0, 0);
            tlpTim.Controls.Add(pnlThuongHieuLoc, 1, 0);
            tlpTim.Controls.Add(pnlTrangThai, 2, 0);
            tlpTim.Controls.Add(btnTimKiem, 3, 0);
            tlpTim.Name = "tlpTim";
            tlpTim.Padding = new Padding(10, 8, 10, 8);
            // 
            // pnlTim
            // 
            pnlTim.BackColor = Color.White;
            pnlTim.Dock = DockStyle.Fill;
            pnlTim.Controls.Add(txtTim);
            pnlTim.Margin = new Padding(0, 0, 8, 0);
            pnlTim.Name = "pnlTim";
            // 
            // txtTim
            // 
            txtTim.BackColor = Color.White;
            txtTim.BorderStyle = BorderStyle.None;
            txtTim.PlaceholderText = "Nhập mã hoặc tên sản phẩm...";
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Name = "txtTim";
            txtTim.Location = new Point(8, 14);
            txtTim.Size = new Size(306, 18);
            // 
            // pnlThuongHieuLoc
            // 
            pnlThuongHieuLoc.BackColor = Color.White;
            pnlThuongHieuLoc.Dock = DockStyle.Fill;
            pnlThuongHieuLoc.Controls.Add(cboThuongHieuLoc);
            pnlThuongHieuLoc.Margin = new Padding(0, 0, 8, 0);
            pnlThuongHieuLoc.Name = "pnlThuongHieuLoc";
            // 
            // cboThuongHieuLoc
            // 
            cboThuongHieuLoc.BackColor = Color.White;
            cboThuongHieuLoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuongHieuLoc.Font = new Font("Segoe UI", 10F);
            cboThuongHieuLoc.Name = "cboThuongHieuLoc";
            cboThuongHieuLoc.Location = new Point(8, 10);
            cboThuongHieuLoc.Size = new Size(156, 25);
            // 
            // pnlTrangThai
            // 
            pnlTrangThai.BackColor = Color.White;
            pnlTrangThai.Dock = DockStyle.Fill;
            pnlTrangThai.Controls.Add(cboTrangThai);
            pnlTrangThai.Margin = new Padding(0, 0, 8, 0);
            pnlTrangThai.Name = "pnlTrangThai";
            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = Color.White;
            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Đang bán", "Ngừng bán" });
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Location = new Point(8, 10);
            cboTrangThai.Size = new Size(156, 25);
            cboTrangThai.Text = "Mọi trạng thái";
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.Radius = 8;
            btnTimKiem.Dock = DockStyle.Fill;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.Margin = new Padding(0, 0, 0, 0);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Text = "Tìm kiếm";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.FromArgb(253, 246, 248);
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.ColumnCount = 2;
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpThan.RowCount = 1;
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThan.Controls.Add(cardDanhSach, 0, 0);
            tlpThan.Controls.Add(cardThongTin, 1, 0);
            tlpThan.Name = "tlpThan";
            // 
            // cardDanhSach
            // 
            cardDanhSach.BackColor = Color.FromArgb(253, 246, 248);
            cardDanhSach.Radius = 8;
            cardDanhSach.Dock = DockStyle.Fill;
            cardDanhSach.Controls.Add(tlpDanhSach);
            cardDanhSach.Margin = new Padding(0, 0, 11, 0);
            cardDanhSach.Name = "cardDanhSach";
            // 
            // tlpDanhSach
            // 
            tlpDanhSach.BackColor = Color.White;
            tlpDanhSach.Dock = DockStyle.Fill;
            tlpDanhSach.ColumnCount = 1;
            tlpDanhSach.RowCount = 3;
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpDanhSach.Controls.Add(pnlDauDanhSach, 0, 0);
            tlpDanhSach.Controls.Add(grid, 0, 1);
            tlpDanhSach.Controls.Add(flpNutDanhSach, 0, 2);
            tlpDanhSach.Name = "tlpDanhSach";
            tlpDanhSach.Padding = new Padding(13, 10, 13, 11);
            // 
            // pnlDauDanhSach
            // 
            pnlDauDanhSach.BackColor = Color.White;
            pnlDauDanhSach.Dock = DockStyle.Fill;
            pnlDauDanhSach.Controls.Add(lblTieuDeDS);
            pnlDauDanhSach.Controls.Add(lblPhuDS);
            pnlDauDanhSach.Name = "pnlDauDanhSach";
            // 
            // lblTieuDeDS
            // 
            lblTieuDeDS.AutoSize = true;
            lblTieuDeDS.BackColor = Color.White;
            lblTieuDeDS.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTieuDeDS.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeDS.Name = "lblTieuDeDS";
            lblTieuDeDS.Location = new Point(0, 0);
            lblTieuDeDS.Text = "Danh sách sản phẩm";
            // 
            // lblPhuDS
            // 
            lblPhuDS.AutoSize = true;
            lblPhuDS.BackColor = Color.White;
            lblPhuDS.Font = new Font("Segoe UI", 8.5F);
            lblPhuDS.ForeColor = Color.FromArgb(122, 122, 133);
            lblPhuDS.Name = "lblPhuDS";
            lblPhuDS.Location = new Point(0, 23);
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colTH, colGia, colSoBT, colTT });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // flpNutDanhSach
            // 
            flpNutDanhSach.BackColor = Color.White;
            flpNutDanhSach.Dock = DockStyle.Fill;
            flpNutDanhSach.FlowDirection = FlowDirection.RightToLeft;
            flpNutDanhSach.WrapContents = false;
            flpNutDanhSach.Controls.Add(btnXoa);
            flpNutDanhSach.Controls.Add(btnNgung);
            flpNutDanhSach.Controls.Add(btnThem);
            flpNutDanhSach.Controls.Add(btnBoChon);
            flpNutDanhSach.Name = "flpNutDanhSach";
            flpNutDanhSach.Padding = new Padding(0, 10, 0, 0);
            // 
            // btnBoChon
            // 
            btnBoChon.BackColor = Color.White;
            btnBoChon.BorderColor = Color.FromArgb(226, 191, 204);
            btnBoChon.NormalColor = Color.White;
            btnBoChon.HoverColor = Color.FromArgb(253, 241, 244);
            btnBoChon.Radius = 8;
            btnBoChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBoChon.ForeColor = Color.FromArgb(43, 43, 51);
            btnBoChon.Margin = new Padding(0, 0, 10, 0);
            btnBoChon.Name = "btnBoChon";
            btnBoChon.Size = new Size(96, 40);
            btnBoChon.Text = "Bỏ chọn";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.White;
            btnXoa.BorderColor = Color.FromArgb(226, 191, 204);
            btnXoa.NormalColor = Color.White;
            btnXoa.HoverColor = Color.FromArgb(253, 241, 244);
            btnXoa.Radius = 8;
            btnXoa.Enabled = false;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.FromArgb(200, 55, 55);
            btnXoa.Margin = new Padding(0, 0, 0, 0);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(84, 40);
            btnXoa.Text = "Xóa";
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
            btnNgung.Margin = new Padding(0, 0, 10, 0);
            btnNgung.Name = "btnNgung";
            btnNgung.Size = new Size(116, 40);
            btnNgung.Text = "Ngừng bán";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Radius = 8;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.Margin = new Padding(0, 0, 10, 0);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(116, 40);
            btnThem.Text = "Thêm mới";
            // 
            // cardThongTin
            // 
            cardThongTin.BackColor = Color.FromArgb(253, 246, 248);
            cardThongTin.Radius = 8;
            cardThongTin.Dock = DockStyle.Fill;
            cardThongTin.Controls.Add(tlpThongTin);
            cardThongTin.Margin = new Padding(0, 0, 0, 0);
            cardThongTin.Name = "cardThongTin";
            // 
            // tlpThongTin
            // 
            tlpThongTin.BackColor = Color.White;
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.ColumnCount = 1;
            tlpThongTin.RowCount = 5;
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpThongTin.Controls.Add(lblThongTinSanPham, 0, 0);
            tlpThongTin.Controls.Add(tlpForm, 0, 1);
            tlpThongTin.Controls.Add(lblBienThe, 0, 2);
            tlpThongTin.Controls.Add(gridBT, 0, 3);
            tlpThongTin.Controls.Add(flpNutLuu, 0, 4);
            tlpThongTin.Name = "tlpThongTin";
            tlpThongTin.Padding = new Padding(13, 10, 13, 11);
            // 
            // lblThongTinSanPham
            // 
            lblThongTinSanPham.AutoSize = true;
            lblThongTinSanPham.BackColor = Color.White;
            lblThongTinSanPham.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblThongTinSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblThongTinSanPham.Name = "lblThongTinSanPham";
            lblThongTinSanPham.Text = "Thông tin sản phẩm";
            // 
            // tlpForm
            // 
            tlpForm.BackColor = Color.White;
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.ColumnCount = 2;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.RowCount = 4;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpForm.Controls.Add(lblMaSanPham, 0, 0);
            tlpForm.Controls.Add(lblThuongHieu, 1, 0);
            tlpForm.Controls.Add(pnlMa, 0, 1);
            tlpForm.Controls.Add(pnlThuongHieu, 1, 1);
            tlpForm.Controls.Add(lblTenSanPham, 0, 2);
            tlpForm.Controls.Add(lblGiaBan, 1, 2);
            tlpForm.Controls.Add(pnlTen, 0, 3);
            tlpForm.Controls.Add(pnlGia, 1, 3);
            tlpForm.Name = "tlpForm";
            // 
            // lblMaSanPham
            // 
            lblMaSanPham.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMaSanPham.AutoSize = true;
            lblMaSanPham.BackColor = Color.White;
            lblMaSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblMaSanPham.Margin = new Padding(0, 0, 0, 2);
            lblMaSanPham.Name = "lblMaSanPham";
            lblMaSanPham.Text = "Mã sản phẩm";
            // 
            // lblThuongHieu
            // 
            lblThuongHieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblThuongHieu.AutoSize = true;
            lblThuongHieu.BackColor = Color.White;
            lblThuongHieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThuongHieu.ForeColor = Color.FromArgb(43, 43, 51);
            lblThuongHieu.Margin = new Padding(0, 0, 0, 2);
            lblThuongHieu.Name = "lblThuongHieu";
            lblThuongHieu.Text = "Thương hiệu";
            // 
            // pnlMa
            // 
            pnlMa.BackColor = Color.White;
            pnlMa.FillColor = Color.FromArgb(248, 245, 246);
            pnlMa.Dock = DockStyle.Fill;
            pnlMa.Controls.Add(txtMa);
            pnlMa.Margin = new Padding(0, 0, 8, 6);
            pnlMa.Name = "pnlMa";
            // 
            // txtMa
            // 
            txtMa.BackColor = Color.FromArgb(248, 245, 246);
            txtMa.BorderStyle = BorderStyle.None;
            txtMa.ReadOnly = true;
            txtMa.Font = new Font("Segoe UI", 10F);
            txtMa.ForeColor = Color.FromArgb(122, 122, 133);
            txtMa.Name = "txtMa";
            txtMa.Location = new Point(8, 12);
            txtMa.Size = new Size(216, 18);
            // 
            // pnlThuongHieu
            // 
            pnlThuongHieu.BackColor = Color.White;
            pnlThuongHieu.FillColor = Color.FromArgb(248, 245, 246);
            pnlThuongHieu.Dock = DockStyle.Fill;
            pnlThuongHieu.Controls.Add(cboThuongHieu);
            pnlThuongHieu.Controls.Add(txtThuongHieu);
            pnlThuongHieu.Margin = new Padding(0, 0, 0, 6);
            pnlThuongHieu.Name = "pnlThuongHieu";
            // 
            // txtThuongHieu
            // 
            txtThuongHieu.BackColor = Color.FromArgb(248, 245, 246);
            txtThuongHieu.BorderStyle = BorderStyle.None;
            txtThuongHieu.ReadOnly = true;
            txtThuongHieu.Font = new Font("Segoe UI", 10F);
            txtThuongHieu.ForeColor = Color.FromArgb(122, 122, 133);
            txtThuongHieu.Name = "txtThuongHieu";
            txtThuongHieu.Location = new Point(8, 15);
            txtThuongHieu.Size = new Size(225, 18);
            // 
            // cboThuongHieu
            // 
            cboThuongHieu.BackColor = Color.FromArgb(248, 245, 246);
            cboThuongHieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuongHieu.Font = new Font("Segoe UI", 10F);
            cboThuongHieu.ForeColor = Color.FromArgb(122, 122, 133);
            cboThuongHieu.Name = "cboThuongHieu";
            cboThuongHieu.Location = new Point(8, 9);
            cboThuongHieu.Size = new Size(225, 25);
            // 
            // lblTenSanPham
            // 
            lblTenSanPham.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTenSanPham.AutoSize = true;
            lblTenSanPham.BackColor = Color.White;
            lblTenSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblTenSanPham.Margin = new Padding(0, 0, 0, 2);
            lblTenSanPham.Name = "lblTenSanPham";
            lblTenSanPham.Text = "Tên sản phẩm";
            // 
            // lblGiaBan
            // 
            lblGiaBan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGiaBan.AutoSize = true;
            lblGiaBan.BackColor = Color.White;
            lblGiaBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiaBan.ForeColor = Color.FromArgb(43, 43, 51);
            lblGiaBan.Margin = new Padding(0, 0, 0, 2);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Text = "Giá bán";
            // 
            // pnlTen
            // 
            pnlTen.BackColor = Color.White;
            pnlTen.FillColor = Color.FromArgb(248, 245, 246);
            pnlTen.Dock = DockStyle.Fill;
            pnlTen.Controls.Add(txtTen);
            pnlTen.Margin = new Padding(0, 0, 8, 0);
            pnlTen.Name = "pnlTen";
            // 
            // txtTen
            // 
            txtTen.BackColor = Color.FromArgb(248, 245, 246);
            txtTen.BorderStyle = BorderStyle.None;
            txtTen.ReadOnly = true;
            txtTen.Font = new Font("Segoe UI", 10F);
            txtTen.ForeColor = Color.FromArgb(122, 122, 133);
            txtTen.Name = "txtTen";
            txtTen.Location = new Point(8, 15);
            txtTen.Size = new Size(216, 18);
            // 
            // pnlGia
            // 
            pnlGia.BackColor = Color.White;
            pnlGia.FillColor = Color.FromArgb(248, 245, 246);
            pnlGia.Dock = DockStyle.Fill;
            pnlGia.Controls.Add(txtGia);
            pnlGia.Margin = new Padding(0, 0, 0, 0);
            pnlGia.Name = "pnlGia";
            // 
            // txtGia
            // 
            txtGia.BackColor = Color.FromArgb(248, 245, 246);
            txtGia.BorderStyle = BorderStyle.None;
            txtGia.ReadOnly = true;
            txtGia.Font = new Font("Segoe UI", 10F);
            txtGia.ForeColor = Color.FromArgb(122, 122, 133);
            txtGia.Name = "txtGia";
            txtGia.Location = new Point(8, 15);
            txtGia.Size = new Size(225, 18);
            // 
            // lblBienThe
            // 
            lblBienThe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBienThe.AutoSize = true;
            lblBienThe.BackColor = Color.White;
            lblBienThe.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblBienThe.ForeColor = Color.FromArgb(43, 43, 51);
            lblBienThe.Margin = new Padding(0, 0, 0, 3);
            lblBienThe.Name = "lblBienThe";
            lblBienThe.Text = "Biến thể";
            // 
            // gridBT
            // 
            gridBT.BackColor = Color.White;
            gridBT.Columns.AddRange(new DataGridViewColumn[] { colMau, colCo, colTon, colGB, colGN });
            gridBT.Dock = DockStyle.Fill;
            gridBT.Name = "gridBT";
            gridBT.AllowUserToAddRows = false;
            gridBT.AllowUserToDeleteRows = false;
            gridBT.ReadOnly = true;
            gridBT.RowHeadersVisible = false;
            // 
            // flpNutLuu
            // 
            flpNutLuu.BackColor = Color.White;
            flpNutLuu.Dock = DockStyle.Fill;
            flpNutLuu.FlowDirection = FlowDirection.RightToLeft;
            flpNutLuu.WrapContents = false;
            flpNutLuu.Controls.Add(btnLuu);
            flpNutLuu.Controls.Add(btnThemBT);
            flpNutLuu.Controls.Add(btnSuaGia);
            flpNutLuu.Name = "flpNutLuu";
            flpNutLuu.Padding = new Padding(0, 10, 0, 0);
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.White;
            btnLuu.Radius = 8;
            btnLuu.Enabled = false;
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.Margin = new Padding(0, 0, 0, 0);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(132, 40);
            btnLuu.Text = "Lưu thay đổi";
            // 
            // btnThemBT
            // 
            btnThemBT.BackColor = Color.White;
            btnThemBT.BorderColor = Color.FromArgb(226, 191, 204);
            btnThemBT.NormalColor = Color.White;
            btnThemBT.HoverColor = Color.FromArgb(253, 241, 244);
            btnThemBT.Radius = 8;
            btnThemBT.Enabled = false;
            btnThemBT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemBT.ForeColor = Color.FromArgb(43, 43, 51);
            btnThemBT.Margin = new Padding(0, 0, 10, 0);
            btnThemBT.Name = "btnThemBT";
            btnThemBT.Size = new Size(132, 40);
            btnThemBT.Text = "Thêm biến thể";
            // 
            // btnSuaGia
            // 
            btnSuaGia.BackColor = Color.White;
            btnSuaGia.BorderColor = Color.FromArgb(226, 191, 204);
            btnSuaGia.NormalColor = Color.White;
            btnSuaGia.HoverColor = Color.FromArgb(253, 241, 244);
            btnSuaGia.Radius = 8;
            btnSuaGia.Enabled = false;
            btnSuaGia.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSuaGia.ForeColor = Color.FromArgb(43, 43, 51);
            btnSuaGia.Margin = new Padding(0, 0, 10, 0);
            btnSuaGia.Name = "btnSuaGia";
            btnSuaGia.Size = new Size(100, 40);
            btnSuaGia.Text = "Sửa giá";
            // 
            // colMa
            // 
            colMa.FillWeight = 14F;
            colMa.HeaderText = "Mã SP";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 21F;
            colTen.HeaderText = "Tên sản phẩm";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colTH
            // 
            colTH.FillWeight = 19F;
            colTH.HeaderText = "Thương hiệu";
            colTH.Name = "colTH";
            colTH.ReadOnly = true;
            // 
            // colGia
            // 
            colGia.FillWeight = 15F;
            colGia.HeaderText = "Giá bán";
            colGia.Name = "colGia";
            colGia.ReadOnly = true;
            // 
            // colSoBT
            // 
            colSoBT.FillWeight = 14F;
            colSoBT.HeaderText = "Biến thể";
            colSoBT.Name = "colSoBT";
            colSoBT.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 17F;
            colTT.HeaderText = "Trạng thái";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // colMau
            // 
            colMau.FillWeight = 24F;
            colMau.HeaderText = "Màu sắc";
            colMau.Name = "colMau";
            colMau.ReadOnly = true;
            // 
            // colCo
            // 
            colCo.FillWeight = 14F;
            colCo.HeaderText = "Cỡ";
            colCo.Name = "colCo";
            colCo.ReadOnly = true;
            // 
            // colTon
            // 
            colTon.FillWeight = 14F;
            colTon.HeaderText = "Tồn";
            colTon.Name = "colTon";
            colTon.ReadOnly = true;
            // 
            // colGB
            // 
            colGB.FillWeight = 24F;
            colGB.HeaderText = "Giá bán";
            colGB.Name = "colGB";
            colGB.ReadOnly = true;
            // 
            // colGN
            // 
            colGN.FillWeight = 24F;
            colGN.HeaderText = "Giá nhập";
            colGN.Name = "colGN";
            colGN.ReadOnly = true;
            // 
            // UcSanPham
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcSanPham";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardTim.ResumeLayout(false);
            tlpTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlThuongHieuLoc.ResumeLayout(false);
            pnlTrangThai.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardDanhSach.ResumeLayout(false);
            tlpDanhSach.ResumeLayout(false);
            pnlDauDanhSach.ResumeLayout(false);
            flpNutDanhSach.ResumeLayout(false);
            cardThongTin.ResumeLayout(false);
            tlpThongTin.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            pnlMa.ResumeLayout(false);
            pnlThuongHieu.ResumeLayout(false);
            pnlTen.ResumeLayout(false);
            pnlGia.ResumeLayout(false);
            flpNutLuu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpTim, tlpThan, tlpDanhSach, tlpThongTin, tlpForm;
        private Panel pnlDau, pnlDauDanhSach;
        private Label lblQuanLySanPham, lblTraCuuMauChinhSuaSanPh, lblTieuDeDS, lblPhuDS, lblThongTinSanPham, lblMaSanPham, lblThuongHieu, lblTenSanPham, lblGiaBan, lblBienThe;
        private RoundedPanel cardTim, pnlTim, pnlThuongHieuLoc, pnlTrangThai, cardDanhSach, cardThongTin, pnlMa, pnlThuongHieu, pnlTen, pnlGia;
        private TextBox txtTim, txtMa, txtTen, txtGia, txtThuongHieu;
        private ComboBox cboThuongHieuLoc, cboTrangThai, cboThuongHieu;
        private RoundedButton btnTimKiem, btnBoChon, btnXoa, btnNgung, btnThem, btnLuu, btnThemBT, btnSuaGia;
        private DataGridView grid, gridBT;
        private FlowLayoutPanel flpNutDanhSach, flpNutLuu;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colTH;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colSoBT;
        private DataGridViewTextBoxColumn colTT;
        private DataGridViewTextBoxColumn colMau;
        private DataGridViewTextBoxColumn colCo;
        private DataGridViewTextBoxColumn colTon;
        private DataGridViewTextBoxColumn colGB;
        private DataGridViewTextBoxColumn colGN;
    }
}
