using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.DonHang
{
    partial class UcDonHang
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
            lblQuanLyDonHang = new Label();
            lblTheoDoiTrangThaiDonCho = new Label();
            btnTaoDonHang = new RoundedButton();
            cardTim = new RoundedPanel();
            tlpTim = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            pnlNgay = new RoundedPanel();
            dtpNgay = new DateTimePicker();
            pnlTrangThai = new RoundedPanel();
            cboTrangThai = new ComboBox();
            btnTimKiem = new RoundedButton();
            tlpThan = new TableLayoutPanel();
            cardDanhSach = new RoundedPanel();
            tlpDanhSach = new TableLayoutPanel();
            lblDanhSachDonHang = new Label();
            grid = new DataGridView();
            lblDem = new Label();
            cardChiTiet = new RoundedPanel();
            tlpChiTiet = new TableLayoutPanel();
            pnlDauChiTiet = new Panel();
            lblTieuDeCT = new Label();
            lblPhuCT = new Label();
            gridCT = new DataGridView();
            tlpThongTin = new TableLayoutPanel();
            lblTrangThai = new Label();
            lblTT = new Label();
            lbl1 = new Label();
            lblHinhThuc = new Label();
            lbl2 = new Label();
            lblThanhToan = new Label();
            lblNhanVienBan = new Label();
            lblNhanVien = new Label();
            lblGiamGia = new Label();
            lblGiam = new Label();
            cardHuongDan = new RoundedPanel();
            lblHuongDan = new Label();
            pnlTong = new Panel();
            lblTongDon = new Label();
            lblTong = new Label();
            tlpNut = new TableLayoutPanel();
            btnXacNhan = new RoundedButton();
            btnHuy = new RoundedButton();
            btnIn = new RoundedButton();
            btnDoiTra = new RoundedButton();
            colMa = new DataGridViewTextBoxColumn();
            colKhach = new DataGridViewTextBoxColumn();
            colGio = new DataGridViewTextBoxColumn();
            colTien = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colTienGridCT = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardTim.SuspendLayout();
            tlpTim.SuspendLayout();
            pnlTim.SuspendLayout();
            pnlNgay.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDanhSach.SuspendLayout();
            tlpDanhSach.SuspendLayout();
            cardChiTiet.SuspendLayout();
            tlpChiTiet.SuspendLayout();
            pnlDauChiTiet.SuspendLayout();
            tlpThongTin.SuspendLayout();
            cardHuongDan.SuspendLayout();
            pnlTong.SuspendLayout();
            tlpNut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCT).BeginInit();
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
            tlpGoc.MinimumSize = new Size(900, 612);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblQuanLyDonHang);
            pnlDau.Controls.Add(lblTheoDoiTrangThaiDonCho);
            pnlDau.Controls.Add(btnTaoDonHang);
            pnlDau.Name = "pnlDau";
            // 
            // lblQuanLyDonHang
            // 
            lblQuanLyDonHang.AutoSize = true;
            lblQuanLyDonHang.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyDonHang.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLyDonHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLyDonHang.Name = "lblQuanLyDonHang";
            lblQuanLyDonHang.Location = new Point(0, 0);
            lblQuanLyDonHang.Text = "Quản lý đơn hàng";
            // 
            // lblTheoDoiTrangThaiDonCho
            // 
            lblTheoDoiTrangThaiDonCho.AutoSize = true;
            lblTheoDoiTrangThaiDonCho.BackColor = Color.FromArgb(253, 246, 248);
            lblTheoDoiTrangThaiDonCho.Font = new Font("Segoe UI", 10F);
            lblTheoDoiTrangThaiDonCho.ForeColor = Color.FromArgb(122, 122, 133);
            lblTheoDoiTrangThaiDonCho.Name = "lblTheoDoiTrangThaiDonCho";
            lblTheoDoiTrangThaiDonCho.Location = new Point(0, 38);
            lblTheoDoiTrangThaiDonCho.Text = "";
            // 
            // btnTaoDonHang
            // 
            btnTaoDonHang.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnTaoDonHang.BackColor = Color.FromArgb(253, 246, 248);
            btnTaoDonHang.Radius = 8;
            btnTaoDonHang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTaoDonHang.Name = "btnTaoDonHang";
            btnTaoDonHang.Location = new Point(1126, 2);
            btnTaoDonHang.Size = new Size(150, 40);
            btnTaoDonHang.Text = "+ Tạo đơn hàng";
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
            tlpTim.ColumnCount = 4;
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            tlpTim.RowCount = 1;
            tlpTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTim.Controls.Add(pnlTim, 0, 0);
            tlpTim.Controls.Add(pnlNgay, 1, 0);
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
            txtTim.PlaceholderText = "Nhập mã đơn hoặc khách hàng...";
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Name = "txtTim";
            txtTim.Location = new Point(8, 14);
            txtTim.Size = new Size(752, 18);
            // 
            // pnlNgay
            // 
            pnlNgay.BackColor = Color.White;
            pnlNgay.Dock = DockStyle.Fill;
            pnlNgay.Controls.Add(dtpNgay);
            pnlNgay.Margin = new Padding(0, 0, 8, 0);
            pnlNgay.Name = "pnlNgay";
            // 
            // dtpNgay
            // 
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.Font = new Font("Segoe UI", 10F);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Location = new Point(8, 11);
            dtpNgay.Size = new Size(156, 24);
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
            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Hoàn tất", "Chờ xác nhận", "Đã hủy" });
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Location = new Point(8, 10);
            cboTrangThai.Size = new Size(166, 25);
            cboTrangThai.Text = "Mọi trạng thái";
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.Radius = 8;
            btnTimKiem.Dock = DockStyle.Fill;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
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
            tlpThan.Controls.Add(cardChiTiet, 1, 0);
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
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpDanhSach.Controls.Add(lblDanhSachDonHang, 0, 0);
            tlpDanhSach.Controls.Add(grid, 0, 1);
            tlpDanhSach.Controls.Add(lblDem, 0, 2);
            tlpDanhSach.Name = "tlpDanhSach";
            tlpDanhSach.Padding = new Padding(13, 10, 13, 6);
            // 
            // lblDanhSachDonHang
            // 
            lblDanhSachDonHang.AutoSize = true;
            lblDanhSachDonHang.BackColor = Color.White;
            lblDanhSachDonHang.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDanhSachDonHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblDanhSachDonHang.Name = "lblDanhSachDonHang";
            lblDanhSachDonHang.Text = "Danh sách đơn hàng";
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colKhach, colGio, colTien, colTT });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // lblDem
            // 
            lblDem.AutoSize = true;
            lblDem.BackColor = Color.White;
            lblDem.Font = new Font("Segoe UI", 8.5F);
            lblDem.ForeColor = Color.FromArgb(122, 122, 133);
            lblDem.Margin = new Padding(0, 6, 0, 0);
            lblDem.Name = "lblDem";
            // 
            // cardChiTiet
            // 
            cardChiTiet.BackColor = Color.FromArgb(253, 246, 248);
            cardChiTiet.Radius = 8;
            cardChiTiet.Dock = DockStyle.Fill;
            cardChiTiet.Controls.Add(tlpChiTiet);
            cardChiTiet.Margin = new Padding(0, 0, 0, 0);
            cardChiTiet.Name = "cardChiTiet";
            // 
            // tlpChiTiet
            // 
            tlpChiTiet.BackColor = Color.White;
            tlpChiTiet.Dock = DockStyle.Fill;
            tlpChiTiet.ColumnCount = 1;
            tlpChiTiet.RowCount = 6;
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpChiTiet.Controls.Add(pnlDauChiTiet, 0, 0);
            tlpChiTiet.Controls.Add(gridCT, 0, 1);
            tlpChiTiet.Controls.Add(tlpThongTin, 0, 2);
            tlpChiTiet.Controls.Add(cardHuongDan, 0, 3);
            tlpChiTiet.Controls.Add(pnlTong, 0, 4);
            tlpChiTiet.Controls.Add(tlpNut, 0, 5);
            tlpChiTiet.Name = "tlpChiTiet";
            tlpChiTiet.Padding = new Padding(13, 10, 13, 10);
            // 
            // pnlDauChiTiet
            // 
            pnlDauChiTiet.BackColor = Color.White;
            pnlDauChiTiet.Dock = DockStyle.Fill;
            pnlDauChiTiet.Controls.Add(lblTieuDeCT);
            pnlDauChiTiet.Controls.Add(lblPhuCT);
            pnlDauChiTiet.Name = "pnlDauChiTiet";
            // 
            // lblTieuDeCT
            // 
            lblTieuDeCT.AutoSize = true;
            lblTieuDeCT.BackColor = Color.White;
            lblTieuDeCT.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTieuDeCT.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeCT.Name = "lblTieuDeCT";
            lblTieuDeCT.Location = new Point(0, 0);
            lblTieuDeCT.Text = "Chi tiết đơn hàng";
            // 
            // lblPhuCT
            // 
            lblPhuCT.AutoSize = true;
            lblPhuCT.BackColor = Color.White;
            lblPhuCT.Font = new Font("Segoe UI", 8.5F);
            lblPhuCT.ForeColor = Color.FromArgb(122, 122, 133);
            lblPhuCT.Name = "lblPhuCT";
            lblPhuCT.Location = new Point(0, 23);
            lblPhuCT.Text = "";
            // 
            // gridCT
            // 
            gridCT.BackColor = Color.White;
            gridCT.Columns.AddRange(new DataGridViewColumn[] { colTen, colSL, colTienGridCT });
            gridCT.Dock = DockStyle.Fill;
            gridCT.Name = "gridCT";
            gridCT.AllowUserToAddRows = false;
            gridCT.AllowUserToDeleteRows = false;
            gridCT.ReadOnly = true;
            gridCT.RowHeadersVisible = false;
            // 
            // tlpThongTin
            // 
            tlpThongTin.BackColor = Color.White;
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.ColumnCount = 2;
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThongTin.RowCount = 5;
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpThongTin.Controls.Add(lblTrangThai, 0, 0);
            tlpThongTin.Controls.Add(lblTT, 1, 0);
            tlpThongTin.Controls.Add(lbl1, 0, 1);
            tlpThongTin.Controls.Add(lblHinhThuc, 1, 1);
            tlpThongTin.Controls.Add(lbl2, 0, 2);
            tlpThongTin.Controls.Add(lblThanhToan, 1, 2);
            tlpThongTin.Controls.Add(lblNhanVienBan, 0, 3);
            tlpThongTin.Controls.Add(lblNhanVien, 1, 3);
            tlpThongTin.Controls.Add(lblGiamGia, 0, 4);
            tlpThongTin.Controls.Add(lblGiam, 1, 4);
            tlpThongTin.Margin = new Padding(0, 5, 0, 0);
            tlpThongTin.Name = "tlpThongTin";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Anchor = AnchorStyles.Left;
            lblTrangThai.AutoSize = true;
            lblTrangThai.BackColor = Color.White;
            lblTrangThai.Font = new Font("Segoe UI", 9F);
            lblTrangThai.ForeColor = Color.FromArgb(122, 122, 133);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Trạng thái";
            // 
            // lblTT
            // 
            lblTT.Anchor = AnchorStyles.Left;
            lblTT.AutoSize = true;
            lblTT.BackColor = Color.White;
            lblTT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTT.ForeColor = Color.FromArgb(43, 43, 51);
            lblTT.Name = "lblTT";
            // 
            // lbl1
            // 
            lbl1.Anchor = AnchorStyles.Left;
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.White;
            lbl1.Font = new Font("Segoe UI", 9F);
            lbl1.ForeColor = Color.FromArgb(122, 122, 133);
            lbl1.Name = "lbl1";
            lbl1.Text = "Hình thức";
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.Anchor = AnchorStyles.Left;
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.BackColor = Color.White;
            lblHinhThuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHinhThuc.ForeColor = Color.FromArgb(43, 43, 51);
            lblHinhThuc.Name = "lblHinhThuc";
            // 
            // lbl2
            // 
            lbl2.Anchor = AnchorStyles.Left;
            lbl2.AutoSize = true;
            lbl2.BackColor = Color.White;
            lbl2.Font = new Font("Segoe UI", 9F);
            lbl2.ForeColor = Color.FromArgb(122, 122, 133);
            lbl2.Name = "lbl2";
            lbl2.Text = "Thanh toán";
            // 
            // lblThanhToan
            // 
            lblThanhToan.Anchor = AnchorStyles.Left;
            lblThanhToan.AutoSize = true;
            lblThanhToan.BackColor = Color.White;
            lblThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThanhToan.ForeColor = Color.FromArgb(43, 43, 51);
            lblThanhToan.Name = "lblThanhToan";
            // 
            // lblNhanVienBan
            // 
            lblNhanVienBan.Anchor = AnchorStyles.Left;
            lblNhanVienBan.AutoSize = true;
            lblNhanVienBan.BackColor = Color.White;
            lblNhanVienBan.Font = new Font("Segoe UI", 9F);
            lblNhanVienBan.ForeColor = Color.FromArgb(122, 122, 133);
            lblNhanVienBan.Name = "lblNhanVienBan";
            lblNhanVienBan.Text = "Nhân viên bán";
            // 
            // lblNhanVien
            // 
            lblNhanVien.Anchor = AnchorStyles.Left;
            lblNhanVien.AutoSize = true;
            lblNhanVien.BackColor = Color.White;
            lblNhanVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhanVien.ForeColor = Color.FromArgb(43, 43, 51);
            lblNhanVien.Name = "lblNhanVien";
            // 
            // lblGiamGia
            // 
            lblGiamGia.Anchor = AnchorStyles.Left;
            lblGiamGia.AutoSize = true;
            lblGiamGia.BackColor = Color.White;
            lblGiamGia.Font = new Font("Segoe UI", 9F);
            lblGiamGia.ForeColor = Color.FromArgb(122, 122, 133);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Text = "Giảm giá";
            // 
            // lblGiam
            // 
            lblGiam.Anchor = AnchorStyles.Left;
            lblGiam.AutoSize = true;
            lblGiam.BackColor = Color.White;
            lblGiam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiam.ForeColor = Color.FromArgb(43, 43, 51);
            lblGiam.Name = "lblGiam";
            // 
            // cardHuongDan
            // 
            cardHuongDan.BackColor = Color.White;
            cardHuongDan.FillColor = Color.FromArgb(251, 243, 245);
            cardHuongDan.Radius = 8;
            cardHuongDan.Dock = DockStyle.Fill;
            cardHuongDan.Controls.Add(lblHuongDan);
            cardHuongDan.Margin = new Padding(0, 3, 0, 5);
            cardHuongDan.Name = "cardHuongDan";
            cardHuongDan.Padding = new Padding(8, 5, 8, 5);
            // 
            // lblHuongDan
            // 
            lblHuongDan.BackColor = Color.FromArgb(251, 243, 245);
            lblHuongDan.Dock = DockStyle.Fill;
            lblHuongDan.Font = new Font("Segoe UI", 8.5F);
            lblHuongDan.ForeColor = Color.FromArgb(43, 43, 51);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Text = "Đơn Chờ xác nhận: chưa trừ kho, chưa ghi doanh thu.\nHoàn thành: đã trừ kho và ghi doanh thu.\nĐã hủy: lưu lý do, không tính doanh thu.";
            // 
            // pnlTong
            // 
            pnlTong.BackColor = Color.White;
            pnlTong.Dock = DockStyle.Fill;
            pnlTong.Controls.Add(lblTongDon);
            pnlTong.Controls.Add(lblTong);
            pnlTong.Name = "pnlTong";
            // 
            // lblTongDon
            // 
            lblTongDon.AutoSize = true;
            lblTongDon.BackColor = Color.White;
            lblTongDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongDon.ForeColor = Color.FromArgb(43, 43, 51);
            lblTongDon.Name = "lblTongDon";
            lblTongDon.Location = new Point(0, 10);
            lblTongDon.Text = "Tổng đơn";
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.BackColor = Color.White;
            lblTong.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(43, 43, 51);
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(80, 2);
            lblTong.Text = "0 ₫";
            // 
            // tlpNut
            // 
            tlpNut.BackColor = Color.White;
            tlpNut.Dock = DockStyle.Fill;
            tlpNut.ColumnCount = 4;
            tlpNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpNut.RowCount = 1;
            tlpNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNut.Controls.Add(btnXacNhan, 0, 0);
            tlpNut.Controls.Add(btnHuy, 1, 0);
            tlpNut.Controls.Add(btnIn, 2, 0);
            tlpNut.Controls.Add(btnDoiTra, 3, 0);
            tlpNut.Name = "tlpNut";
            tlpNut.Padding = new Padding(0, 3, 0, 3);
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.White;
            btnXacNhan.Radius = 8;
            btnXacNhan.Dock = DockStyle.Fill;
            btnXacNhan.Enabled = false;
            btnXacNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXacNhan.Margin = new Padding(0, 0, 5, 0);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Text = "Hoàn thành đơn";
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.BorderColor = Color.FromArgb(226, 191, 204);
            btnHuy.NormalColor = Color.White;
            btnHuy.HoverColor = Color.FromArgb(253, 241, 244);
            btnHuy.Radius = 8;
            btnHuy.Dock = DockStyle.Fill;
            btnHuy.Enabled = false;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(168, 95, 119);
            btnHuy.Margin = new Padding(0, 0, 5, 0);
            btnHuy.Name = "btnHuy";
            btnHuy.Text = "Hủy đơn";
            // 
            // btnIn
            // 
            btnIn.BackColor = Color.White;
            btnIn.BorderColor = Color.FromArgb(226, 191, 204);
            btnIn.NormalColor = Color.White;
            btnIn.HoverColor = Color.FromArgb(253, 241, 244);
            btnIn.Radius = 8;
            btnIn.Dock = DockStyle.Fill;
            btnIn.Enabled = false;
            btnIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIn.ForeColor = Color.FromArgb(168, 95, 119);
            btnIn.Margin = new Padding(0, 0, 5, 0);
            btnIn.Name = "btnIn";
            btnIn.Text = "In hóa đơn";
            // 
            // btnDoiTra
            // 
            btnDoiTra.BackColor = Color.White;
            btnDoiTra.BorderColor = Color.FromArgb(226, 191, 204);
            btnDoiTra.NormalColor = Color.White;
            btnDoiTra.HoverColor = Color.FromArgb(253, 241, 244);
            btnDoiTra.Radius = 8;
            btnDoiTra.Dock = DockStyle.Fill;
            btnDoiTra.Enabled = false;
            btnDoiTra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoiTra.ForeColor = Color.FromArgb(168, 95, 119);
            btnDoiTra.Margin = new Padding(0, 0, 0, 0);
            btnDoiTra.Name = "btnDoiTra";
            btnDoiTra.Text = "Đổi hàng";
            // 
            // colMa
            // 
            colMa.FillWeight = 14F;
            colMa.HeaderText = "Mã đơn";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colKhach
            // 
            colKhach.FillWeight = 20F;
            colKhach.HeaderText = "Khách hàng";
            colKhach.Name = "colKhach";
            colKhach.ReadOnly = true;
            // 
            // colGio
            // 
            colGio.FillWeight = 28F;
            colGio.HeaderText = "Thời gian";
            colGio.Name = "colGio";
            colGio.ReadOnly = true;
            // 
            // colTien
            // 
            colTien.FillWeight = 19F;
            colTien.HeaderText = "Tổng tiền";
            colTien.Name = "colTien";
            colTien.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 19F;
            colTT.HeaderText = "Trạng thái";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 52F;
            colTen.HeaderText = "Mặt hàng";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 14F;
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // colTienGridCT
            // 
            colTienGridCT.FillWeight = 34F;
            colTienGridCT.HeaderText = "Thành tiền";
            colTienGridCT.Name = "colTienGridCT";
            colTienGridCT.ReadOnly = true;
            // 
            // UcDonHang
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcDonHang";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardTim.ResumeLayout(false);
            tlpTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlNgay.ResumeLayout(false);
            pnlTrangThai.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardDanhSach.ResumeLayout(false);
            tlpDanhSach.ResumeLayout(false);
            cardChiTiet.ResumeLayout(false);
            tlpChiTiet.ResumeLayout(false);
            pnlDauChiTiet.ResumeLayout(false);
            tlpThongTin.ResumeLayout(false);
            cardHuongDan.ResumeLayout(false);
            pnlTong.ResumeLayout(false);
            tlpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpTim, tlpThan, tlpDanhSach, tlpChiTiet, tlpThongTin, tlpNut;
        private Panel pnlDau, pnlDauChiTiet, pnlTong;
        private Label lblQuanLyDonHang, lblTheoDoiTrangThaiDonCho, lblDanhSachDonHang, lblDem, lblTieuDeCT, lblPhuCT, lblTrangThai, lblTT, lbl1, lblHinhThuc, lbl2, lblThanhToan, lblNhanVienBan, lblNhanVien, lblGiamGia, lblGiam, lblHuongDan, lblTongDon, lblTong;
        private RoundedButton btnTaoDonHang, btnTimKiem, btnXacNhan, btnHuy, btnIn, btnDoiTra;
        private RoundedPanel cardTim, pnlTim, pnlNgay, pnlTrangThai, cardDanhSach, cardChiTiet, cardHuongDan;
        private TextBox txtTim;
        private DateTimePicker dtpNgay;
        private ComboBox cboTrangThai;
        private DataGridView grid, gridCT;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colKhach;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colTien;
        private DataGridViewTextBoxColumn colTT;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colTienGridCT;
    }
}
