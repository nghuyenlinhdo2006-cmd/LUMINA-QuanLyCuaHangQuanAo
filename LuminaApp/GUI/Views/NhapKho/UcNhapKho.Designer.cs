using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.NhapKho
{
    partial class UcNhapKho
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
            lblLapPhieuNhap = new Label();
            lblNhapHangTheoNhaCungCap = new Label();
            cardThongTin = new RoundedPanel();
            tlpThongTin = new TableLayoutPanel();
            tlpTieuDeThongTin = new TableLayoutPanel();
            lblThongTinPhieuNhap = new Label();
            btnDanhSachPhieuNhap = new RoundedButton();
            tlpForm = new TableLayoutPanel();
            lblNhaCungCap = new Label();
            lblNgayNhap = new Label();
            lblMaPhieuDuKien = new Label();
            pnlNcc = new RoundedPanel();
            cboNcc = new ComboBox();
            pnlNgay = new RoundedPanel();
            txtNgay = new TextBox();
            pnlMaPhieu = new RoundedPanel();
            txtMaPhieu = new TextBox();
            lblLienHeNhaCungCap = new Label();
            lblGhiChuPhieuNhap = new Label();
            pnlLienHe = new RoundedPanel();
            txtLienHe = new TextBox();
            pnlGhiChu = new RoundedPanel();
            txtGhiChu = new TextBox();
            cardNhapDong = new RoundedPanel();
            tlpNhapDong = new TableLayoutPanel();
            lblSanPhamNhapKho = new Label();
            tlpDongNhap = new TableLayoutPanel();
            lblSanPham = new Label();
            lblMauSac = new Label();
            lblKichCo = new Label();
            lblSoLuong = new Label();
            lblDonGiaNhap = new Label();
            pnlSp = new RoundedPanel();
            cboSp = new ComboBox();
            pnlMau = new RoundedPanel();
            cboMau = new ComboBox();
            pnlCo = new RoundedPanel();
            cboCo = new ComboBox();
            pnlSl = new RoundedPanel();
            txtSl = new TextBox();
            pnlGia = new RoundedPanel();
            txtGia = new TextBox();
            btnThemSanPham = new RoundedButton();
            pnlThongTinDong = new RoundedPanel();
            lblThongTinDong = new Label();
            tlpPhanDuoi = new TableLayoutPanel();
            cardLuoi = new RoundedPanel();
            tlpLuoi = new TableLayoutPanel();
            tlpTieuDeLuoi = new TableLayoutPanel();
            lblChiTietPhieuNhap = new Label();
            lblSoDongTren = new Label();
            grid = new DataGridView();
            cardTomTat = new RoundedPanel();
            tlpTomTat = new TableLayoutPanel();
            lblTomTatPhieuNhap = new Label();
            tlpSoLieu = new TableLayoutPanel();
            lbl1 = new Label();
            lblSumNcc = new Label();
            lblNguoiLapPhieu = new Label();
            lblSumNguoi = new Label();
            lblSoDong = new Label();
            lblSumDong = new Label();
            lblTongSoLuong = new Label();
            lblSumSl = new Label();
            pnlTong = new Panel();
            lblTongTienNhap = new Label();
            lblTong = new Label();
            flpNut = new FlowLayoutPanel();
            btnXacNhanNhap = new RoundedButton();
            btnLuuNhap = new RoundedButton();
            colMa = new DataGridViewTextBoxColumn();
            colSP = new DataGridViewTextBoxColumn();
            colMau = new DataGridViewTextBoxColumn();
            colCo = new DataGridViewTextBoxColumn();
            colTon = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            colXoa = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardThongTin.SuspendLayout();
            tlpThongTin.SuspendLayout();
            tlpTieuDeThongTin.SuspendLayout();
            tlpForm.SuspendLayout();
            pnlNcc.SuspendLayout();
            pnlNgay.SuspendLayout();
            pnlMaPhieu.SuspendLayout();
            pnlLienHe.SuspendLayout();
            pnlGhiChu.SuspendLayout();
            cardNhapDong.SuspendLayout();
            tlpNhapDong.SuspendLayout();
            tlpDongNhap.SuspendLayout();
            pnlSp.SuspendLayout();
            pnlMau.SuspendLayout();
            pnlCo.SuspendLayout();
            pnlSl.SuspendLayout();
            pnlGia.SuspendLayout();
            pnlThongTinDong.SuspendLayout();
            tlpPhanDuoi.SuspendLayout();
            cardLuoi.SuspendLayout();
            tlpLuoi.SuspendLayout();
            tlpTieuDeLuoi.SuspendLayout();
            cardTomTat.SuspendLayout();
            tlpTomTat.SuspendLayout();
            tlpSoLieu.SuspendLayout();
            pnlTong.SuspendLayout();
            flpNut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 4;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 198F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(cardThongTin, 0, 1);
            tlpGoc.Controls.Add(cardNhapDong, 0, 2);
            tlpGoc.Controls.Add(tlpPhanDuoi, 0, 3);
            tlpGoc.MinimumSize = new Size(1000, 728);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblLapPhieuNhap);
            pnlDau.Controls.Add(lblNhapHangTheoNhaCungCap);
            pnlDau.Name = "pnlDau";
            // 
            // lblLapPhieuNhap
            // 
            lblLapPhieuNhap.AutoSize = true;
            lblLapPhieuNhap.BackColor = Color.FromArgb(253, 246, 248);
            lblLapPhieuNhap.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLapPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblLapPhieuNhap.Name = "lblLapPhieuNhap";
            lblLapPhieuNhap.Location = new Point(0, 0);
            lblLapPhieuNhap.Text = "Lập phiếu nhập";
            // 
            // lblNhapHangTheoNhaCungCap
            // 
            lblNhapHangTheoNhaCungCap.AutoSize = true;
            lblNhapHangTheoNhaCungCap.BackColor = Color.FromArgb(253, 246, 248);
            lblNhapHangTheoNhaCungCap.Font = new Font("Segoe UI", 10F);
            lblNhapHangTheoNhaCungCap.ForeColor = Color.FromArgb(122, 122, 133);
            lblNhapHangTheoNhaCungCap.Name = "lblNhapHangTheoNhaCungCap";
            lblNhapHangTheoNhaCungCap.Location = new Point(0, 38);
            lblNhapHangTheoNhaCungCap.Text = "";
            // 
            // cardThongTin
            // 
            cardThongTin.BackColor = Color.FromArgb(253, 246, 248);
            cardThongTin.Radius = 8;
            cardThongTin.Dock = DockStyle.Fill;
            cardThongTin.Controls.Add(tlpThongTin);
            cardThongTin.Margin = new Padding(0, 0, 0, 10);
            cardThongTin.Name = "cardThongTin";
            // 
            // tlpThongTin
            // 
            tlpThongTin.BackColor = Color.White;
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.ColumnCount = 1;
            tlpThongTin.RowCount = 2;
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThongTin.Controls.Add(tlpTieuDeThongTin, 0, 0);
            tlpThongTin.Controls.Add(tlpForm, 0, 1);
            tlpThongTin.Name = "tlpThongTin";
            tlpThongTin.Padding = new Padding(13, 6, 13, 5);
            // 
            // tlpTieuDeThongTin
            // 
            tlpTieuDeThongTin.BackColor = Color.White;
            tlpTieuDeThongTin.Dock = DockStyle.Fill;
            tlpTieuDeThongTin.ColumnCount = 2;
            tlpTieuDeThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTieuDeThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tlpTieuDeThongTin.RowCount = 1;
            tlpTieuDeThongTin.Controls.Add(lblThongTinPhieuNhap, 0, 0);
            tlpTieuDeThongTin.Controls.Add(btnDanhSachPhieuNhap, 1, 0);
            tlpTieuDeThongTin.Name = "tlpTieuDeThongTin";
            // 
            // lblThongTinPhieuNhap
            // 
            lblThongTinPhieuNhap.Anchor = AnchorStyles.Left;
            lblThongTinPhieuNhap.AutoSize = true;
            lblThongTinPhieuNhap.BackColor = Color.White;
            lblThongTinPhieuNhap.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblThongTinPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblThongTinPhieuNhap.Name = "lblThongTinPhieuNhap";
            lblThongTinPhieuNhap.Text = "Thông tin phiếu nhập";
            // 
            // btnDanhSachPhieuNhap
            // 
            btnDanhSachPhieuNhap.BackColor = Color.White;
            btnDanhSachPhieuNhap.BorderColor = Color.FromArgb(226, 191, 204);
            btnDanhSachPhieuNhap.NormalColor = Color.White;
            btnDanhSachPhieuNhap.HoverColor = Color.FromArgb(253, 241, 244);
            btnDanhSachPhieuNhap.Radius = 8;
            btnDanhSachPhieuNhap.Dock = DockStyle.Fill;
            btnDanhSachPhieuNhap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDanhSachPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            btnDanhSachPhieuNhap.Margin = new Padding(0, 0, 0, 2);
            btnDanhSachPhieuNhap.Name = "btnDanhSachPhieuNhap";
            btnDanhSachPhieuNhap.Text = "Danh sách phiếu nhập";
            // 
            // tlpForm
            // 
            tlpForm.BackColor = Color.White;
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.ColumnCount = 3;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            tlpForm.RowCount = 4;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpForm.Controls.Add(lblNhaCungCap, 0, 0);
            tlpForm.Controls.Add(lblNgayNhap, 1, 0);
            tlpForm.Controls.Add(lblMaPhieuDuKien, 2, 0);
            tlpForm.Controls.Add(pnlNcc, 0, 1);
            tlpForm.Controls.Add(pnlNgay, 1, 1);
            tlpForm.Controls.Add(pnlMaPhieu, 2, 1);
            tlpForm.Controls.Add(lblLienHeNhaCungCap, 0, 2);
            tlpForm.Controls.Add(lblGhiChuPhieuNhap, 1, 2);
            tlpForm.Controls.Add(pnlLienHe, 0, 3);
            tlpForm.Controls.Add(pnlGhiChu, 1, 3);
            tlpForm.SetColumnSpan(pnlGhiChu, 2);
            tlpForm.Name = "tlpForm";
            // 
            // lblNhaCungCap
            // 
            lblNhaCungCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNhaCungCap.AutoSize = true;
            lblNhaCungCap.BackColor = Color.White;
            lblNhaCungCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblNhaCungCap.Margin = new Padding(0, 0, 0, 2);
            lblNhaCungCap.Name = "lblNhaCungCap";
            lblNhaCungCap.Text = "Nhà cung cấp";
            // 
            // lblNgayNhap
            // 
            lblNgayNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNgayNhap.AutoSize = true;
            lblNgayNhap.BackColor = Color.White;
            lblNgayNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblNgayNhap.Margin = new Padding(0, 0, 0, 2);
            lblNgayNhap.Name = "lblNgayNhap";
            lblNgayNhap.Text = "Ngày nhập";
            // 
            // lblMaPhieuDuKien
            // 
            lblMaPhieuDuKien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMaPhieuDuKien.AutoSize = true;
            lblMaPhieuDuKien.BackColor = Color.White;
            lblMaPhieuDuKien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaPhieuDuKien.ForeColor = Color.FromArgb(43, 43, 51);
            lblMaPhieuDuKien.Margin = new Padding(0, 0, 0, 2);
            lblMaPhieuDuKien.Name = "lblMaPhieuDuKien";
            lblMaPhieuDuKien.Text = "Mã phiếu dự kiến";
            // 
            // pnlNcc
            // 
            pnlNcc.BackColor = Color.White;
            pnlNcc.Dock = DockStyle.Fill;
            pnlNcc.Controls.Add(cboNcc);
            pnlNcc.Margin = new Padding(0, 0, 10, 0);
            pnlNcc.Name = "pnlNcc";
            // 
            // cboNcc
            // 
            cboNcc.BackColor = Color.White;
            cboNcc.Items.AddRange(new object[] { "Dệt may Việt Thành", "Thời trang Minh Long" });
            cboNcc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNcc.Font = new Font("Segoe UI", 10F);
            cboNcc.Name = "cboNcc";
            cboNcc.Location = new Point(8, 6);
            cboNcc.Size = new Size(450, 25);
            // 
            // pnlNgay
            // 
            pnlNgay.BackColor = Color.White;
            pnlNgay.Dock = DockStyle.Fill;
            pnlNgay.Controls.Add(txtNgay);
            pnlNgay.Margin = new Padding(0, 0, 10, 0);
            pnlNgay.Name = "pnlNgay";
            // 
            // txtNgay
            // 
            txtNgay.BackColor = Color.White;
            txtNgay.BorderStyle = BorderStyle.None;
            txtNgay.PlaceholderText = "dd/MM/yyyy";
            txtNgay.Font = new Font("Segoe UI", 10F);
            txtNgay.Name = "txtNgay";
            txtNgay.Location = new Point(8, 10);
            txtNgay.Size = new Size(362, 18);
            txtNgay.Text = "12/12/2026";
            // 
            // pnlMaPhieu
            // 
            pnlMaPhieu.BackColor = Color.White;
            pnlMaPhieu.FillColor = Color.FromArgb(248, 245, 246);
            pnlMaPhieu.Dock = DockStyle.Fill;
            pnlMaPhieu.Controls.Add(txtMaPhieu);
            pnlMaPhieu.Margin = new Padding(0, 0, 0, 0);
            pnlMaPhieu.Name = "pnlMaPhieu";
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.BackColor = Color.FromArgb(248, 245, 246);
            txtMaPhieu.BorderStyle = BorderStyle.None;
            txtMaPhieu.ReadOnly = true;
            txtMaPhieu.Font = new Font("Segoe UI", 10F);
            txtMaPhieu.ForeColor = Color.FromArgb(122, 122, 133);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.Location = new Point(8, 10);
            txtMaPhieu.Size = new Size(373, 18);
            // 
            // lblLienHeNhaCungCap
            // 
            lblLienHeNhaCungCap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLienHeNhaCungCap.AutoSize = true;
            lblLienHeNhaCungCap.BackColor = Color.White;
            lblLienHeNhaCungCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLienHeNhaCungCap.ForeColor = Color.FromArgb(43, 43, 51);
            lblLienHeNhaCungCap.Margin = new Padding(0, 0, 0, 2);
            lblLienHeNhaCungCap.Name = "lblLienHeNhaCungCap";
            lblLienHeNhaCungCap.Text = "Liên hệ nhà cung cấp";
            // 
            // lblGhiChuPhieuNhap
            // 
            lblGhiChuPhieuNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGhiChuPhieuNhap.AutoSize = true;
            lblGhiChuPhieuNhap.BackColor = Color.White;
            lblGhiChuPhieuNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGhiChuPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblGhiChuPhieuNhap.Margin = new Padding(0, 0, 0, 2);
            lblGhiChuPhieuNhap.Name = "lblGhiChuPhieuNhap";
            lblGhiChuPhieuNhap.Text = "Ghi chú phiếu nhập";
            // 
            // pnlLienHe
            // 
            pnlLienHe.BackColor = Color.White;
            pnlLienHe.FillColor = Color.FromArgb(248, 245, 246);
            pnlLienHe.Dock = DockStyle.Fill;
            pnlLienHe.Controls.Add(txtLienHe);
            pnlLienHe.Margin = new Padding(0, 0, 10, 0);
            pnlLienHe.Name = "pnlLienHe";
            // 
            // txtLienHe
            // 
            txtLienHe.BackColor = Color.FromArgb(248, 245, 246);
            txtLienHe.BorderStyle = BorderStyle.None;
            txtLienHe.ReadOnly = true;
            txtLienHe.Font = new Font("Segoe UI", 10F);
            txtLienHe.ForeColor = Color.FromArgb(122, 122, 133);
            txtLienHe.Name = "txtLienHe";
            txtLienHe.Location = new Point(8, 16);
            txtLienHe.Size = new Size(450, 18);
            // 
            // pnlGhiChu
            // 
            pnlGhiChu.BackColor = Color.White;
            pnlGhiChu.Dock = DockStyle.Fill;
            pnlGhiChu.Controls.Add(txtGhiChu);
            pnlGhiChu.Margin = new Padding(0, 0, 0, 0);
            pnlGhiChu.Name = "pnlGhiChu";
            // 
            // txtGhiChu
            // 
            txtGhiChu.BackColor = Color.White;
            txtGhiChu.BorderStyle = BorderStyle.None;
            txtGhiChu.PlaceholderText = "Ví dụ: Nhập đợt hàng mùa hè, giao tại kho Quận 3...";
            txtGhiChu.Font = new Font("Segoe UI", 10F);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Location = new Point(8, 16);
            txtGhiChu.Size = new Size(760, 18);
            // 
            // cardNhapDong
            // 
            cardNhapDong.BackColor = Color.FromArgb(253, 246, 248);
            cardNhapDong.Radius = 8;
            cardNhapDong.Dock = DockStyle.Fill;
            cardNhapDong.Controls.Add(tlpNhapDong);
            cardNhapDong.Margin = new Padding(0, 0, 0, 10);
            cardNhapDong.Name = "cardNhapDong";
            // 
            // tlpNhapDong
            // 
            tlpNhapDong.BackColor = Color.White;
            tlpNhapDong.Dock = DockStyle.Fill;
            tlpNhapDong.ColumnCount = 1;
            tlpNhapDong.RowCount = 3;
            tlpNhapDong.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpNhapDong.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpNhapDong.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNhapDong.Controls.Add(lblSanPhamNhapKho, 0, 0);
            tlpNhapDong.Controls.Add(tlpDongNhap, 0, 1);
            tlpNhapDong.Controls.Add(pnlThongTinDong, 0, 2);
            tlpNhapDong.Name = "tlpNhapDong";
            tlpNhapDong.Padding = new Padding(13, 6, 13, 6);
            // 
            // lblSanPhamNhapKho
            // 
            lblSanPhamNhapKho.AutoSize = true;
            lblSanPhamNhapKho.BackColor = Color.White;
            lblSanPhamNhapKho.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSanPhamNhapKho.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPhamNhapKho.Name = "lblSanPhamNhapKho";
            lblSanPhamNhapKho.Text = "Sản phẩm nhập kho";
            // 
            // tlpDongNhap
            // 
            tlpDongNhap.BackColor = Color.White;
            tlpDongNhap.Dock = DockStyle.Fill;
            tlpDongNhap.ColumnCount = 6;
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpDongNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpDongNhap.RowCount = 2;
            tlpDongNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpDongNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDongNhap.Controls.Add(lblSanPham, 0, 0);
            tlpDongNhap.Controls.Add(lblMauSac, 1, 0);
            tlpDongNhap.Controls.Add(lblKichCo, 2, 0);
            tlpDongNhap.Controls.Add(lblSoLuong, 3, 0);
            tlpDongNhap.Controls.Add(lblDonGiaNhap, 4, 0);
            tlpDongNhap.Controls.Add(pnlSp, 0, 1);
            tlpDongNhap.Controls.Add(pnlMau, 1, 1);
            tlpDongNhap.Controls.Add(pnlCo, 2, 1);
            tlpDongNhap.Controls.Add(pnlSl, 3, 1);
            tlpDongNhap.Controls.Add(pnlGia, 4, 1);
            tlpDongNhap.Controls.Add(btnThemSanPham, 5, 1);
            tlpDongNhap.Name = "tlpDongNhap";
            // 
            // lblSanPham
            // 
            lblSanPham.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSanPham.AutoSize = true;
            lblSanPham.BackColor = Color.White;
            lblSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPham.Margin = new Padding(0, 0, 0, 2);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Text = "Sản phẩm";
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
            // lblDonGiaNhap
            // 
            lblDonGiaNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDonGiaNhap.AutoSize = true;
            lblDonGiaNhap.BackColor = Color.White;
            lblDonGiaNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDonGiaNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblDonGiaNhap.Margin = new Padding(0, 0, 0, 2);
            lblDonGiaNhap.Name = "lblDonGiaNhap";
            lblDonGiaNhap.Text = "Đơn giá nhập";
            // 
            // pnlSp
            // 
            pnlSp.BackColor = Color.White;
            pnlSp.Dock = DockStyle.Fill;
            pnlSp.Controls.Add(cboSp);
            pnlSp.Margin = new Padding(0, 0, 8, 0);
            pnlSp.Name = "pnlSp";
            // 
            // cboSp
            // 
            cboSp.BackColor = Color.White;
            cboSp.DropDownStyle = ComboBoxStyle.DropDown;
            cboSp.Font = new Font("Segoe UI", 10F);
            cboSp.Name = "cboSp";
            cboSp.Location = new Point(8, 5);
            cboSp.Size = new Size(363, 25);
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
            cboMau.Location = new Point(8, 5);
            cboMau.Size = new Size(150, 25);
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
            cboCo.Location = new Point(8, 5);
            cboCo.Size = new Size(101, 25);
            // 
            // pnlSl
            // 
            pnlSl.BackColor = Color.White;
            pnlSl.Dock = DockStyle.Fill;
            pnlSl.Controls.Add(txtSl);
            pnlSl.Margin = new Padding(0, 0, 8, 0);
            pnlSl.Name = "pnlSl";
            // 
            // txtSl
            // 
            txtSl.BackColor = Color.White;
            txtSl.BorderStyle = BorderStyle.None;
            txtSl.Font = new Font("Segoe UI", 10F);
            txtSl.Name = "txtSl";
            txtSl.Location = new Point(8, 8);
            txtSl.Size = new Size(126, 18);
            txtSl.Text = "1";
            // 
            // pnlGia
            // 
            pnlGia.BackColor = Color.White;
            pnlGia.Dock = DockStyle.Fill;
            pnlGia.Controls.Add(txtGia);
            pnlGia.Margin = new Padding(0, 0, 8, 0);
            pnlGia.Name = "pnlGia";
            // 
            // txtGia
            // 
            txtGia.BackColor = Color.White;
            txtGia.BorderStyle = BorderStyle.None;
            txtGia.Font = new Font("Segoe UI", 10F);
            txtGia.Name = "txtGia";
            txtGia.Location = new Point(8, 8);
            txtGia.Size = new Size(163, 18);
            // 
            // btnThemSanPham
            // 
            btnThemSanPham.BackColor = Color.White;
            btnThemSanPham.Radius = 8;
            btnThemSanPham.Dock = DockStyle.Fill;
            btnThemSanPham.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemSanPham.Margin = new Padding(0, 0, 0, 0);
            btnThemSanPham.Name = "btnThemSanPham";
            btnThemSanPham.Text = "Thêm sản phẩm";
            // 
            // pnlThongTinDong
            // 
            pnlThongTinDong.BackColor = Color.White;
            pnlThongTinDong.BorderColor = Color.FromArgb(243, 217, 225);
            pnlThongTinDong.FillColor = Color.FromArgb(253, 241, 244);
            pnlThongTinDong.Dock = DockStyle.Fill;
            pnlThongTinDong.Controls.Add(lblThongTinDong);
            pnlThongTinDong.Margin = new Padding(0, 2, 0, 0);
            pnlThongTinDong.Name = "pnlThongTinDong";
            // 
            // lblThongTinDong
            // 
            lblThongTinDong.BackColor = Color.FromArgb(255, 255, 255);
            lblThongTinDong.Dock = DockStyle.Fill;
            lblThongTinDong.Font = new Font("Segoe UI", 9F);
            lblThongTinDong.ForeColor = Color.FromArgb(148, 80, 104);
            lblThongTinDong.Name = "lblThongTinDong";
            lblThongTinDong.Padding = new Padding(10, 0, 0, 0);
            lblThongTinDong.TextAlign = ContentAlignment.MiddleLeft;
            lblThongTinDong.Text = "Chọn sản phẩm, màu sắc và kích cỡ để xem tồn kho hiện tại và giá nhập gần nhất.";
            // 
            // tlpPhanDuoi
            // 
            tlpPhanDuoi.BackColor = Color.FromArgb(253, 246, 248);
            tlpPhanDuoi.Dock = DockStyle.Fill;
            tlpPhanDuoi.ColumnCount = 2;
            tlpPhanDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpPhanDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpPhanDuoi.RowCount = 1;
            tlpPhanDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPhanDuoi.Controls.Add(cardLuoi, 0, 0);
            tlpPhanDuoi.Controls.Add(cardTomTat, 1, 0);
            tlpPhanDuoi.Name = "tlpPhanDuoi";
            // 
            // cardLuoi
            // 
            cardLuoi.BackColor = Color.FromArgb(253, 246, 248);
            cardLuoi.Radius = 8;
            cardLuoi.Dock = DockStyle.Fill;
            cardLuoi.Controls.Add(tlpLuoi);
            cardLuoi.Margin = new Padding(0, 0, 11, 0);
            cardLuoi.Name = "cardLuoi";
            // 
            // tlpLuoi
            // 
            tlpLuoi.BackColor = Color.White;
            tlpLuoi.Dock = DockStyle.Fill;
            tlpLuoi.ColumnCount = 1;
            tlpLuoi.RowCount = 2;
            tlpLuoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpLuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLuoi.Controls.Add(tlpTieuDeLuoi, 0, 0);
            tlpLuoi.Controls.Add(grid, 0, 1);
            tlpLuoi.Name = "tlpLuoi";
            tlpLuoi.Padding = new Padding(13, 8, 13, 8);
            // 
            // tlpTieuDeLuoi
            // 
            tlpTieuDeLuoi.BackColor = Color.White;
            tlpTieuDeLuoi.Dock = DockStyle.Fill;
            tlpTieuDeLuoi.ColumnCount = 2;
            tlpTieuDeLuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTieuDeLuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpTieuDeLuoi.RowCount = 1;
            tlpTieuDeLuoi.Controls.Add(lblChiTietPhieuNhap, 0, 0);
            tlpTieuDeLuoi.Controls.Add(lblSoDongTren, 1, 0);
            tlpTieuDeLuoi.Name = "tlpTieuDeLuoi";
            // 
            // lblChiTietPhieuNhap
            // 
            lblChiTietPhieuNhap.Anchor = AnchorStyles.Left;
            lblChiTietPhieuNhap.AutoSize = true;
            lblChiTietPhieuNhap.BackColor = Color.White;
            lblChiTietPhieuNhap.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblChiTietPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblChiTietPhieuNhap.Name = "lblChiTietPhieuNhap";
            lblChiTietPhieuNhap.Text = "Chi tiết phiếu nhập";
            // 
            // lblSoDongTren
            // 
            lblSoDongTren.Anchor = AnchorStyles.Right;
            lblSoDongTren.AutoSize = true;
            lblSoDongTren.BackColor = Color.White;
            lblSoDongTren.Font = new Font("Segoe UI", 8.5F);
            lblSoDongTren.ForeColor = Color.FromArgb(122, 122, 133);
            lblSoDongTren.Name = "lblSoDongTren";
            lblSoDongTren.Text = "0 dòng";
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colSP, colMau, colCo, colTon, colSL, colGia, colTT, colXoa });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            // 
            // cardTomTat
            // 
            cardTomTat.BackColor = Color.FromArgb(253, 246, 248);
            cardTomTat.Radius = 8;
            cardTomTat.Dock = DockStyle.Fill;
            cardTomTat.Controls.Add(tlpTomTat);
            cardTomTat.Margin = new Padding(0, 0, 0, 0);
            cardTomTat.Name = "cardTomTat";
            // 
            // tlpTomTat
            // 
            tlpTomTat.BackColor = Color.White;
            tlpTomTat.Dock = DockStyle.Fill;
            tlpTomTat.ColumnCount = 1;
            tlpTomTat.RowCount = 4;
            tlpTomTat.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpTomTat.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            tlpTomTat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTomTat.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTomTat.Controls.Add(lblTomTatPhieuNhap, 0, 0);
            tlpTomTat.Controls.Add(tlpSoLieu, 0, 1);
            tlpTomTat.Controls.Add(pnlTong, 0, 2);
            tlpTomTat.Controls.Add(flpNut, 0, 3);
            tlpTomTat.Name = "tlpTomTat";
            tlpTomTat.Padding = new Padding(13, 8, 13, 11);
            // 
            // lblTomTatPhieuNhap
            // 
            lblTomTatPhieuNhap.AutoSize = true;
            lblTomTatPhieuNhap.BackColor = Color.White;
            lblTomTatPhieuNhap.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTomTatPhieuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblTomTatPhieuNhap.Name = "lblTomTatPhieuNhap";
            lblTomTatPhieuNhap.Text = "Tóm tắt phiếu nhập";
            // 
            // tlpSoLieu
            // 
            tlpSoLieu.BackColor = Color.White;
            tlpSoLieu.Dock = DockStyle.Fill;
            tlpSoLieu.ColumnCount = 2;
            tlpSoLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpSoLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpSoLieu.RowCount = 4;
            tlpSoLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpSoLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpSoLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpSoLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpSoLieu.Controls.Add(lbl1, 0, 0);
            tlpSoLieu.Controls.Add(lblSumNcc, 1, 0);
            tlpSoLieu.Controls.Add(lblNguoiLapPhieu, 0, 1);
            tlpSoLieu.Controls.Add(lblSumNguoi, 1, 1);
            tlpSoLieu.Controls.Add(lblSoDong, 0, 2);
            tlpSoLieu.Controls.Add(lblSumDong, 1, 2);
            tlpSoLieu.Controls.Add(lblTongSoLuong, 0, 3);
            tlpSoLieu.Controls.Add(lblSumSl, 1, 3);
            tlpSoLieu.Name = "tlpSoLieu";
            // 
            // lbl1
            // 
            lbl1.Anchor = AnchorStyles.Left;
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.White;
            lbl1.Font = new Font("Segoe UI", 9F);
            lbl1.ForeColor = Color.FromArgb(122, 122, 133);
            lbl1.Name = "lbl1";
            lbl1.Text = "Nhà cung cấp";
            // 
            // lblSumNcc
            // 
            lblSumNcc.BackColor = Color.White;
            lblSumNcc.Dock = DockStyle.Fill;
            lblSumNcc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSumNcc.ForeColor = Color.FromArgb(43, 43, 51);
            lblSumNcc.Name = "lblSumNcc";
            lblSumNcc.TextAlign = ContentAlignment.MiddleRight;
            lblSumNcc.Text = "—";
            // 
            // lblNguoiLapPhieu
            // 
            lblNguoiLapPhieu.Anchor = AnchorStyles.Left;
            lblNguoiLapPhieu.AutoSize = true;
            lblNguoiLapPhieu.BackColor = Color.White;
            lblNguoiLapPhieu.Font = new Font("Segoe UI", 9F);
            lblNguoiLapPhieu.ForeColor = Color.FromArgb(122, 122, 133);
            lblNguoiLapPhieu.Name = "lblNguoiLapPhieu";
            lblNguoiLapPhieu.Text = "Người lập phiếu";
            // 
            // lblSumNguoi
            // 
            lblSumNguoi.BackColor = Color.White;
            lblSumNguoi.Dock = DockStyle.Fill;
            lblSumNguoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSumNguoi.ForeColor = Color.FromArgb(43, 43, 51);
            lblSumNguoi.Name = "lblSumNguoi";
            lblSumNguoi.TextAlign = ContentAlignment.MiddleRight;
            lblSumNguoi.Text = "Admin";
            // 
            // lblSoDong
            // 
            lblSoDong.Anchor = AnchorStyles.Left;
            lblSoDong.AutoSize = true;
            lblSoDong.BackColor = Color.White;
            lblSoDong.Font = new Font("Segoe UI", 9F);
            lblSoDong.ForeColor = Color.FromArgb(122, 122, 133);
            lblSoDong.Name = "lblSoDong";
            lblSoDong.Text = "Số dòng";
            // 
            // lblSumDong
            // 
            lblSumDong.BackColor = Color.White;
            lblSumDong.Dock = DockStyle.Fill;
            lblSumDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSumDong.ForeColor = Color.FromArgb(43, 43, 51);
            lblSumDong.Name = "lblSumDong";
            lblSumDong.TextAlign = ContentAlignment.MiddleRight;
            lblSumDong.Text = "0";
            // 
            // lblTongSoLuong
            // 
            lblTongSoLuong.Anchor = AnchorStyles.Left;
            lblTongSoLuong.AutoSize = true;
            lblTongSoLuong.BackColor = Color.White;
            lblTongSoLuong.Font = new Font("Segoe UI", 9F);
            lblTongSoLuong.ForeColor = Color.FromArgb(122, 122, 133);
            lblTongSoLuong.Name = "lblTongSoLuong";
            lblTongSoLuong.Text = "Tổng số lượng";
            // 
            // lblSumSl
            // 
            lblSumSl.BackColor = Color.White;
            lblSumSl.Dock = DockStyle.Fill;
            lblSumSl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSumSl.ForeColor = Color.FromArgb(43, 43, 51);
            lblSumSl.Name = "lblSumSl";
            lblSumSl.TextAlign = ContentAlignment.MiddleRight;
            lblSumSl.Text = "0";
            // 
            // pnlTong
            // 
            pnlTong.BackColor = Color.White;
            pnlTong.Dock = DockStyle.Fill;
            pnlTong.Controls.Add(lblTongTienNhap);
            pnlTong.Controls.Add(lblTong);
            pnlTong.Name = "pnlTong";
            // 
            // lblTongTienNhap
            // 
            lblTongTienNhap.AutoSize = true;
            lblTongTienNhap.BackColor = Color.White;
            lblTongTienNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongTienNhap.ForeColor = Color.FromArgb(43, 43, 51);
            lblTongTienNhap.Name = "lblTongTienNhap";
            lblTongTienNhap.Location = new Point(0, 14);
            lblTongTienNhap.Text = "Tổng tiền nhập";
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.BackColor = Color.White;
            lblTong.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(148, 80, 104);
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(0, 30);
            lblTong.Text = "0 ₫";
            // 
            // flpNut
            // 
            flpNut.BackColor = Color.White;
            flpNut.Dock = DockStyle.Fill;
            flpNut.FlowDirection = FlowDirection.RightToLeft;
            flpNut.WrapContents = false;
            flpNut.Controls.Add(btnXacNhanNhap);
            flpNut.Controls.Add(btnLuuNhap);
            flpNut.Name = "flpNut";
            // 
            // btnXacNhanNhap
            // 
            btnXacNhanNhap.BackColor = Color.White;
            btnXacNhanNhap.Radius = 8;
            btnXacNhanNhap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXacNhanNhap.Margin = new Padding(0, 0, 0, 0);
            btnXacNhanNhap.Name = "btnXacNhanNhap";
            btnXacNhanNhap.Size = new Size(150, 40);
            btnXacNhanNhap.Text = "Xác nhận nhập";
            // 
            // btnLuuNhap
            // 
            btnLuuNhap.BackColor = Color.White;
            btnLuuNhap.BorderColor = Color.FromArgb(226, 191, 204);
            btnLuuNhap.NormalColor = Color.White;
            btnLuuNhap.HoverColor = Color.FromArgb(253, 241, 244);
            btnLuuNhap.Radius = 8;
            btnLuuNhap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuuNhap.ForeColor = Color.FromArgb(43, 43, 51);
            btnLuuNhap.Margin = new Padding(0, 0, 8, 0);
            btnLuuNhap.Name = "btnLuuNhap";
            btnLuuNhap.Size = new Size(110, 40);
            btnLuuNhap.Text = "Lưu nhập";
            // 
            // colMa
            // 
            colMa.FillWeight = 10F;
            colMa.HeaderText = "Mã SP";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colSP
            // 
            colSP.FillWeight = 21F;
            colSP.HeaderText = "Sản phẩm";
            colSP.Name = "colSP";
            colSP.ReadOnly = true;
            // 
            // colMau
            // 
            colMau.FillWeight = 12F;
            colMau.HeaderText = "Màu";
            colMau.Name = "colMau";
            colMau.ReadOnly = true;
            // 
            // colCo
            // 
            colCo.FillWeight = 6F;
            colCo.HeaderText = "Cỡ";
            colCo.Name = "colCo";
            colCo.ReadOnly = true;
            // 
            // colTon
            // 
            colTon.FillWeight = 12F;
            colTon.HeaderText = "Tồn kho";
            colTon.Name = "colTon";
            colTon.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 6F;
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // colGia
            // 
            colGia.FillWeight = 13F;
            colGia.HeaderText = "Đơn giá";
            colGia.Name = "colGia";
            colGia.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 14F;
            colTT.HeaderText = "Thành tiền";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // colXoa
            // 
            colXoa.FillWeight = 8F;
            colXoa.HeaderText = "";
            colXoa.Name = "colXoa";
            colXoa.ReadOnly = true;
            // 
            // UcNhapKho
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcNhapKho";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardThongTin.ResumeLayout(false);
            tlpThongTin.ResumeLayout(false);
            tlpTieuDeThongTin.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            pnlNcc.ResumeLayout(false);
            pnlNgay.ResumeLayout(false);
            pnlMaPhieu.ResumeLayout(false);
            pnlLienHe.ResumeLayout(false);
            pnlGhiChu.ResumeLayout(false);
            cardNhapDong.ResumeLayout(false);
            tlpNhapDong.ResumeLayout(false);
            tlpDongNhap.ResumeLayout(false);
            pnlSp.ResumeLayout(false);
            pnlMau.ResumeLayout(false);
            pnlCo.ResumeLayout(false);
            pnlSl.ResumeLayout(false);
            pnlGia.ResumeLayout(false);
            pnlThongTinDong.ResumeLayout(false);
            tlpPhanDuoi.ResumeLayout(false);
            cardLuoi.ResumeLayout(false);
            tlpLuoi.ResumeLayout(false);
            tlpTieuDeLuoi.ResumeLayout(false);
            cardTomTat.ResumeLayout(false);
            tlpTomTat.ResumeLayout(false);
            tlpSoLieu.ResumeLayout(false);
            pnlTong.ResumeLayout(false);
            flpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThongTin, tlpTieuDeThongTin, tlpForm, tlpNhapDong, tlpDongNhap, tlpPhanDuoi, tlpLuoi, tlpTieuDeLuoi, tlpTomTat, tlpSoLieu;
        private Panel pnlDau, pnlTong;
        private Label lblLapPhieuNhap, lblNhapHangTheoNhaCungCap, lblThongTinPhieuNhap, lblNhaCungCap, lblNgayNhap, lblMaPhieuDuKien, lblLienHeNhaCungCap, lblGhiChuPhieuNhap, lblSanPhamNhapKho, lblSanPham, lblMauSac, lblKichCo, lblSoLuong, lblDonGiaNhap, lblThongTinDong, lblChiTietPhieuNhap, lblSoDongTren, lblTomTatPhieuNhap, lbl1, lblSumNcc, lblNguoiLapPhieu, lblSumNguoi, lblSoDong, lblSumDong, lblTongSoLuong, lblSumSl, lblTongTienNhap, lblTong;
        private RoundedPanel cardThongTin, pnlNcc, pnlNgay, pnlMaPhieu, pnlLienHe, pnlGhiChu, cardNhapDong, pnlSp, pnlMau, pnlCo, pnlSl, pnlGia, pnlThongTinDong, cardLuoi, cardTomTat;
        private RoundedButton btnDanhSachPhieuNhap, btnThemSanPham, btnXacNhanNhap, btnLuuNhap;
        private ComboBox cboNcc, cboSp, cboMau, cboCo;
        private TextBox txtNgay, txtMaPhieu, txtLienHe, txtGhiChu, txtSl, txtGia;
        private DataGridView grid;
        private FlowLayoutPanel flpNut;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colSP;
        private DataGridViewTextBoxColumn colMau;
        private DataGridViewTextBoxColumn colCo;
        private DataGridViewTextBoxColumn colTon;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colTT;
        private DataGridViewTextBoxColumn colXoa;
    }
}
