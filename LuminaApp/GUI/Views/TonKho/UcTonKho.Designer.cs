using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TonKho
{
    partial class UcTonKho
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
            lblQuanLyTonKho = new Label();
            lblTheoDoiTonTheoMauKichC = new Label();
            tlpThongKe = new TableLayoutPanel();
            cardSanPham = new RoundedPanel();
            lbl1 = new Label();
            lblSanPham = new Label();
            cardTongTon = new RoundedPanel();
            lbl2 = new Label();
            lblTongTon = new Label();
            cardSapHet = new RoundedPanel();
            lblBienTheSapHetCon15 = new Label();
            lblSapHet = new Label();
            cardHetHang = new RoundedPanel();
            lblBienTheDaHetHangTon0 = new Label();
            lblHetHang = new Label();
            cardTim = new RoundedPanel();
            tlpTim = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            txtTim = new TextBox();
            pnlThuongHieu = new RoundedPanel();
            cboThuongHieu = new ComboBox();
            pnlMau = new RoundedPanel();
            cboMau = new ComboBox();
            pnlCo = new RoundedPanel();
            cboCo = new ComboBox();
            pnlTrangThai = new RoundedPanel();
            cboTrangThai = new ComboBox();
            btnTimKiem = new RoundedButton();
            btnKiemKe = new RoundedButton();
            tlpThan = new TableLayoutPanel();
            cardDanhSach = new RoundedPanel();
            tlpDanhSach = new TableLayoutPanel();
            lblTonKhoTheoBienThe = new Label();
            grid = new DataGridView();
            lblGhiChu = new Label();
            cardLichSu = new RoundedPanel();
            tlpLichSu = new TableLayoutPanel();
            pnlDauLichSu = new Panel();
            lblTieuDeLS = new Label();
            lblPhuLS = new Label();
            gridLS = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colMau = new DataGridViewTextBoxColumn();
            colCo = new DataGridViewTextBoxColumn();
            colTon = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            colGio = new DataGridViewTextBoxColumn();
            colGD = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colTonGridLS = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            tlpThongKe.SuspendLayout();
            cardSanPham.SuspendLayout();
            cardTongTon.SuspendLayout();
            cardSapHet.SuspendLayout();
            cardHetHang.SuspendLayout();
            cardTim.SuspendLayout();
            tlpTim.SuspendLayout();
            pnlTim.SuspendLayout();
            pnlThuongHieu.SuspendLayout();
            pnlMau.SuspendLayout();
            pnlCo.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            tlpThan.SuspendLayout();
            cardDanhSach.SuspendLayout();
            tlpDanhSach.SuspendLayout();
            cardLichSu.SuspendLayout();
            tlpLichSu.SuspendLayout();
            pnlDauLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridLS).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 4;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(tlpThongKe, 0, 1);
            tlpGoc.Controls.Add(cardTim, 0, 2);
            tlpGoc.Controls.Add(tlpThan, 0, 3);
            tlpGoc.MinimumSize = new Size(900, 672);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblQuanLyTonKho);
            pnlDau.Controls.Add(lblTheoDoiTonTheoMauKichC);
            pnlDau.Name = "pnlDau";
            // 
            // lblQuanLyTonKho
            // 
            lblQuanLyTonKho.AutoSize = true;
            lblQuanLyTonKho.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyTonKho.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLyTonKho.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLyTonKho.Name = "lblQuanLyTonKho";
            lblQuanLyTonKho.Location = new Point(0, 0);
            lblQuanLyTonKho.Text = "Quản lý tồn kho";
            // 
            // lblTheoDoiTonTheoMauKichC
            // 
            lblTheoDoiTonTheoMauKichC.AutoSize = true;
            lblTheoDoiTonTheoMauKichC.BackColor = Color.FromArgb(253, 246, 248);
            lblTheoDoiTonTheoMauKichC.Font = new Font("Segoe UI", 10F);
            lblTheoDoiTonTheoMauKichC.ForeColor = Color.FromArgb(122, 122, 133);
            lblTheoDoiTonTheoMauKichC.Name = "lblTheoDoiTonTheoMauKichC";
            lblTheoDoiTonTheoMauKichC.Location = new Point(0, 38);
            lblTheoDoiTonTheoMauKichC.Text = "";
            // 
            // tlpThongKe
            // 
            tlpThongKe.BackColor = Color.FromArgb(253, 246, 248);
            tlpThongKe.Dock = DockStyle.Fill;
            tlpThongKe.ColumnCount = 4;
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThongKe.RowCount = 1;
            tlpThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThongKe.Controls.Add(cardSanPham, 0, 0);
            tlpThongKe.Controls.Add(cardTongTon, 1, 0);
            tlpThongKe.Controls.Add(cardSapHet, 2, 0);
            tlpThongKe.Controls.Add(cardHetHang, 3, 0);
            tlpThongKe.Margin = new Padding(0, 0, 0, 0);
            tlpThongKe.Name = "tlpThongKe";
            // 
            // cardSanPham
            // 
            cardSanPham.BackColor = Color.FromArgb(253, 246, 248);
            cardSanPham.Radius = 8;
            cardSanPham.Dock = DockStyle.Fill;
            cardSanPham.Controls.Add(lbl1);
            cardSanPham.Controls.Add(lblSanPham);
            cardSanPham.Margin = new Padding(0, 0, 10, 10);
            cardSanPham.Name = "cardSanPham";
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.White;
            lbl1.Font = new Font("Segoe UI", 9F);
            lbl1.ForeColor = Color.FromArgb(122, 122, 133);
            lbl1.Name = "lbl1";
            lbl1.Location = new Point(14, 10);
            lbl1.Text = "Sản phẩm";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.BackColor = Color.White;
            lblSanPham.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Location = new Point(12, 26);
            lblSanPham.Text = "0";
            // 
            // cardTongTon
            // 
            cardTongTon.BackColor = Color.FromArgb(253, 246, 248);
            cardTongTon.Radius = 8;
            cardTongTon.Dock = DockStyle.Fill;
            cardTongTon.Controls.Add(lbl2);
            cardTongTon.Controls.Add(lblTongTon);
            cardTongTon.Margin = new Padding(0, 0, 10, 10);
            cardTongTon.Name = "cardTongTon";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.BackColor = Color.White;
            lbl2.Font = new Font("Segoe UI", 9F);
            lbl2.ForeColor = Color.FromArgb(122, 122, 133);
            lbl2.Name = "lbl2";
            lbl2.Location = new Point(14, 10);
            lbl2.Text = "Tổng tồn";
            // 
            // lblTongTon
            // 
            lblTongTon.AutoSize = true;
            lblTongTon.BackColor = Color.White;
            lblTongTon.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTongTon.ForeColor = Color.FromArgb(43, 43, 51);
            lblTongTon.Name = "lblTongTon";
            lblTongTon.Location = new Point(12, 26);
            lblTongTon.Text = "0";
            // 
            // cardSapHet
            // 
            cardSapHet.BackColor = Color.FromArgb(253, 246, 248);
            cardSapHet.Radius = 8;
            cardSapHet.Dock = DockStyle.Fill;
            cardSapHet.Controls.Add(lblBienTheSapHetCon15);
            cardSapHet.Controls.Add(lblSapHet);
            cardSapHet.Margin = new Padding(0, 0, 10, 10);
            cardSapHet.Name = "cardSapHet";
            // 
            // lblBienTheSapHetCon15
            // 
            lblBienTheSapHetCon15.AutoSize = true;
            lblBienTheSapHetCon15.BackColor = Color.White;
            lblBienTheSapHetCon15.Font = new Font("Segoe UI", 9F);
            lblBienTheSapHetCon15.ForeColor = Color.FromArgb(122, 122, 133);
            lblBienTheSapHetCon15.Name = "lblBienTheSapHetCon15";
            lblBienTheSapHetCon15.Location = new Point(14, 10);
            lblBienTheSapHetCon15.Text = "Biến thể sắp hết (còn 1 - 5)";
            // 
            // lblSapHet
            // 
            lblSapHet.AutoSize = true;
            lblSapHet.BackColor = Color.White;
            lblSapHet.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSapHet.ForeColor = Color.FromArgb(43, 43, 51);
            lblSapHet.Name = "lblSapHet";
            lblSapHet.Location = new Point(12, 26);
            lblSapHet.Text = "0";
            // 
            // cardHetHang
            // 
            cardHetHang.BackColor = Color.FromArgb(253, 246, 248);
            cardHetHang.Radius = 8;
            cardHetHang.Dock = DockStyle.Fill;
            cardHetHang.Controls.Add(lblBienTheDaHetHangTon0);
            cardHetHang.Controls.Add(lblHetHang);
            cardHetHang.Margin = new Padding(0, 0, 0, 10);
            cardHetHang.Name = "cardHetHang";
            // 
            // lblBienTheDaHetHangTon0
            // 
            lblBienTheDaHetHangTon0.AutoSize = true;
            lblBienTheDaHetHangTon0.BackColor = Color.White;
            lblBienTheDaHetHangTon0.Font = new Font("Segoe UI", 9F);
            lblBienTheDaHetHangTon0.ForeColor = Color.FromArgb(122, 122, 133);
            lblBienTheDaHetHangTon0.Name = "lblBienTheDaHetHangTon0";
            lblBienTheDaHetHangTon0.Location = new Point(14, 10);
            lblBienTheDaHetHangTon0.Text = "Biến thể đã hết hàng (tồn 0)";
            // 
            // lblHetHang
            // 
            lblHetHang.AutoSize = true;
            lblHetHang.BackColor = Color.White;
            lblHetHang.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHetHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblHetHang.Name = "lblHetHang";
            lblHetHang.Location = new Point(12, 26);
            lblHetHang.Text = "0";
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
            tlpTim.ColumnCount = 7;
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            tlpTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            tlpTim.RowCount = 1;
            tlpTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTim.Controls.Add(pnlTim, 0, 0);
            tlpTim.Controls.Add(pnlThuongHieu, 1, 0);
            tlpTim.Controls.Add(pnlMau, 2, 0);
            tlpTim.Controls.Add(pnlCo, 3, 0);
            tlpTim.Controls.Add(pnlTrangThai, 4, 0);
            tlpTim.Controls.Add(btnTimKiem, 5, 0);
            tlpTim.Controls.Add(btnKiemKe, 6, 0);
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
            txtTim.Size = new Size(355, 18);
            // 
            // pnlThuongHieu
            // 
            pnlThuongHieu.BackColor = Color.White;
            pnlThuongHieu.Dock = DockStyle.Fill;
            pnlThuongHieu.Controls.Add(cboThuongHieu);
            pnlThuongHieu.Margin = new Padding(0, 0, 8, 0);
            pnlThuongHieu.Name = "pnlThuongHieu";
            // 
            // cboThuongHieu
            // 
            cboThuongHieu.BackColor = Color.White;
            cboThuongHieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuongHieu.Font = new Font("Segoe UI", 10F);
            cboThuongHieu.Name = "cboThuongHieu";
            cboThuongHieu.Location = new Point(8, 10);
            cboThuongHieu.Size = new Size(166, 25);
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
            cboMau.Size = new Size(126, 25);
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
            cboCo.Size = new Size(126, 25);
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
            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Hết hàng", "Sắp hết hàng", "Đủ hàng" });
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Location = new Point(8, 10);
            cboTrangThai.Size = new Size(136, 25);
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
            // btnKiemKe
            // 
            btnKiemKe.BackColor = Color.White;
            btnKiemKe.BorderColor = Color.FromArgb(226, 191, 204);
            btnKiemKe.NormalColor = Color.White;
            btnKiemKe.HoverColor = Color.FromArgb(253, 241, 244);
            btnKiemKe.Radius = 8;
            btnKiemKe.Dock = DockStyle.Fill;
            btnKiemKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKiemKe.ForeColor = Color.FromArgb(168, 95, 119);
            btnKiemKe.Margin = new Padding(8, 0, 0, 0);
            btnKiemKe.Name = "btnKiemKe";
            btnKiemKe.Text = "Kiểm kê";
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
            tlpThan.Controls.Add(cardDanhSach, 0, 0);
            tlpThan.Controls.Add(cardLichSu, 1, 0);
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
            tlpDanhSach.Controls.Add(lblTonKhoTheoBienThe, 0, 0);
            tlpDanhSach.Controls.Add(grid, 0, 1);
            tlpDanhSach.Controls.Add(lblGhiChu, 0, 2);
            tlpDanhSach.Name = "tlpDanhSach";
            tlpDanhSach.Padding = new Padding(13, 10, 13, 6);
            // 
            // lblTonKhoTheoBienThe
            // 
            lblTonKhoTheoBienThe.AutoSize = true;
            lblTonKhoTheoBienThe.BackColor = Color.White;
            lblTonKhoTheoBienThe.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTonKhoTheoBienThe.ForeColor = Color.FromArgb(43, 43, 51);
            lblTonKhoTheoBienThe.Name = "lblTonKhoTheoBienThe";
            lblTonKhoTheoBienThe.Text = "Tồn kho theo biến thể";
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colMau, colCo, colTon, colTT });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.BackColor = Color.White;
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            lblGhiChu.ForeColor = Color.FromArgb(122, 122, 133);
            lblGhiChu.Margin = new Padding(0, 6, 0, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Ngưỡng cảnh báo: tồn từ 5 sản phẩm trở xuống.";
            // 
            // cardLichSu
            // 
            cardLichSu.BackColor = Color.FromArgb(253, 246, 248);
            cardLichSu.Radius = 8;
            cardLichSu.Dock = DockStyle.Fill;
            cardLichSu.Controls.Add(tlpLichSu);
            cardLichSu.Margin = new Padding(0, 0, 0, 0);
            cardLichSu.Name = "cardLichSu";
            // 
            // tlpLichSu
            // 
            tlpLichSu.BackColor = Color.White;
            tlpLichSu.Dock = DockStyle.Fill;
            tlpLichSu.ColumnCount = 1;
            tlpLichSu.RowCount = 2;
            tlpLichSu.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpLichSu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLichSu.Controls.Add(pnlDauLichSu, 0, 0);
            tlpLichSu.Controls.Add(gridLS, 0, 1);
            tlpLichSu.Name = "tlpLichSu";
            tlpLichSu.Padding = new Padding(13, 10, 13, 11);
            // 
            // pnlDauLichSu
            // 
            pnlDauLichSu.BackColor = Color.White;
            pnlDauLichSu.Dock = DockStyle.Fill;
            pnlDauLichSu.Controls.Add(lblTieuDeLS);
            pnlDauLichSu.Controls.Add(lblPhuLS);
            pnlDauLichSu.Name = "pnlDauLichSu";
            // 
            // lblTieuDeLS
            // 
            lblTieuDeLS.AutoSize = true;
            lblTieuDeLS.BackColor = Color.White;
            lblTieuDeLS.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTieuDeLS.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeLS.Name = "lblTieuDeLS";
            lblTieuDeLS.Location = new Point(0, 0);
            lblTieuDeLS.Text = "Lịch sử biến động";
            // 
            // lblPhuLS
            // 
            lblPhuLS.AutoSize = true;
            lblPhuLS.BackColor = Color.White;
            lblPhuLS.Font = new Font("Segoe UI", 8.5F);
            lblPhuLS.ForeColor = Color.FromArgb(122, 122, 133);
            lblPhuLS.Name = "lblPhuLS";
            lblPhuLS.Location = new Point(0, 23);
            // 
            // gridLS
            // 
            gridLS.BackColor = Color.White;
            gridLS.Columns.AddRange(new DataGridViewColumn[] { colGio, colGD, colSL, colTonGridLS });
            gridLS.Dock = DockStyle.Fill;
            gridLS.Name = "gridLS";
            gridLS.AllowUserToAddRows = false;
            gridLS.AllowUserToDeleteRows = false;
            gridLS.ReadOnly = true;
            gridLS.RowHeadersVisible = false;
            // 
            // colMa
            // 
            colMa.FillWeight = 13F;
            colMa.HeaderText = "Mã SP";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 30F;
            colTen.HeaderText = "Sản phẩm";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colMau
            // 
            colMau.FillWeight = 16F;
            colMau.HeaderText = "Màu";
            colMau.Name = "colMau";
            colMau.ReadOnly = true;
            // 
            // colCo
            // 
            colCo.FillWeight = 9F;
            colCo.HeaderText = "Cỡ";
            colCo.Name = "colCo";
            colCo.ReadOnly = true;
            // 
            // colTon
            // 
            colTon.FillWeight = 9F;
            colTon.HeaderText = "Tồn";
            colTon.Name = "colTon";
            colTon.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 23F;
            colTT.HeaderText = "Trạng thái";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // colGio
            // 
            colGio.FillWeight = 26F;
            colGio.HeaderText = "Thời gian";
            colGio.Name = "colGio";
            colGio.ReadOnly = true;
            // 
            // colGD
            // 
            colGD.FillWeight = 38F;
            colGD.HeaderText = "Giao dịch";
            colGD.Name = "colGD";
            colGD.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 15F;
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // colTonGridLS
            // 
            colTonGridLS.FillWeight = 15F;
            colTonGridLS.HeaderText = "Tồn";
            colTonGridLS.Name = "colTonGridLS";
            colTonGridLS.ReadOnly = true;
            // 
            // UcTonKho
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcTonKho";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            tlpThongKe.ResumeLayout(false);
            cardSanPham.ResumeLayout(false);
            cardTongTon.ResumeLayout(false);
            cardSapHet.ResumeLayout(false);
            cardHetHang.ResumeLayout(false);
            cardTim.ResumeLayout(false);
            tlpTim.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlThuongHieu.ResumeLayout(false);
            pnlMau.ResumeLayout(false);
            pnlCo.ResumeLayout(false);
            pnlTrangThai.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            cardDanhSach.ResumeLayout(false);
            tlpDanhSach.ResumeLayout(false);
            cardLichSu.ResumeLayout(false);
            tlpLichSu.ResumeLayout(false);
            pnlDauLichSu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThongKe, tlpTim, tlpThan, tlpDanhSach, tlpLichSu;
        private Panel pnlDau, pnlDauLichSu;
        private Label lblQuanLyTonKho, lblTheoDoiTonTheoMauKichC, lbl1, lblSanPham, lbl2, lblTongTon, lblBienTheSapHetCon15, lblSapHet, lblBienTheDaHetHangTon0, lblHetHang, lblTonKhoTheoBienThe, lblGhiChu, lblTieuDeLS, lblPhuLS;
        private RoundedPanel cardSanPham, cardTongTon, cardSapHet, cardHetHang, cardTim, pnlTim, pnlThuongHieu, pnlMau, pnlCo, pnlTrangThai, cardDanhSach, cardLichSu;
        private TextBox txtTim;
        private ComboBox cboThuongHieu, cboMau, cboCo, cboTrangThai;
        private RoundedButton btnTimKiem, btnKiemKe;
        private DataGridView grid, gridLS;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colMau;
        private DataGridViewTextBoxColumn colCo;
        private DataGridViewTextBoxColumn colTon;
        private DataGridViewTextBoxColumn colTT;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colGD;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colTonGridLS;
    }
}
