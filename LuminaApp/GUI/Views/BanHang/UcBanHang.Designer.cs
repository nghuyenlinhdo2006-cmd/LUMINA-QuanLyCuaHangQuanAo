using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BanHang
{
    partial class UcBanHang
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
            lblBanHangTaiQuay = new Label();
            lblChonBienTheLapGioHangV = new Label();
            tlpThan = new TableLayoutPanel();
            cardChonSanPham = new RoundedPanel();
            tlpChonSanPham = new TableLayoutPanel();
            lblChonSanPham = new Label();
            tlpTim = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            btnTim = new RoundedButton();
            gridSp = new DataGridView();
            tlpBienThe = new TableLayoutPanel();
            lblMauSac = new Label();
            lblKichCo = new Label();
            lblSoLuong = new Label();
            pnlMau = new RoundedPanel();
            cboMau = new ComboBox();
            pnlCo = new RoundedPanel();
            cboCo = new ComboBox();
            pnlSoLuong = new RoundedPanel();
            txtSoLuong = new TextBox();
            flpThem = new FlowLayoutPanel();
            btnThemVaoGio = new RoundedButton();
            lblTon = new Label();
            cardGioHang = new RoundedPanel();
            tlpGioHang = new TableLayoutPanel();
            pnlDauGio = new Panel();
            lblGioHangTaiQuay = new Label();
            lblSoMatHang = new Label();
            gridGio = new DataGridView();
            tlpThongTin = new TableLayoutPanel();
            lblKhachHang = new Label();
            lblGiamGia = new Label();
            pnlKhach = new RoundedPanel();
            cboKhach = new ComboBox();
            pnlGiamGia = new RoundedPanel();
            txtGiamGia = new TextBox();
            lblThanhToan = new Label();
            lblTamTinh = new Label();
            pnlThanhToan = new RoundedPanel();
            cboThanhToan = new ComboBox();
            pnlTamTinh = new RoundedPanel();
            txtTamTinh = new TextBox();
            pnlTong = new Panel();
            lblTongThanhToan = new Label();
            lblTong = new Label();
            flpNut = new FlowLayoutPanel();
            btnThanhToan = new RoundedButton();
            btnLuuDon = new RoundedButton();
            btnIn = new RoundedButton();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colTenGridGio = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colTien = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            tlpThan.SuspendLayout();
            cardChonSanPham.SuspendLayout();
            tlpChonSanPham.SuspendLayout();
            tlpTim.SuspendLayout();
            pnlTim.SuspendLayout();
            tlpBienThe.SuspendLayout();
            pnlMau.SuspendLayout();
            pnlCo.SuspendLayout();
            pnlSoLuong.SuspendLayout();
            flpThem.SuspendLayout();
            cardGioHang.SuspendLayout();
            tlpGioHang.SuspendLayout();
            pnlDauGio.SuspendLayout();
            tlpThongTin.SuspendLayout();
            pnlKhach.SuspendLayout();
            pnlGiamGia.SuspendLayout();
            pnlThanhToan.SuspendLayout();
            pnlTamTinh.SuspendLayout();
            pnlTong.SuspendLayout();
            flpNut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridGio).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 2;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(tlpThan, 0, 1);
            tlpGoc.MinimumSize = new Size(900, 632);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblBanHangTaiQuay);
            pnlDau.Controls.Add(lblChonBienTheLapGioHangV);
            pnlDau.Name = "pnlDau";
            // 
            // lblBanHangTaiQuay
            // 
            lblBanHangTaiQuay.AutoSize = true;
            lblBanHangTaiQuay.BackColor = Color.FromArgb(253, 246, 248);
            lblBanHangTaiQuay.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBanHangTaiQuay.ForeColor = Color.FromArgb(43, 43, 51);
            lblBanHangTaiQuay.Name = "lblBanHangTaiQuay";
            lblBanHangTaiQuay.Location = new Point(0, 0);
            lblBanHangTaiQuay.Text = "Bán hàng tại quầy";
            // 
            // lblChonBienTheLapGioHangV
            // 
            lblChonBienTheLapGioHangV.AutoSize = true;
            lblChonBienTheLapGioHangV.BackColor = Color.FromArgb(253, 246, 248);
            lblChonBienTheLapGioHangV.Font = new Font("Segoe UI", 10F);
            lblChonBienTheLapGioHangV.ForeColor = Color.FromArgb(122, 122, 133);
            lblChonBienTheLapGioHangV.Name = "lblChonBienTheLapGioHangV";
            lblChonBienTheLapGioHangV.Location = new Point(0, 38);
            lblChonBienTheLapGioHangV.Text = "";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.FromArgb(253, 246, 248);
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.ColumnCount = 2;
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpThan.RowCount = 1;
            tlpThan.Controls.Add(cardChonSanPham, 0, 0);
            tlpThan.Controls.Add(cardGioHang, 1, 0);
            tlpThan.Name = "tlpThan";
            // 
            // cardChonSanPham
            // 
            cardChonSanPham.BackColor = Color.FromArgb(253, 246, 248);
            cardChonSanPham.Radius = 8;
            cardChonSanPham.Dock = DockStyle.Fill;
            cardChonSanPham.Controls.Add(tlpChonSanPham);
            cardChonSanPham.Margin = new Padding(0, 0, 11, 0);
            cardChonSanPham.Name = "cardChonSanPham";
            // 
            // tlpChonSanPham
            // 
            tlpChonSanPham.BackColor = Color.White;
            tlpChonSanPham.Dock = DockStyle.Fill;
            tlpChonSanPham.ColumnCount = 1;
            tlpChonSanPham.RowCount = 6;
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpChonSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpChonSanPham.Controls.Add(lblChonSanPham, 0, 0);
            tlpChonSanPham.Controls.Add(tlpTim, 0, 1);
            tlpChonSanPham.Controls.Add(gridSp, 0, 2);
            tlpChonSanPham.Controls.Add(tlpBienThe, 0, 3);
            tlpChonSanPham.Controls.Add(flpThem, 0, 4);
            tlpChonSanPham.Controls.Add(lblTon, 0, 5);
            tlpChonSanPham.Name = "tlpChonSanPham";
            tlpChonSanPham.Padding = new Padding(13, 10, 13, 10);
            // 
            // lblChonSanPham
            // 
            lblChonSanPham.AutoSize = true;
            lblChonSanPham.BackColor = Color.White;
            lblChonSanPham.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblChonSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblChonSanPham.Name = "lblChonSanPham";
            lblChonSanPham.Text = "Chọn sản phẩm";
            // 
            // tlpTim
            // 
            tlpTim.BackColor = Color.White;
            tlpTim.Dock = DockStyle.Fill;
            tlpTim.ColumnCount = 2;
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tlpTim.RowCount = 1;
            tlpTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTim.Controls.Add(pnlTim, 0, 0);
            tlpTim.Controls.Add(btnTim, 1, 0);
            tlpTim.Name = "tlpTim";
            // 
            // pnlTim
            // 
            pnlTim.BackColor = Color.White;
            pnlTim.BorderColor = Color.FromArgb(168, 95, 119);
            pnlTim.Dock = DockStyle.Fill;
            pnlTim.Controls.Add(txtTim);
            pnlTim.Margin = new Padding(0, 5, 8, 5);
            pnlTim.Name = "pnlTim";
            // 
            // txtTim
            // 
            txtTim.BackColor = Color.White;
            txtTim.BorderStyle = BorderStyle.None;
            txtTim.PlaceholderText = "Nhập mã hoặc tên sản phẩm...";
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Name = "txtTim";
            txtTim.Location = new Point(8, 10);
            txtTim.Size = new Size(574, 18);
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.White;
            btnTim.BorderColor = Color.FromArgb(226, 191, 204);
            btnTim.NormalColor = Color.White;
            btnTim.HoverColor = Color.FromArgb(253, 241, 244);
            btnTim.Radius = 8;
            btnTim.Dock = DockStyle.Fill;
            btnTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTim.ForeColor = Color.FromArgb(43, 43, 51);
            btnTim.Margin = new Padding(0, 5, 0, 5);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            // 
            // gridSp
            // 
            gridSp.BackColor = Color.White;
            gridSp.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colGia });
            gridSp.Dock = DockStyle.Fill;
            gridSp.Name = "gridSp";
            gridSp.AllowUserToAddRows = false;
            gridSp.AllowUserToDeleteRows = false;
            gridSp.ReadOnly = true;
            gridSp.RowHeadersVisible = false;
            // 
            // tlpBienThe
            // 
            tlpBienThe.BackColor = Color.White;
            tlpBienThe.Dock = DockStyle.Fill;
            tlpBienThe.ColumnCount = 3;
            tlpBienThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpBienThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBienThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpBienThe.RowCount = 2;
            tlpBienThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpBienThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBienThe.Controls.Add(lblMauSac, 0, 0);
            tlpBienThe.Controls.Add(lblKichCo, 1, 0);
            tlpBienThe.Controls.Add(lblSoLuong, 2, 0);
            tlpBienThe.Controls.Add(pnlMau, 0, 1);
            tlpBienThe.Controls.Add(pnlCo, 1, 1);
            tlpBienThe.Controls.Add(pnlSoLuong, 2, 1);
            tlpBienThe.Name = "tlpBienThe";
            // 
            // lblMauSac
            // 
            lblMauSac.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMauSac.AutoSize = true;
            lblMauSac.BackColor = Color.White;
            lblMauSac.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMauSac.ForeColor = Color.FromArgb(43, 43, 51);
            lblMauSac.Margin = new Padding(0, 0, 0, 2);
            lblMauSac.Name = "lblMauSac";
            lblMauSac.Text = "Màu sắc";
            // 
            // lblKichCo
            // 
            lblKichCo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblKichCo.AutoSize = true;
            lblKichCo.BackColor = Color.White;
            lblKichCo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKichCo.ForeColor = Color.FromArgb(43, 43, 51);
            lblKichCo.Margin = new Padding(0, 0, 0, 2);
            lblKichCo.Name = "lblKichCo";
            lblKichCo.Text = "Kích cỡ";
            // 
            // lblSoLuong
            // 
            lblSoLuong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoLuong.AutoSize = true;
            lblSoLuong.BackColor = Color.White;
            lblSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoLuong.ForeColor = Color.FromArgb(43, 43, 51);
            lblSoLuong.Margin = new Padding(0, 0, 0, 2);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Text = "Số lượng";
            // 
            // pnlMau
            // 
            pnlMau.BackColor = Color.White;
            pnlMau.Dock = DockStyle.Fill;
            pnlMau.Controls.Add(cboMau);
            pnlMau.Margin = new Padding(0, 0, 8, 0);
            pnlMau.Name = "pnlMau";
            // 
            // cboMau
            // 
            cboMau.BackColor = Color.White;
            cboMau.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMau.Font = new Font("Segoe UI", 10F);
            cboMau.Name = "cboMau";
            cboMau.Location = new Point(8, 10);
            cboMau.Size = new Size(241, 25);
            // 
            // pnlCo
            // 
            pnlCo.BackColor = Color.White;
            pnlCo.Dock = DockStyle.Fill;
            pnlCo.Controls.Add(cboCo);
            pnlCo.Margin = new Padding(0, 0, 8, 0);
            pnlCo.Name = "pnlCo";
            // 
            // cboCo
            // 
            cboCo.BackColor = Color.White;
            cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCo.Font = new Font("Segoe UI", 10F);
            cboCo.Name = "cboCo";
            cboCo.Location = new Point(8, 10);
            cboCo.Size = new Size(199, 25);
            // 
            // pnlSoLuong
            // 
            pnlSoLuong.BackColor = Color.White;
            pnlSoLuong.Dock = DockStyle.Fill;
            pnlSoLuong.Controls.Add(txtSoLuong);
            pnlSoLuong.Margin = new Padding(0, 0, 0, 0);
            pnlSoLuong.Name = "pnlSoLuong";
            // 
            // txtSoLuong
            // 
            txtSoLuong.BackColor = Color.White;
            txtSoLuong.BorderStyle = BorderStyle.None;
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Location = new Point(8, 13);
            txtSoLuong.Size = new Size(194, 18);
            txtSoLuong.Text = "1";
            // 
            // flpThem
            // 
            flpThem.BackColor = Color.White;
            flpThem.Dock = DockStyle.Fill;
            flpThem.FlowDirection = FlowDirection.RightToLeft;
            flpThem.WrapContents = false;
            flpThem.Controls.Add(btnThemVaoGio);
            flpThem.Name = "flpThem";
            flpThem.Padding = new Padding(0, 5, 0, 0);
            // 
            // btnThemVaoGio
            // 
            btnThemVaoGio.BackColor = Color.White;
            btnThemVaoGio.Radius = 8;
            btnThemVaoGio.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemVaoGio.Margin = new Padding(0, 0, 0, 0);
            btnThemVaoGio.Name = "btnThemVaoGio";
            btnThemVaoGio.Size = new Size(130, 38);
            btnThemVaoGio.Text = "Thêm vào giỏ";
            // 
            // lblTon
            // 
            lblTon.AutoSize = true;
            lblTon.BackColor = Color.White;
            lblTon.Font = new Font("Segoe UI", 8.5F);
            lblTon.ForeColor = Color.FromArgb(122, 122, 133);
            lblTon.Margin = new Padding(0, 5, 0, 0);
            lblTon.Name = "lblTon";
            // 
            // cardGioHang
            // 
            cardGioHang.BackColor = Color.FromArgb(253, 246, 248);
            cardGioHang.Radius = 8;
            cardGioHang.Dock = DockStyle.Fill;
            cardGioHang.Controls.Add(tlpGioHang);
            cardGioHang.Margin = new Padding(0, 0, 0, 0);
            cardGioHang.Name = "cardGioHang";
            // 
            // tlpGioHang
            // 
            tlpGioHang.BackColor = Color.White;
            tlpGioHang.Dock = DockStyle.Fill;
            tlpGioHang.ColumnCount = 1;
            tlpGioHang.RowCount = 5;
            tlpGioHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpGioHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGioHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
            tlpGioHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpGioHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpGioHang.Controls.Add(pnlDauGio, 0, 0);
            tlpGioHang.Controls.Add(gridGio, 0, 1);
            tlpGioHang.Controls.Add(tlpThongTin, 0, 2);
            tlpGioHang.Controls.Add(pnlTong, 0, 3);
            tlpGioHang.Controls.Add(flpNut, 0, 4);
            tlpGioHang.Name = "tlpGioHang";
            tlpGioHang.Padding = new Padding(13, 10, 13, 11);
            // 
            // pnlDauGio
            // 
            pnlDauGio.BackColor = Color.White;
            pnlDauGio.Dock = DockStyle.Fill;
            pnlDauGio.Controls.Add(lblGioHangTaiQuay);
            pnlDauGio.Controls.Add(lblSoMatHang);
            pnlDauGio.Name = "pnlDauGio";
            // 
            // lblGioHangTaiQuay
            // 
            lblGioHangTaiQuay.AutoSize = true;
            lblGioHangTaiQuay.BackColor = Color.White;
            lblGioHangTaiQuay.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblGioHangTaiQuay.ForeColor = Color.FromArgb(43, 43, 51);
            lblGioHangTaiQuay.Name = "lblGioHangTaiQuay";
            lblGioHangTaiQuay.Location = new Point(0, 0);
            lblGioHangTaiQuay.Text = "Giỏ hàng tại quầy";
            // 
            // lblSoMatHang
            // 
            lblSoMatHang.AutoSize = true;
            lblSoMatHang.BackColor = Color.White;
            lblSoMatHang.Font = new Font("Segoe UI", 8.5F);
            lblSoMatHang.ForeColor = Color.FromArgb(122, 122, 133);
            lblSoMatHang.Name = "lblSoMatHang";
            lblSoMatHang.Location = new Point(0, 23);
            lblSoMatHang.Text = "0 mặt hàng";
            // 
            // gridGio
            // 
            gridGio.BackColor = Color.White;
            gridGio.Columns.AddRange(new DataGridViewColumn[] { colTenGridGio, colSL, colTien });
            gridGio.Dock = DockStyle.Fill;
            gridGio.Name = "gridGio";
            gridGio.AllowUserToAddRows = false;
            gridGio.AllowUserToDeleteRows = false;
            gridGio.ReadOnly = true;
            gridGio.RowHeadersVisible = false;
            // 
            // tlpThongTin
            // 
            tlpThongTin.BackColor = Color.White;
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.ColumnCount = 2;
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpThongTin.RowCount = 4;
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpThongTin.Controls.Add(lblKhachHang, 0, 0);
            tlpThongTin.Controls.Add(lblGiamGia, 1, 0);
            tlpThongTin.Controls.Add(pnlKhach, 0, 1);
            tlpThongTin.Controls.Add(pnlGiamGia, 1, 1);
            tlpThongTin.Controls.Add(lblThanhToan, 0, 2);
            tlpThongTin.Controls.Add(lblTamTinh, 1, 2);
            tlpThongTin.Controls.Add(pnlThanhToan, 0, 3);
            tlpThongTin.Controls.Add(pnlTamTinh, 1, 3);
            tlpThongTin.Name = "tlpThongTin";
            // 
            // lblKhachHang
            // 
            lblKhachHang.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblKhachHang.AutoSize = true;
            lblKhachHang.BackColor = Color.White;
            lblKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKhachHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblKhachHang.Margin = new Padding(0, 0, 0, 2);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Text = "Khách hàng";
            // 
            // lblGiamGia
            // 
            lblGiamGia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGiamGia.AutoSize = true;
            lblGiamGia.BackColor = Color.White;
            lblGiamGia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiamGia.ForeColor = Color.FromArgb(43, 43, 51);
            lblGiamGia.Margin = new Padding(0, 0, 0, 2);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Text = "Giảm giá";
            // 
            // pnlKhach
            // 
            pnlKhach.BackColor = Color.White;
            pnlKhach.Dock = DockStyle.Fill;
            pnlKhach.Controls.Add(cboKhach);
            pnlKhach.Margin = new Padding(0, 0, 8, 3);
            pnlKhach.Name = "pnlKhach";
            // 
            // cboKhach
            // 
            cboKhach.BackColor = Color.White;
            cboKhach.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhach.Font = new Font("Segoe UI", 10F);
            cboKhach.Name = "cboKhach";
            cboKhach.Location = new Point(8, 6);
            cboKhach.Size = new Size(254, 25);
            // 
            // pnlGiamGia
            // 
            pnlGiamGia.BackColor = Color.White;
            pnlGiamGia.Dock = DockStyle.Fill;
            pnlGiamGia.Controls.Add(txtGiamGia);
            pnlGiamGia.Margin = new Padding(0, 0, 0, 3);
            pnlGiamGia.Name = "pnlGiamGia";
            // 
            // txtGiamGia
            // 
            txtGiamGia.BackColor = Color.White;
            txtGiamGia.BorderStyle = BorderStyle.None;
            txtGiamGia.Font = new Font("Segoe UI", 10F);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Location = new Point(8, 10);
            txtGiamGia.Size = new Size(212, 18);
            txtGiamGia.Text = "0";
            // 
            // lblThanhToan
            // 
            lblThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblThanhToan.AutoSize = true;
            lblThanhToan.BackColor = Color.White;
            lblThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThanhToan.ForeColor = Color.FromArgb(43, 43, 51);
            lblThanhToan.Margin = new Padding(0, 0, 0, 2);
            lblThanhToan.Name = "lblThanhToan";
            lblThanhToan.Text = "Thanh toán";
            // 
            // lblTamTinh
            // 
            lblTamTinh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTamTinh.AutoSize = true;
            lblTamTinh.BackColor = Color.White;
            lblTamTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTamTinh.ForeColor = Color.FromArgb(43, 43, 51);
            lblTamTinh.Margin = new Padding(0, 0, 0, 2);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Text = "Tạm tính";
            // 
            // pnlThanhToan
            // 
            pnlThanhToan.BackColor = Color.White;
            pnlThanhToan.Dock = DockStyle.Fill;
            pnlThanhToan.Controls.Add(cboThanhToan);
            pnlThanhToan.Margin = new Padding(0, 0, 8, 0);
            pnlThanhToan.Name = "pnlThanhToan";
            // 
            // cboThanhToan
            // 
            cboThanhToan.BackColor = Color.White;
            cboThanhToan.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThanhToan.Font = new Font("Segoe UI", 10F);
            cboThanhToan.Name = "cboThanhToan";
            cboThanhToan.Location = new Point(8, 8);
            cboThanhToan.Size = new Size(254, 25);
            cboThanhToan.Text = "Tiền mặt";
            // 
            // pnlTamTinh
            // 
            pnlTamTinh.BackColor = Color.White;
            pnlTamTinh.FillColor = Color.FromArgb(248, 245, 246);
            pnlTamTinh.Dock = DockStyle.Fill;
            pnlTamTinh.Controls.Add(txtTamTinh);
            pnlTamTinh.Margin = new Padding(0, 0, 0, 0);
            pnlTamTinh.Name = "pnlTamTinh";
            // 
            // txtTamTinh
            // 
            txtTamTinh.BackColor = Color.FromArgb(248, 245, 246);
            txtTamTinh.BorderStyle = BorderStyle.None;
            txtTamTinh.ReadOnly = true;
            txtTamTinh.Font = new Font("Segoe UI", 10F);
            txtTamTinh.Name = "txtTamTinh";
            txtTamTinh.Location = new Point(8, 11);
            txtTamTinh.Size = new Size(212, 18);
            txtTamTinh.Text = "0 ₫";
            // 
            // pnlTong
            // 
            pnlTong.BackColor = Color.White;
            pnlTong.Dock = DockStyle.Fill;
            pnlTong.Controls.Add(lblTongThanhToan);
            pnlTong.Controls.Add(lblTong);
            pnlTong.Name = "pnlTong";
            // 
            // lblTongThanhToan
            // 
            lblTongThanhToan.AutoSize = true;
            lblTongThanhToan.BackColor = Color.White;
            lblTongThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongThanhToan.ForeColor = Color.FromArgb(43, 43, 51);
            lblTongThanhToan.Name = "lblTongThanhToan";
            lblTongThanhToan.Location = new Point(0, 12);
            lblTongThanhToan.Text = "Tổng thanh toán";
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.BackColor = Color.White;
            lblTong.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(43, 43, 51);
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(0, 28);
            lblTong.Text = "0 ₫";
            // 
            // flpNut
            // 
            flpNut.BackColor = Color.White;
            flpNut.Dock = DockStyle.Fill;
            flpNut.FlowDirection = FlowDirection.RightToLeft;
            flpNut.WrapContents = false;
            flpNut.Controls.Add(btnThanhToan);
            flpNut.Controls.Add(btnLuuDon);
            flpNut.Controls.Add(btnIn);
            flpNut.Name = "flpNut";
            flpNut.Padding = new Padding(0, 5, 0, 0);
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.White;
            btnThanhToan.Radius = 8;
            btnThanhToan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThanhToan.Margin = new Padding(0, 0, 0, 0);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(112, 40);
            btnThanhToan.Text = "Thanh toán";
            // 
            // btnLuuDon
            // 
            btnLuuDon.BackColor = Color.White;
            btnLuuDon.BorderColor = Color.FromArgb(226, 191, 204);
            btnLuuDon.NormalColor = Color.White;
            btnLuuDon.HoverColor = Color.FromArgb(253, 241, 244);
            btnLuuDon.Radius = 8;
            btnLuuDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuuDon.ForeColor = Color.FromArgb(43, 43, 51);
            btnLuuDon.Margin = new Padding(0, 0, 8, 0);
            btnLuuDon.Name = "btnLuuDon";
            btnLuuDon.Size = new Size(92, 40);
            btnLuuDon.Text = "Lưu đơn";
            // 
            // btnIn
            // 
            btnIn.BackColor = Color.White;
            btnIn.BorderColor = Color.FromArgb(226, 191, 204);
            btnIn.NormalColor = Color.White;
            btnIn.HoverColor = Color.FromArgb(253, 241, 244);
            btnIn.Radius = 8;
            btnIn.Enabled = false;
            btnIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIn.ForeColor = Color.FromArgb(168, 95, 119);
            btnIn.Margin = new Padding(0, 0, 8, 0);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(136, 40);
            btnIn.Text = "In lại hóa đơn";
            // 
            // colMa
            // 
            colMa.FillWeight = 20F;
            colMa.HeaderText = "Mã SP";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 55F;
            colTen.HeaderText = "Tên sản phẩm";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colGia
            // 
            colGia.FillWeight = 25F;
            colGia.HeaderText = "Giá bán";
            colGia.Name = "colGia";
            colGia.ReadOnly = true;
            // 
            // colTenGridGio
            // 
            colTenGridGio.FillWeight = 40F;
            colTenGridGio.HeaderText = "Mặt hàng";
            colTenGridGio.Name = "colTenGridGio";
            colTenGridGio.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 24F;
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // colTien
            // 
            colTien.FillWeight = 36F;
            colTien.HeaderText = "Thành tiền";
            colTien.Name = "colTien";
            colTien.ReadOnly = true;
            // 
            // UcBanHang
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcBanHang";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardChonSanPham.ResumeLayout(false);
            tlpChonSanPham.ResumeLayout(false);
            tlpTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            tlpBienThe.ResumeLayout(false);
            pnlMau.ResumeLayout(false);
            pnlCo.ResumeLayout(false);
            pnlSoLuong.ResumeLayout(false);
            flpThem.ResumeLayout(false);
            cardGioHang.ResumeLayout(false);
            tlpGioHang.ResumeLayout(false);
            pnlDauGio.ResumeLayout(false);
            tlpThongTin.ResumeLayout(false);
            pnlKhach.ResumeLayout(false);
            pnlGiamGia.ResumeLayout(false);
            pnlThanhToan.ResumeLayout(false);
            pnlTamTinh.ResumeLayout(false);
            pnlTong.ResumeLayout(false);
            flpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThan, tlpChonSanPham, tlpTim, tlpBienThe, tlpGioHang, tlpThongTin;
        private Panel pnlDau, pnlDauGio, pnlTong;
        private Label lblBanHangTaiQuay, lblChonBienTheLapGioHangV, lblChonSanPham, lblMauSac, lblKichCo, lblSoLuong, lblTon, lblGioHangTaiQuay, lblSoMatHang, lblKhachHang, lblGiamGia, lblThanhToan, lblTamTinh, lblTongThanhToan, lblTong;
        private RoundedPanel cardChonSanPham, pnlTim, pnlMau, pnlCo, pnlSoLuong, cardGioHang, pnlKhach, pnlGiamGia, pnlThanhToan, pnlTamTinh;
        private TextBox txtTim, txtSoLuong, txtGiamGia, txtTamTinh;
        private RoundedButton btnTim, btnThemVaoGio, btnThanhToan, btnLuuDon, btnIn;
        private DataGridView gridSp, gridGio;
        private ComboBox cboMau, cboCo, cboKhach, cboThanhToan;
        private FlowLayoutPanel flpThem, flpNut;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colTenGridGio;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colTien;
    }
}
