using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BaoCao
{
    partial class UcBaoCao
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
            lblBaoCaoCuaHang = new Label();
            lblTheoDoiDoanhThuHangBan = new Label();
            cardBoLoc = new RoundedPanel();
            tlpBoLoc = new TableLayoutPanel();
            pnlKy = new RoundedPanel();
            cboKy = new ComboBox();
            btnApDung = new RoundedButton();
            pnl2 = new Panel();
            btnXuatExcel = new RoundedButton();
            btnXuatPDF = new RoundedButton();
            tlpHang1 = new TableLayoutPanel();
            cardDoanhThu = new RoundedPanel();
            pnl3 = new Panel();
            bieuDo = new BieuDoCotBaoCao();
            pnl4 = new Panel();
            lblTieuDeBieuDo = new Label();
            lblPhuBieuDo = new Label();
            flpNhom = new FlowLayoutPanel();
            btnNgay = new RoundedButton();
            btnThang = new RoundedButton();
            btnNam = new RoundedButton();
            cardBanChay = new RoundedPanel();
            gridBanChay = new DataGridView();
            pnl5 = new Panel();
            lblSanPhamBanChay = new Label();
            tlpHang2 = new TableLayoutPanel();
            cardTonKho = new RoundedPanel();
            gridTon = new DataGridView();
            pnl6 = new Panel();
            lblTonKhoTheoMauVaKichCo = new Label();
            cardTrangThaiDon = new RoundedPanel();
            pnl7 = new Panel();
            thanhDon = new ThanhTrangThaiDon();
            pnl8 = new Panel();
            lblDonHangTheoTrangThai = new Label();
            lblPhuDon = new Label();
            colTen = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardBoLoc.SuspendLayout();
            tlpBoLoc.SuspendLayout();
            pnlKy.SuspendLayout();
            pnl2.SuspendLayout();
            tlpHang1.SuspendLayout();
            cardDoanhThu.SuspendLayout();
            pnl3.SuspendLayout();
            bieuDo.SuspendLayout();
            pnl4.SuspendLayout();
            flpNhom.SuspendLayout();
            cardBanChay.SuspendLayout();
            pnl5.SuspendLayout();
            tlpHang2.SuspendLayout();
            cardTonKho.SuspendLayout();
            pnl6.SuspendLayout();
            cardTrangThaiDon.SuspendLayout();
            pnl7.SuspendLayout();
            thanhDon.SuspendLayout();
            pnl8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBanChay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridTon).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 4;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(cardBoLoc, 0, 1);
            tlpGoc.Controls.Add(tlpHang1, 0, 2);
            tlpGoc.Controls.Add(tlpHang2, 0, 3);
            tlpGoc.MinimumSize = new Size(900, 632);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblBaoCaoCuaHang);
            pnlDau.Controls.Add(lblTheoDoiDoanhThuHangBan);
            pnlDau.Name = "pnlDau";
            // 
            // lblBaoCaoCuaHang
            // 
            lblBaoCaoCuaHang.AutoSize = true;
            lblBaoCaoCuaHang.BackColor = Color.FromArgb(253, 246, 248);
            lblBaoCaoCuaHang.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBaoCaoCuaHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblBaoCaoCuaHang.Name = "lblBaoCaoCuaHang";
            lblBaoCaoCuaHang.Location = new Point(0, 0);
            lblBaoCaoCuaHang.Text = "Báo cáo cửa hàng";
            // 
            // lblTheoDoiDoanhThuHangBan
            // 
            lblTheoDoiDoanhThuHangBan.AutoSize = true;
            lblTheoDoiDoanhThuHangBan.BackColor = Color.FromArgb(253, 246, 248);
            lblTheoDoiDoanhThuHangBan.Font = new Font("Segoe UI", 10F);
            lblTheoDoiDoanhThuHangBan.ForeColor = Color.FromArgb(122, 122, 133);
            lblTheoDoiDoanhThuHangBan.Name = "lblTheoDoiDoanhThuHangBan";
            lblTheoDoiDoanhThuHangBan.Location = new Point(0, 38);
            lblTheoDoiDoanhThuHangBan.Text = "";
            // 
            // cardBoLoc
            // 
            cardBoLoc.BackColor = Color.FromArgb(253, 246, 248);
            cardBoLoc.Radius = 8;
            cardBoLoc.Dock = DockStyle.Fill;
            cardBoLoc.Controls.Add(tlpBoLoc);
            cardBoLoc.Margin = new Padding(0, 0, 0, 10);
            cardBoLoc.Name = "cardBoLoc";
            // 
            // tlpBoLoc
            // 
            tlpBoLoc.BackColor = Color.White;
            tlpBoLoc.Dock = DockStyle.Fill;
            tlpBoLoc.ColumnCount = 5;
            tlpBoLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290F));
            tlpBoLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpBoLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBoLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            tlpBoLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpBoLoc.RowCount = 1;
            tlpBoLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBoLoc.Controls.Add(pnlKy, 0, 0);
            tlpBoLoc.Controls.Add(btnApDung, 1, 0);
            tlpBoLoc.Controls.Add(pnl2, 2, 0);
            tlpBoLoc.Controls.Add(btnXuatExcel, 3, 0);
            tlpBoLoc.Controls.Add(btnXuatPDF, 4, 0);
            tlpBoLoc.Name = "tlpBoLoc";
            tlpBoLoc.Padding = new Padding(10, 8, 10, 8);
            // 
            // pnlKy
            // 
            pnlKy.BackColor = Color.White;
            pnlKy.Dock = DockStyle.Fill;
            pnlKy.Controls.Add(cboKy);
            pnlKy.Margin = new Padding(0, 0, 8, 0);
            pnlKy.Name = "pnlKy";
            // 
            // cboKy
            // 
            cboKy.BackColor = Color.White;
            cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKy.Font = new Font("Segoe UI", 10F);
            cboKy.Name = "cboKy";
            cboKy.Location = new Point(8, 10);
            cboKy.Size = new Size(266, 25);
            cboKy.Text = "06/12 – 12/12/2026  ·  7 ngày gần nhất";
            // 
            // btnApDung
            // 
            btnApDung.BackColor = Color.White;
            btnApDung.BorderColor = Color.FromArgb(226, 191, 204);
            btnApDung.NormalColor = Color.White;
            btnApDung.HoverColor = Color.FromArgb(253, 241, 244);
            btnApDung.Radius = 8;
            btnApDung.Dock = DockStyle.Fill;
            btnApDung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApDung.ForeColor = Color.FromArgb(43, 43, 51);
            btnApDung.Name = "btnApDung";
            btnApDung.Text = "Áp dụng";
            // 
            // pnl2
            // 
            pnl2.BackColor = Color.White;
            pnl2.Dock = DockStyle.Fill;
            pnl2.Name = "pnl2";
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.White;
            btnXuatExcel.BorderColor = Color.FromArgb(226, 191, 204);
            btnXuatExcel.NormalColor = Color.White;
            btnXuatExcel.HoverColor = Color.FromArgb(253, 241, 244);
            btnXuatExcel.Radius = 8;
            btnXuatExcel.Dock = DockStyle.Fill;
            btnXuatExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXuatExcel.ForeColor = Color.FromArgb(43, 43, 51);
            btnXuatExcel.Margin = new Padding(0, 0, 6, 0);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Text = "Xuất Excel";
            // 
            // btnXuatPDF
            // 
            btnXuatPDF.BackColor = Color.White;
            btnXuatPDF.BorderColor = Color.FromArgb(226, 191, 204);
            btnXuatPDF.NormalColor = Color.White;
            btnXuatPDF.HoverColor = Color.FromArgb(253, 241, 244);
            btnXuatPDF.Radius = 8;
            btnXuatPDF.Dock = DockStyle.Fill;
            btnXuatPDF.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXuatPDF.ForeColor = Color.FromArgb(43, 43, 51);
            btnXuatPDF.Name = "btnXuatPDF";
            btnXuatPDF.Text = "Xuất PDF";
            // 
            // tlpHang1
            // 
            tlpHang1.BackColor = Color.FromArgb(253, 246, 248);
            tlpHang1.Dock = DockStyle.Fill;
            tlpHang1.ColumnCount = 2;
            tlpHang1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHang1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHang1.RowCount = 1;
            tlpHang1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHang1.Controls.Add(cardDoanhThu, 0, 0);
            tlpHang1.Controls.Add(cardBanChay, 1, 0);
            tlpHang1.Margin = new Padding(0, 0, 0, 0);
            tlpHang1.Name = "tlpHang1";
            // 
            // cardDoanhThu
            // 
            cardDoanhThu.BackColor = Color.FromArgb(253, 246, 248);
            cardDoanhThu.Radius = 8;
            cardDoanhThu.Dock = DockStyle.Fill;
            cardDoanhThu.Controls.Add(pnl3);
            cardDoanhThu.Controls.Add(pnl4);
            cardDoanhThu.Margin = new Padding(0, 0, 11, 11);
            cardDoanhThu.Name = "cardDoanhThu";
            // 
            // pnl3
            // 
            pnl3.BackColor = Color.White;
            pnl3.Dock = DockStyle.Fill;
            pnl3.Controls.Add(bieuDo);
            pnl3.Name = "pnl3";
            pnl3.Padding = new Padding(12, 0, 12, 10);
            // 
            // bieuDo
            // 
            bieuDo.Dock = DockStyle.Fill;
            bieuDo.Name = "bieuDo";
            // 
            // pnl4
            // 
            pnl4.BackColor = Color.White;
            pnl4.Dock = DockStyle.Top;
            pnl4.Height = 66;
            pnl4.Controls.Add(lblTieuDeBieuDo);
            pnl4.Controls.Add(lblPhuBieuDo);
            pnl4.Controls.Add(flpNhom);
            pnl4.Name = "pnl4";
            // 
            // lblTieuDeBieuDo
            // 
            lblTieuDeBieuDo.AutoSize = true;
            lblTieuDeBieuDo.BackColor = Color.White;
            lblTieuDeBieuDo.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTieuDeBieuDo.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeBieuDo.Name = "lblTieuDeBieuDo";
            lblTieuDeBieuDo.Location = new Point(16, 12);
            lblTieuDeBieuDo.Text = "Doanh thu theo ngày";
            // 
            // lblPhuBieuDo
            // 
            lblPhuBieuDo.AutoSize = true;
            lblPhuBieuDo.BackColor = Color.White;
            lblPhuBieuDo.Font = new Font("Segoe UI", 8.5F);
            lblPhuBieuDo.ForeColor = Color.FromArgb(122, 122, 133);
            lblPhuBieuDo.Name = "lblPhuBieuDo";
            lblPhuBieuDo.Location = new Point(16, 35);
            lblPhuBieuDo.Text = "Đơn vị: triệu ₫";
            // 
            // flpNhom
            // 
            flpNhom.BackColor = Color.White;
            flpNhom.Dock = DockStyle.Right;
            flpNhom.Width = 222;
            flpNhom.FlowDirection = FlowDirection.LeftToRight;
            flpNhom.WrapContents = false;
            flpNhom.Controls.Add(btnNgay);
            flpNhom.Controls.Add(btnThang);
            flpNhom.Controls.Add(btnNam);
            flpNhom.Name = "flpNhom";
            flpNhom.Padding = new Padding(0, 12, 12, 0);
            // 
            // btnNgay
            // 
            btnNgay.BackColor = Color.White;
            btnNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNgay.Margin = new Padding(0, 0, 6, 0);
            btnNgay.Name = "btnNgay";
            btnNgay.Size = new Size(64, 34);
            btnNgay.Text = "Ngày";
            // 
            // btnThang
            // 
            btnThang.BackColor = Color.White;
            btnThang.BorderColor = Color.FromArgb(226, 191, 204);
            btnThang.NormalColor = Color.White;
            btnThang.HoverColor = Color.FromArgb(253, 241, 244);
            btnThang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThang.ForeColor = Color.FromArgb(43, 43, 51);
            btnThang.Margin = new Padding(0, 0, 6, 0);
            btnThang.Name = "btnThang";
            btnThang.Size = new Size(64, 34);
            btnThang.Text = "Tháng";
            // 
            // btnNam
            // 
            btnNam.BackColor = Color.White;
            btnNam.BorderColor = Color.FromArgb(226, 191, 204);
            btnNam.NormalColor = Color.White;
            btnNam.HoverColor = Color.FromArgb(253, 241, 244);
            btnNam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNam.ForeColor = Color.FromArgb(43, 43, 51);
            btnNam.Margin = new Padding(0, 0, 6, 0);
            btnNam.Name = "btnNam";
            btnNam.Size = new Size(64, 34);
            btnNam.Text = "Năm";
            // 
            // cardBanChay
            // 
            cardBanChay.BackColor = Color.FromArgb(253, 246, 248);
            cardBanChay.Radius = 8;
            cardBanChay.Dock = DockStyle.Fill;
            cardBanChay.Controls.Add(gridBanChay);
            cardBanChay.Controls.Add(pnl5);
            cardBanChay.Margin = new Padding(0, 0, 0, 11);
            cardBanChay.Name = "cardBanChay";
            // 
            // gridBanChay
            // 
            gridBanChay.BackColor = Color.FromArgb(253, 246, 248);
            gridBanChay.Columns.AddRange(new DataGridViewColumn[] { colTen, colSL });
            gridBanChay.Dock = DockStyle.Fill;
            gridBanChay.Name = "gridBanChay";
            gridBanChay.AllowUserToAddRows = false;
            gridBanChay.AllowUserToDeleteRows = false;
            gridBanChay.ReadOnly = true;
            gridBanChay.RowHeadersVisible = false;
            // 
            // pnl5
            // 
            pnl5.BackColor = Color.White;
            pnl5.Dock = DockStyle.Top;
            pnl5.Height = 46;
            pnl5.Controls.Add(lblSanPhamBanChay);
            pnl5.Name = "pnl5";
            // 
            // lblSanPhamBanChay
            // 
            lblSanPhamBanChay.AutoSize = true;
            lblSanPhamBanChay.BackColor = Color.White;
            lblSanPhamBanChay.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSanPhamBanChay.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPhamBanChay.Name = "lblSanPhamBanChay";
            lblSanPhamBanChay.Location = new Point(16, 12);
            lblSanPhamBanChay.Text = "Sản phẩm bán chạy";
            // 
            // tlpHang2
            // 
            tlpHang2.BackColor = Color.FromArgb(253, 246, 248);
            tlpHang2.Dock = DockStyle.Fill;
            tlpHang2.ColumnCount = 2;
            tlpHang2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHang2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHang2.RowCount = 1;
            tlpHang2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHang2.Controls.Add(cardTonKho, 0, 0);
            tlpHang2.Controls.Add(cardTrangThaiDon, 1, 0);
            tlpHang2.Margin = new Padding(0, 0, 0, 0);
            tlpHang2.Name = "tlpHang2";
            // 
            // cardTonKho
            // 
            cardTonKho.BackColor = Color.FromArgb(253, 246, 248);
            cardTonKho.Radius = 8;
            cardTonKho.Dock = DockStyle.Fill;
            cardTonKho.Controls.Add(gridTon);
            cardTonKho.Controls.Add(pnl6);
            cardTonKho.Margin = new Padding(0, 0, 11, 0);
            cardTonKho.Name = "cardTonKho";
            // 
            // gridTon
            // 
            gridTon.BackColor = Color.FromArgb(253, 246, 248);
            gridTon.Columns.AddRange(new DataGridViewColumn[] {  });
            gridTon.Dock = DockStyle.Fill;
            gridTon.Name = "gridTon";
            gridTon.AllowUserToAddRows = false;
            gridTon.AllowUserToDeleteRows = false;
            gridTon.ReadOnly = true;
            gridTon.RowHeadersVisible = false;
            // 
            // pnl6
            // 
            pnl6.BackColor = Color.White;
            pnl6.Dock = DockStyle.Top;
            pnl6.Height = 46;
            pnl6.Controls.Add(lblTonKhoTheoMauVaKichCo);
            pnl6.Name = "pnl6";
            // 
            // lblTonKhoTheoMauVaKichCo
            // 
            lblTonKhoTheoMauVaKichCo.AutoSize = true;
            lblTonKhoTheoMauVaKichCo.BackColor = Color.White;
            lblTonKhoTheoMauVaKichCo.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTonKhoTheoMauVaKichCo.ForeColor = Color.FromArgb(43, 43, 51);
            lblTonKhoTheoMauVaKichCo.Name = "lblTonKhoTheoMauVaKichCo";
            lblTonKhoTheoMauVaKichCo.Location = new Point(16, 12);
            lblTonKhoTheoMauVaKichCo.Text = "Tồn kho theo màu và kích cỡ";
            // 
            // cardTrangThaiDon
            // 
            cardTrangThaiDon.BackColor = Color.FromArgb(253, 246, 248);
            cardTrangThaiDon.Radius = 8;
            cardTrangThaiDon.Dock = DockStyle.Fill;
            cardTrangThaiDon.Controls.Add(pnl7);
            cardTrangThaiDon.Controls.Add(pnl8);
            cardTrangThaiDon.Margin = new Padding(0, 0, 0, 0);
            cardTrangThaiDon.Name = "cardTrangThaiDon";
            // 
            // pnl7
            // 
            pnl7.BackColor = Color.White;
            pnl7.Dock = DockStyle.Fill;
            pnl7.Controls.Add(thanhDon);
            pnl7.Name = "pnl7";
            pnl7.Padding = new Padding(16, 0, 16, 12);
            // 
            // thanhDon
            // 
            thanhDon.Dock = DockStyle.Fill;
            thanhDon.Name = "thanhDon";
            // 
            // pnl8
            // 
            pnl8.BackColor = Color.White;
            pnl8.Dock = DockStyle.Top;
            pnl8.Height = 62;
            pnl8.Controls.Add(lblDonHangTheoTrangThai);
            pnl8.Controls.Add(lblPhuDon);
            pnl8.Name = "pnl8";
            // 
            // lblDonHangTheoTrangThai
            // 
            lblDonHangTheoTrangThai.AutoSize = true;
            lblDonHangTheoTrangThai.BackColor = Color.White;
            lblDonHangTheoTrangThai.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDonHangTheoTrangThai.ForeColor = Color.FromArgb(43, 43, 51);
            lblDonHangTheoTrangThai.Name = "lblDonHangTheoTrangThai";
            lblDonHangTheoTrangThai.Location = new Point(16, 12);
            lblDonHangTheoTrangThai.Text = "Đơn hàng theo trạng thái";
            // 
            // lblPhuDon
            // 
            lblPhuDon.AutoSize = true;
            lblPhuDon.BackColor = Color.White;
            lblPhuDon.Font = new Font("Segoe UI", 8.5F);
            lblPhuDon.ForeColor = Color.FromArgb(122, 122, 133);
            lblPhuDon.Name = "lblPhuDon";
            lblPhuDon.Location = new Point(16, 35);
            // 
            // colTen
            // 
            colTen.FillWeight = 62F;
            colTen.HeaderText = "Biến thể (màu - cỡ)";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colSL
            // 
            colSL.FillWeight = 38F;
            colSL.HeaderText = "Số lượng bán";
            colSL.Name = "colSL";
            colSL.ReadOnly = true;
            // 
            // UcBaoCao
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcBaoCao";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardBoLoc.ResumeLayout(false);
            tlpBoLoc.ResumeLayout(false);
            pnlKy.ResumeLayout(false);
            pnl2.ResumeLayout(false);
            tlpHang1.ResumeLayout(false);
            cardDoanhThu.ResumeLayout(false);
            pnl3.ResumeLayout(false);
            bieuDo.ResumeLayout(false);
            pnl4.ResumeLayout(false);
            flpNhom.ResumeLayout(false);
            cardBanChay.ResumeLayout(false);
            pnl5.ResumeLayout(false);
            tlpHang2.ResumeLayout(false);
            cardTonKho.ResumeLayout(false);
            pnl6.ResumeLayout(false);
            cardTrangThaiDon.ResumeLayout(false);
            pnl7.ResumeLayout(false);
            thanhDon.ResumeLayout(false);
            pnl8.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpBoLoc, tlpHang1, tlpHang2;
        private Panel pnlDau, pnl2, pnl3, pnl4, pnl5, pnl6, pnl7, pnl8;
        private Label lblBaoCaoCuaHang, lblTheoDoiDoanhThuHangBan, lblTieuDeBieuDo, lblPhuBieuDo, lblSanPhamBanChay, lblTonKhoTheoMauVaKichCo, lblDonHangTheoTrangThai, lblPhuDon;
        private RoundedPanel cardBoLoc, pnlKy, cardDoanhThu, cardBanChay, cardTonKho, cardTrangThaiDon;
        private ComboBox cboKy;
        private RoundedButton btnApDung, btnXuatExcel, btnXuatPDF, btnNgay, btnThang, btnNam;
        private BieuDoCotBaoCao bieuDo;
        private FlowLayoutPanel flpNhom;
        private DataGridView gridBanChay, gridTon;
        private ThanhTrangThaiDon thanhDon;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colSL;
    }
}
