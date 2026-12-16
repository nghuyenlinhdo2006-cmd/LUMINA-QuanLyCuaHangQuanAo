using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.DoiTra
{
    partial class UcDoiTra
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
            lblDoiHang = new Label();
            lblDoiChieuDonGocChonMatH = new Label();
            cardTimDon = new RoundedPanel();
            tlpTimDon = new TableLayoutPanel();
            pnlMaDon = new RoundedPanel();
            txtMaDon = new TextBox();
            btnTimDonGoc = new RoundedButton();
            lblThongTinDon = new Label();
            tlpThan = new TableLayoutPanel();
            cardDonGoc = new RoundedPanel();
            tlpDonGoc = new TableLayoutPanel();
            lblMatHangTrongDonGoc = new Label();
            grid = new DataGridView();
            tlpFormDong = new TableLayoutPanel();
            lblSoLuongHangCuDoi = new Label();
            lblLyDo = new Label();
            pnlSoLuong = new RoundedPanel();
            txtSoLuong = new TextBox();
            pnlLyDo = new RoundedPanel();
            cboLyDo = new ComboBox();
            lblHinhThuc = new Label();
            lblMatHangDaChon = new Label();
            pnlHinhThuc = new RoundedPanel();
            txtHinhThuc = new TextBox();
            pnlDaChon = new RoundedPanel();
            txtDaChon = new TextBox();
            cardThayThe = new RoundedPanel();
            tlpThayThe = new TableLayoutPanel();
            lblSanPhamThayTheCoTheCho = new Label();
            tlpChonSp = new TableLayoutPanel();
            lblSanPhamDoiChiHienSanPh = new Label();
            tlpSanPham = new TableLayoutPanel();
            pnlTimSp = new RoundedPanel();
            txtTimSp = new TextBox();
            lblMauKichCo = new Label();
            pnlBienTheDoi = new RoundedPanel();
            cboBienTheDoi = new ComboBox();
            tlpSoLuongThem = new TableLayoutPanel();
            pnlSlDoi = new RoundedPanel();
            txtSlDoi = new TextBox();
            btnThem = new RoundedButton();
            btnBoDong = new RoundedButton();
            gridDoi = new DataGridView();
            tlpDuoi = new TableLayoutPanel();
            tlpChenhLech = new TableLayoutPanel();
            lblKhachCanThanhToanThem = new Label();
            lblChenhLech = new Label();
            lblGhiChu = new Label();
            btnXacNhan = new RoundedButton();
            colTen = new DataGridViewTextBoxColumn();
            colBT = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colTenGridDoi = new DataGridViewTextBoxColumn();
            colBTGridDoi = new DataGridViewTextBoxColumn();
            colSLGridDoi = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardTimDon.SuspendLayout();
            tlpTimDon.SuspendLayout();
            pnlMaDon.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDonGoc.SuspendLayout();
            tlpDonGoc.SuspendLayout();
            tlpFormDong.SuspendLayout();
            pnlSoLuong.SuspendLayout();
            pnlLyDo.SuspendLayout();
            pnlHinhThuc.SuspendLayout();
            pnlDaChon.SuspendLayout();
            cardThayThe.SuspendLayout();
            tlpThayThe.SuspendLayout();
            tlpChonSp.SuspendLayout();
            tlpSanPham.SuspendLayout();
            pnlTimSp.SuspendLayout();
            pnlBienTheDoi.SuspendLayout();
            tlpSoLuongThem.SuspendLayout();
            pnlSlDoi.SuspendLayout();
            tlpDuoi.SuspendLayout();
            tlpChenhLech.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridDoi).BeginInit();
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
            tlpGoc.Controls.Add(cardTimDon, 0, 1);
            tlpGoc.Controls.Add(tlpThan, 0, 2);
            tlpGoc.MinimumSize = new Size(980, 612);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblDoiHang);
            pnlDau.Controls.Add(lblDoiChieuDonGocChonMatH);
            pnlDau.Name = "pnlDau";
            // 
            // lblDoiHang
            // 
            lblDoiHang.AutoSize = true;
            lblDoiHang.BackColor = Color.FromArgb(253, 246, 248);
            lblDoiHang.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblDoiHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblDoiHang.Name = "lblDoiHang";
            lblDoiHang.Location = new Point(0, 0);
            lblDoiHang.Text = "Đổi hàng";
            // 
            // lblDoiChieuDonGocChonMatH
            // 
            lblDoiChieuDonGocChonMatH.AutoSize = true;
            lblDoiChieuDonGocChonMatH.BackColor = Color.FromArgb(253, 246, 248);
            lblDoiChieuDonGocChonMatH.Font = new Font("Segoe UI", 10F);
            lblDoiChieuDonGocChonMatH.ForeColor = Color.FromArgb(122, 122, 133);
            lblDoiChieuDonGocChonMatH.Name = "lblDoiChieuDonGocChonMatH";
            lblDoiChieuDonGocChonMatH.Location = new Point(0, 38);
            lblDoiChieuDonGocChonMatH.Text = "";
            // 
            // cardTimDon
            // 
            cardTimDon.BackColor = Color.FromArgb(253, 246, 248);
            cardTimDon.Radius = 8;
            cardTimDon.Dock = DockStyle.Fill;
            cardTimDon.Controls.Add(tlpTimDon);
            cardTimDon.Margin = new Padding(0, 0, 0, 10);
            cardTimDon.Name = "cardTimDon";
            // 
            // tlpTimDon
            // 
            tlpTimDon.BackColor = Color.White;
            tlpTimDon.Dock = DockStyle.Fill;
            tlpTimDon.ColumnCount = 3;
            tlpTimDon.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tlpTimDon.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpTimDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTimDon.RowCount = 1;
            tlpTimDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTimDon.Controls.Add(pnlMaDon, 0, 0);
            tlpTimDon.Controls.Add(btnTimDonGoc, 1, 0);
            tlpTimDon.Controls.Add(lblThongTinDon, 2, 0);
            tlpTimDon.Name = "tlpTimDon";
            tlpTimDon.Padding = new Padding(10, 8, 10, 8);
            // 
            // pnlMaDon
            // 
            pnlMaDon.BackColor = Color.White;
            pnlMaDon.Dock = DockStyle.Fill;
            pnlMaDon.Controls.Add(txtMaDon);
            pnlMaDon.Margin = new Padding(0, 0, 8, 0);
            pnlMaDon.Name = "pnlMaDon";
            // 
            // txtMaDon
            // 
            txtMaDon.BackColor = Color.White;
            txtMaDon.BorderStyle = BorderStyle.None;
            txtMaDon.PlaceholderText = "Nhập mã đơn (DH-0001) hoặc tên khách";
            txtMaDon.Font = new Font("Segoe UI", 10F);
            txtMaDon.Name = "txtMaDon";
            txtMaDon.Location = new Point(8, 14);
            txtMaDon.Size = new Size(276, 18);
            // 
            // btnTimDonGoc
            // 
            btnTimDonGoc.BackColor = Color.White;
            btnTimDonGoc.Radius = 8;
            btnTimDonGoc.Dock = DockStyle.Fill;
            btnTimDonGoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimDonGoc.Margin = new Padding(0, 0, 11, 0);
            btnTimDonGoc.Name = "btnTimDonGoc";
            btnTimDonGoc.Text = "Tìm đơn gốc";
            // 
            // lblThongTinDon
            // 
            lblThongTinDon.BackColor = Color.White;
            lblThongTinDon.Dock = DockStyle.Fill;
            lblThongTinDon.Font = new Font("Segoe UI", 9F);
            lblThongTinDon.ForeColor = Color.FromArgb(122, 122, 133);
            lblThongTinDon.Name = "lblThongTinDon";
            lblThongTinDon.TextAlign = ContentAlignment.MiddleLeft;
            lblThongTinDon.Text = "";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.FromArgb(253, 246, 248);
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.ColumnCount = 2;
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpThan.RowCount = 1;
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThan.Controls.Add(cardDonGoc, 0, 0);
            tlpThan.Controls.Add(cardThayThe, 1, 0);
            tlpThan.Name = "tlpThan";
            // 
            // cardDonGoc
            // 
            cardDonGoc.BackColor = Color.FromArgb(253, 246, 248);
            cardDonGoc.Radius = 8;
            cardDonGoc.Dock = DockStyle.Fill;
            cardDonGoc.Controls.Add(tlpDonGoc);
            cardDonGoc.Margin = new Padding(0, 0, 11, 0);
            cardDonGoc.Name = "cardDonGoc";
            // 
            // tlpDonGoc
            // 
            tlpDonGoc.BackColor = Color.White;
            tlpDonGoc.Dock = DockStyle.Fill;
            tlpDonGoc.ColumnCount = 1;
            tlpDonGoc.RowCount = 3;
            tlpDonGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpDonGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDonGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tlpDonGoc.Controls.Add(lblMatHangTrongDonGoc, 0, 0);
            tlpDonGoc.Controls.Add(grid, 0, 1);
            tlpDonGoc.Controls.Add(tlpFormDong, 0, 2);
            tlpDonGoc.Name = "tlpDonGoc";
            tlpDonGoc.Padding = new Padding(13, 10, 13, 11);
            // 
            // lblMatHangTrongDonGoc
            // 
            lblMatHangTrongDonGoc.AutoSize = true;
            lblMatHangTrongDonGoc.BackColor = Color.White;
            lblMatHangTrongDonGoc.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMatHangTrongDonGoc.ForeColor = Color.FromArgb(43, 43, 51);
            lblMatHangTrongDonGoc.Name = "lblMatHangTrongDonGoc";
            lblMatHangTrongDonGoc.Text = "Mặt hàng trong đơn gốc";
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colTen, colBT, colSL, colGia });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // tlpFormDong
            // 
            tlpFormDong.BackColor = Color.White;
            tlpFormDong.Dock = DockStyle.Fill;
            tlpFormDong.ColumnCount = 2;
            tlpFormDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFormDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFormDong.RowCount = 4;
            tlpFormDong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpFormDong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFormDong.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpFormDong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFormDong.Controls.Add(lblSoLuongHangCuDoi, 0, 0);
            tlpFormDong.Controls.Add(lblLyDo, 1, 0);
            tlpFormDong.Controls.Add(pnlSoLuong, 0, 1);
            tlpFormDong.Controls.Add(pnlLyDo, 1, 1);
            tlpFormDong.Controls.Add(lblHinhThuc, 0, 2);
            tlpFormDong.Controls.Add(lblMatHangDaChon, 1, 2);
            tlpFormDong.Controls.Add(pnlHinhThuc, 0, 3);
            tlpFormDong.Controls.Add(pnlDaChon, 1, 3);
            tlpFormDong.Name = "tlpFormDong";
            tlpFormDong.Padding = new Padding(0, 8, 0, 0);
            // 
            // lblSoLuongHangCuDoi
            // 
            lblSoLuongHangCuDoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoLuongHangCuDoi.AutoSize = true;
            lblSoLuongHangCuDoi.BackColor = Color.White;
            lblSoLuongHangCuDoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoLuongHangCuDoi.ForeColor = Color.FromArgb(43, 43, 51);
            lblSoLuongHangCuDoi.Margin = new Padding(0, 0, 0, 2);
            lblSoLuongHangCuDoi.Name = "lblSoLuongHangCuDoi";
            lblSoLuongHangCuDoi.Text = "Số lượng hàng cũ đổi";
            // 
            // lblLyDo
            // 
            lblLyDo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLyDo.AutoSize = true;
            lblLyDo.BackColor = Color.White;
            lblLyDo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLyDo.ForeColor = Color.FromArgb(43, 43, 51);
            lblLyDo.Margin = new Padding(0, 0, 0, 2);
            lblLyDo.Name = "lblLyDo";
            lblLyDo.Text = "Lý do";
            // 
            // pnlSoLuong
            // 
            pnlSoLuong.BackColor = Color.White;
            pnlSoLuong.Dock = DockStyle.Fill;
            pnlSoLuong.Controls.Add(txtSoLuong);
            pnlSoLuong.Margin = new Padding(0, 0, 8, 6);
            pnlSoLuong.Name = "pnlSoLuong";
            // 
            // txtSoLuong
            // 
            txtSoLuong.BackColor = Color.White;
            txtSoLuong.BorderStyle = BorderStyle.None;
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Location = new Point(8, 10);
            txtSoLuong.Size = new Size(350, 18);
            txtSoLuong.Text = "1";
            // 
            // pnlLyDo
            // 
            pnlLyDo.BackColor = Color.White;
            pnlLyDo.Dock = DockStyle.Fill;
            pnlLyDo.Controls.Add(cboLyDo);
            pnlLyDo.Margin = new Padding(0, 0, 0, 6);
            pnlLyDo.Name = "pnlLyDo";
            // 
            // cboLyDo
            // 
            cboLyDo.BackColor = Color.White;
            cboLyDo.Items.AddRange(new object[] { "Không vừa kích cỡ", "Sản phẩm bị lỗi", "Khách đổi ý", "Khác" });
            cboLyDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLyDo.Font = new Font("Segoe UI", 10F);
            cboLyDo.Name = "cboLyDo";
            cboLyDo.Location = new Point(8, 6);
            cboLyDo.Size = new Size(359, 25);
            cboLyDo.Text = "Không vừa kích cỡ";
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.BackColor = Color.White;
            lblHinhThuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHinhThuc.ForeColor = Color.FromArgb(43, 43, 51);
            lblHinhThuc.Margin = new Padding(0, 0, 0, 2);
            lblHinhThuc.Name = "lblHinhThuc";
            lblHinhThuc.Text = "Hình thức";
            // 
            // lblMatHangDaChon
            // 
            lblMatHangDaChon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMatHangDaChon.AutoSize = true;
            lblMatHangDaChon.BackColor = Color.White;
            lblMatHangDaChon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatHangDaChon.ForeColor = Color.FromArgb(43, 43, 51);
            lblMatHangDaChon.Margin = new Padding(0, 0, 0, 2);
            lblMatHangDaChon.Name = "lblMatHangDaChon";
            lblMatHangDaChon.Text = "Mặt hàng đã chọn";
            // 
            // pnlHinhThuc
            // 
            pnlHinhThuc.BackColor = Color.White;
            pnlHinhThuc.Dock = DockStyle.Fill;
            pnlHinhThuc.Controls.Add(txtHinhThuc);
            pnlHinhThuc.Margin = new Padding(0, 0, 8, 0);
            pnlHinhThuc.Name = "pnlHinhThuc";
            // 
            // txtHinhThuc
            // 
            txtHinhThuc.BackColor = Color.FromArgb(248, 245, 246);
            txtHinhThuc.BorderStyle = BorderStyle.None;
            txtHinhThuc.ReadOnly = true;
            txtHinhThuc.ForeColor = Color.FromArgb(43, 43, 51);
            txtHinhThuc.Font = new Font("Segoe UI", 10F);
            txtHinhThuc.Name = "txtHinhThuc";
            txtHinhThuc.Location = new Point(8, 10);
            txtHinhThuc.Size = new Size(350, 18);
            txtHinhThuc.Text = "Đổi hàng";
            // 
            // pnlDaChon
            // 
            pnlDaChon.BackColor = Color.White;
            pnlDaChon.FillColor = Color.FromArgb(248, 245, 246);
            pnlDaChon.Dock = DockStyle.Fill;
            pnlDaChon.Controls.Add(txtDaChon);
            pnlDaChon.Margin = new Padding(0, 0, 0, 0);
            pnlDaChon.Name = "pnlDaChon";
            // 
            // txtDaChon
            // 
            txtDaChon.BackColor = Color.FromArgb(248, 245, 246);
            txtDaChon.BorderStyle = BorderStyle.None;
            txtDaChon.ReadOnly = true;
            txtDaChon.Font = new Font("Segoe UI", 10F);
            txtDaChon.ForeColor = Color.FromArgb(122, 122, 133);
            txtDaChon.Name = "txtDaChon";
            txtDaChon.Location = new Point(8, 13);
            txtDaChon.Size = new Size(359, 18);
            // 
            // cardThayThe
            // 
            cardThayThe.BackColor = Color.FromArgb(253, 246, 248);
            cardThayThe.Radius = 8;
            cardThayThe.Dock = DockStyle.Fill;
            cardThayThe.Controls.Add(tlpThayThe);
            cardThayThe.Margin = new Padding(0, 0, 0, 0);
            cardThayThe.Name = "cardThayThe";
            // 
            // tlpThayThe
            // 
            tlpThayThe.BackColor = Color.White;
            tlpThayThe.Dock = DockStyle.Fill;
            tlpThayThe.ColumnCount = 1;
            tlpThayThe.RowCount = 4;
            tlpThayThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpThayThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            tlpThayThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThayThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tlpThayThe.Controls.Add(lblSanPhamThayTheCoTheCho, 0, 0);
            tlpThayThe.Controls.Add(tlpChonSp, 0, 1);
            tlpThayThe.Controls.Add(gridDoi, 0, 2);
            tlpThayThe.Controls.Add(tlpDuoi, 0, 3);
            tlpThayThe.Name = "tlpThayThe";
            tlpThayThe.Padding = new Padding(13, 10, 13, 10);
            // 
            // lblSanPhamThayTheCoTheCho
            // 
            lblSanPhamThayTheCoTheCho.AutoSize = true;
            lblSanPhamThayTheCoTheCho.BackColor = Color.White;
            lblSanPhamThayTheCoTheCho.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSanPhamThayTheCoTheCho.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPhamThayTheCoTheCho.Name = "lblSanPhamThayTheCoTheCho";
            lblSanPhamThayTheCoTheCho.Text = "Sản phẩm thay thế";
            // 
            // tlpChonSp
            // 
            tlpChonSp.BackColor = Color.White;
            tlpChonSp.Dock = DockStyle.Fill;
            tlpChonSp.ColumnCount = 1;
            tlpChonSp.RowCount = 5;
            tlpChonSp.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpChonSp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpChonSp.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpChonSp.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpChonSp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpChonSp.Controls.Add(lblSanPhamDoiChiHienSanPh, 0, 0);
            tlpChonSp.Controls.Add(tlpSanPham, 0, 1);
            tlpChonSp.Controls.Add(lblMauKichCo, 0, 2);
            tlpChonSp.Controls.Add(pnlBienTheDoi, 0, 3);
            tlpChonSp.Controls.Add(tlpSoLuongThem, 0, 4);
            tlpChonSp.Name = "tlpChonSp";
            // 
            // lblSanPhamDoiChiHienSanPh
            // 
            lblSanPhamDoiChiHienSanPh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSanPhamDoiChiHienSanPh.AutoSize = true;
            lblSanPhamDoiChiHienSanPh.BackColor = Color.White;
            lblSanPhamDoiChiHienSanPh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSanPhamDoiChiHienSanPh.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPhamDoiChiHienSanPh.Margin = new Padding(0, 0, 0, 2);
            lblSanPhamDoiChiHienSanPh.Name = "lblSanPhamDoiChiHienSanPh";
            lblSanPhamDoiChiHienSanPh.Text = "Sản phẩm đổi";
            // 
            // tlpSanPham
            // 
            tlpSanPham.BackColor = Color.White;
            tlpSanPham.Dock = DockStyle.Fill;
            tlpSanPham.ColumnCount = 1;
            tlpSanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSanPham.RowCount = 1;
            tlpSanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSanPham.Controls.Add(pnlTimSp, 0, 0);
            tlpSanPham.Name = "tlpSanPham";
            // 
            // pnlTimSp
            // 
            pnlTimSp.BackColor = Color.White;
            pnlTimSp.Dock = DockStyle.Fill;
            pnlTimSp.Controls.Add(txtTimSp);
            pnlTimSp.Margin = new Padding(0, 0, 0, 3);
            pnlTimSp.Name = "pnlTimSp";
            // 
            // txtTimSp
            // 
            txtTimSp.BackColor = Color.White;
            txtTimSp.BorderStyle = BorderStyle.None;
            txtTimSp.PlaceholderText = "Tìm tên / mã SP...";
            txtTimSp.Font = new Font("Segoe UI", 10F);
            txtTimSp.Name = "txtTimSp";
            txtTimSp.Location = new Point(8, 9);
            txtTimSp.Size = new Size(148, 18);
            // 
            // 
            // lblMauKichCo
            // 
            lblMauKichCo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMauKichCo.AutoSize = true;
            lblMauKichCo.BackColor = Color.White;
            lblMauKichCo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMauKichCo.ForeColor = Color.FromArgb(43, 43, 51);
            lblMauKichCo.Margin = new Padding(0, 0, 0, 2);
            lblMauKichCo.Name = "lblMauKichCo";
            lblMauKichCo.Text = "Màu / Kích cỡ";
            // 
            // pnlBienTheDoi
            // 
            pnlBienTheDoi.BackColor = Color.White;
            pnlBienTheDoi.Dock = DockStyle.Fill;
            pnlBienTheDoi.Controls.Add(cboBienTheDoi);
            pnlBienTheDoi.Margin = new Padding(0, 0, 0, 3);
            pnlBienTheDoi.Name = "pnlBienTheDoi";
            // 
            // cboBienTheDoi
            // 
            cboBienTheDoi.BackColor = Color.White;
            cboBienTheDoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBienTheDoi.Font = new Font("Segoe UI", 10F);
            cboBienTheDoi.Name = "cboBienTheDoi";
            cboBienTheDoi.Location = new Point(8, 8);
            cboBienTheDoi.Size = new Size(439, 25);
            // 
            // tlpSoLuongThem
            // 
            tlpSoLuongThem.BackColor = Color.White;
            tlpSoLuongThem.Dock = DockStyle.Fill;
            tlpSoLuongThem.ColumnCount = 3;
            tlpSoLuongThem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tlpSoLuongThem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpSoLuongThem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpSoLuongThem.RowCount = 1;
            tlpSoLuongThem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSoLuongThem.Controls.Add(pnlSlDoi, 0, 0);
            tlpSoLuongThem.Controls.Add(btnThem, 1, 0);
            tlpSoLuongThem.Controls.Add(btnBoDong, 2, 0);
            tlpSoLuongThem.Name = "tlpSoLuongThem";
            // 
            // pnlSlDoi
            // 
            pnlSlDoi.BackColor = Color.White;
            pnlSlDoi.Dock = DockStyle.Fill;
            pnlSlDoi.Controls.Add(txtSlDoi);
            pnlSlDoi.Margin = new Padding(0, 0, 6, 3);
            pnlSlDoi.Name = "pnlSlDoi";
            // 
            // txtSlDoi
            // 
            txtSlDoi.BackColor = Color.White;
            txtSlDoi.BorderStyle = BorderStyle.None;
            txtSlDoi.PlaceholderText = "SL";
            txtSlDoi.Font = new Font("Segoe UI", 10F);
            txtSlDoi.Name = "txtSlDoi";
            txtSlDoi.Location = new Point(8, 9);
            txtSlDoi.Size = new Size(58, 18);
            txtSlDoi.Text = "1";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Radius = 8;
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.Margin = new Padding(0, 0, 6, 3);
            btnThem.Name = "btnThem";
            btnThem.Text = "+ Thêm";
            // 
            // btnBoDong
            // 
            btnBoDong.BackColor = Color.White;
            btnBoDong.BorderColor = Color.FromArgb(226, 191, 204);
            btnBoDong.NormalColor = Color.White;
            btnBoDong.HoverColor = Color.FromArgb(253, 241, 244);
            btnBoDong.Radius = 8;
            btnBoDong.Dock = DockStyle.Fill;
            btnBoDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBoDong.ForeColor = Color.FromArgb(43, 43, 51);
            btnBoDong.Margin = new Padding(0, 0, 0, 3);
            btnBoDong.Name = "btnBoDong";
            btnBoDong.Text = "Bỏ dòng";
            // 
            // gridDoi
            // 
            gridDoi.BackColor = Color.White;
            gridDoi.Columns.AddRange(new DataGridViewColumn[] { colTenGridDoi, colBTGridDoi, colSLGridDoi, colTT });
            gridDoi.Dock = DockStyle.Fill;
            gridDoi.Name = "gridDoi";
            gridDoi.AllowUserToAddRows = false;
            gridDoi.AllowUserToDeleteRows = false;
            gridDoi.ReadOnly = true;
            gridDoi.RowHeadersVisible = false;
            // 
            // tlpDuoi
            // 
            tlpDuoi.BackColor = Color.White;
            tlpDuoi.Dock = DockStyle.Fill;
            tlpDuoi.ColumnCount = 2;
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tlpDuoi.RowCount = 1;
            tlpDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDuoi.Controls.Add(tlpChenhLech, 0, 0);
            tlpDuoi.Controls.Add(btnXacNhan, 1, 0);
            tlpDuoi.Name = "tlpDuoi";
            tlpDuoi.Padding = new Padding(0, 6, 0, 0);
            // 
            // tlpChenhLech
            // 
            tlpChenhLech.BackColor = Color.White;
            tlpChenhLech.Dock = DockStyle.Fill;
            tlpChenhLech.ColumnCount = 1;
            tlpChenhLech.RowCount = 3;
            tlpChenhLech.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpChenhLech.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpChenhLech.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChenhLech.Controls.Add(lblKhachCanThanhToanThem, 0, 0);
            tlpChenhLech.Controls.Add(lblChenhLech, 0, 1);
            tlpChenhLech.Controls.Add(lblGhiChu, 0, 2);
            tlpChenhLech.Name = "tlpChenhLech";
            // 
            // lblKhachCanThanhToanThem
            // 
            lblKhachCanThanhToanThem.AutoSize = true;
            lblKhachCanThanhToanThem.BackColor = Color.White;
            lblKhachCanThanhToanThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKhachCanThanhToanThem.ForeColor = Color.FromArgb(43, 43, 51);
            lblKhachCanThanhToanThem.Name = "lblKhachCanThanhToanThem";
            lblKhachCanThanhToanThem.Text = "Khách cần thanh toán thêm";
            // 
            // lblChenhLech
            // 
            lblChenhLech.BackColor = Color.White;
            lblChenhLech.Dock = DockStyle.Fill;
            lblChenhLech.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChenhLech.ForeColor = Color.FromArgb(43, 43, 51);
            lblChenhLech.Name = "lblChenhLech";
            lblChenhLech.TextAlign = ContentAlignment.MiddleLeft;
            lblChenhLech.Text = "0 ₫";
            // 
            // lblGhiChu
            // 
            lblGhiChu.BackColor = Color.White;
            lblGhiChu.Dock = DockStyle.Fill;
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            lblGhiChu.ForeColor = Color.FromArgb(122, 122, 133);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Chọn mặt hàng cần đổi.";
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.White;
            btnXacNhan.Radius = 8;
            btnXacNhan.Dock = DockStyle.Bottom;
            btnXacNhan.Enabled = false;
            btnXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXacNhan.Margin = new Padding(0, 0, 0, 0);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Height = 42;
            btnXacNhan.Text = "Xác nhận đổi hàng";
            // 
            // colTen
            // 
            colTen.FillWeight = 36F;
            colTen.HeaderText = "Sản phẩm";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colBT
            // 
            colBT.FillWeight = 24F;
            colBT.HeaderText = "Biến thể";
            colBT.Name = "colBT";
            colBT.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 14F;
            colSL.HeaderText = "SL mua";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // colGia
            // 
            colGia.FillWeight = 26F;
            colGia.HeaderText = "Đơn giá";
            colGia.Name = "colGia";
            colGia.ReadOnly = true;
            // 
            // colTenGridDoi
            // 
            colTenGridDoi.FillWeight = 34F;
            colTenGridDoi.HeaderText = "Sản phẩm";
            colTenGridDoi.Name = "colTenGridDoi";
            colTenGridDoi.ReadOnly = true;
            // 
            // colBTGridDoi
            // 
            colBTGridDoi.FillWeight = 26F;
            colBTGridDoi.HeaderText = "Màu / Cỡ";
            colBTGridDoi.Name = "colBTGridDoi";
            colBTGridDoi.ReadOnly = true;
            // 
            // colSLGridDoi
            // 
            colSLGridDoi.FillWeight = 10F;
            colSLGridDoi.HeaderText = "SL";
            colSLGridDoi.Name = "colSLGridDoi";
            colSLGridDoi.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 30F;
            colTT.HeaderText = "Thành tiền";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // UcDoiTra
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcDoiTra";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardTimDon.ResumeLayout(false);
            tlpTimDon.ResumeLayout(false);
            pnlMaDon.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardDonGoc.ResumeLayout(false);
            tlpDonGoc.ResumeLayout(false);
            tlpFormDong.ResumeLayout(false);
            pnlSoLuong.ResumeLayout(false);
            pnlLyDo.ResumeLayout(false);
            pnlHinhThuc.ResumeLayout(false);
            pnlDaChon.ResumeLayout(false);
            cardThayThe.ResumeLayout(false);
            tlpThayThe.ResumeLayout(false);
            tlpChonSp.ResumeLayout(false);
            tlpSanPham.ResumeLayout(false);
            pnlTimSp.ResumeLayout(false);
            pnlBienTheDoi.ResumeLayout(false);
            tlpSoLuongThem.ResumeLayout(false);
            pnlSlDoi.ResumeLayout(false);
            tlpDuoi.ResumeLayout(false);
            tlpChenhLech.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpTimDon, tlpThan, tlpDonGoc, tlpFormDong, tlpThayThe, tlpChonSp, tlpSanPham, tlpSoLuongThem, tlpDuoi, tlpChenhLech;
        private Panel pnlDau;
        private Label lblDoiHang, lblDoiChieuDonGocChonMatH, lblThongTinDon, lblMatHangTrongDonGoc, lblSoLuongHangCuDoi, lblLyDo, lblHinhThuc, lblMatHangDaChon, lblSanPhamThayTheCoTheCho, lblSanPhamDoiChiHienSanPh, lblMauKichCo, lblKhachCanThanhToanThem, lblChenhLech, lblGhiChu;
        private RoundedPanel cardTimDon, pnlMaDon, cardDonGoc, pnlSoLuong, pnlLyDo, pnlHinhThuc, pnlDaChon, cardThayThe, pnlTimSp, pnlBienTheDoi, pnlSlDoi;
        private TextBox txtHinhThuc, txtMaDon, txtSoLuong, txtDaChon, txtTimSp, txtSlDoi;
        private RoundedButton btnTimDonGoc, btnThem, btnBoDong, btnXacNhan;
        private DataGridView grid, gridDoi;
        private ComboBox cboLyDo, cboBienTheDoi;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colBT;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colTenGridDoi;
        private DataGridViewTextBoxColumn colBTGridDoi;
        private DataGridViewTextBoxColumn colSLGridDoi;
        private DataGridViewTextBoxColumn colTT;
    }
}
