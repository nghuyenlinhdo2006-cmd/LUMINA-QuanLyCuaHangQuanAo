using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TongQuan
{
    partial class UcTongQuan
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
            lblTongQuan = new Label();
            lblTheoDoiDoanhThuDonHang = new Label();
            lblKyBaoCao = new Label();
            cboKy = new ComboBox();
            lblKhoang = new Label();
            tlpThe = new TableLayoutPanel();
            cardDoanhThu = new RoundedPanel();
            lblTieuDeDoanhThu = new Label();
            lblDoanhThu = new Label();
            lblDoanhThuPhu = new Label();
            cardDon = new RoundedPanel();
            lblDonHang = new Label();
            lblDon = new Label();
            lblDonPhu = new Label();
            cardSanPham = new RoundedPanel();
            lblTieuDeSanPham = new Label();
            lblSanPham = new Label();
            lblSanPhamPhu = new Label();
            cardHetHang = new RoundedPanel();
            lblSapHetHang = new Label();
            lblHetHang = new Label();
            lblHetHangPhu = new Label();
            tlpGiua = new TableLayoutPanel();
            cardBieuDo = new RoundedPanel();
            lblChuThich = new Label();
            lblDonViTrieu = new Label();
            lblBieuDoTieuDe = new Label();
            pnlKhungBieuDo = new Panel();
            bieuDo = new BieuDoCot();
            cardBanChay = new RoundedPanel();
            lblSanPhamBanChay = new Label();
            lblTheoSoLuongBanTrongKy = new Label();
            pnlBanChay = new Panel();
            cardDonGanDay = new RoundedPanel();
            lblDonHangGanDay = new Label();
            lblNgayHomNay = new Label();
            gridDon = new DataGridView();
            colMaDon = new DataGridViewTextBoxColumn();
            colKhachHang = new DataGridViewTextBoxColumn();
            colThoiGian = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            tlpThe.SuspendLayout();
            cardDoanhThu.SuspendLayout();
            cardDon.SuspendLayout();
            cardSanPham.SuspendLayout();
            cardHetHang.SuspendLayout();
            tlpGiua.SuspendLayout();
            cardBieuDo.SuspendLayout();
            pnlKhungBieuDo.SuspendLayout();
            bieuDo.SuspendLayout();
            cardBanChay.SuspendLayout();
            pnlBanChay.SuspendLayout();
            cardDonGanDay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDon).BeginInit();
            SuspendLayout();
            // 
            // tlpGoc
            // 
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.ColumnCount = 1;
            tlpGoc.RowCount = 4;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(pnlDau, 0, 0);
            tlpGoc.Controls.Add(tlpThe, 0, 1);
            tlpGoc.Controls.Add(tlpGiua, 0, 2);
            tlpGoc.Controls.Add(cardDonGanDay, 0, 3);
            tlpGoc.MinimumSize = new Size(900, 860);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblTongQuan);
            pnlDau.Controls.Add(lblTheoDoiDoanhThuDonHang);
            pnlDau.Controls.Add(lblKyBaoCao);
            pnlDau.Controls.Add(cboKy);
            pnlDau.Controls.Add(lblKhoang);
            pnlDau.Name = "pnlDau";
            // 
            // lblTongQuan
            // 
            lblTongQuan.AutoSize = true;
            lblTongQuan.BackColor = Color.FromArgb(253, 246, 248);
            lblTongQuan.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTongQuan.ForeColor = Color.FromArgb(43, 43, 51);
            lblTongQuan.Name = "lblTongQuan";
            lblTongQuan.Location = new Point(0, 0);
            lblTongQuan.Text = "Tổng quan";
            // 
            // lblTheoDoiDoanhThuDonHang
            // 
            lblTheoDoiDoanhThuDonHang.AutoSize = true;
            lblTheoDoiDoanhThuDonHang.BackColor = Color.FromArgb(253, 246, 248);
            lblTheoDoiDoanhThuDonHang.Font = new Font("Segoe UI", 10F);
            lblTheoDoiDoanhThuDonHang.ForeColor = Color.FromArgb(122, 122, 133);
            lblTheoDoiDoanhThuDonHang.Name = "lblTheoDoiDoanhThuDonHang";
            lblTheoDoiDoanhThuDonHang.Location = new Point(0, 38);
            lblTheoDoiDoanhThuDonHang.Text = "";
            // 
            // lblKyBaoCao
            // 
            lblKyBaoCao.AutoSize = true;
            lblKyBaoCao.BackColor = Color.FromArgb(253, 246, 248);
            lblKyBaoCao.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKyBaoCao.ForeColor = Color.FromArgb(122, 122, 133);
            lblKyBaoCao.Name = "lblKyBaoCao";
            lblKyBaoCao.Location = new Point(1036, 10);
            lblKyBaoCao.Text = "KỲ BÁO CÁO";
            // 
            // cboKy
            // 
            cboKy.Items.AddRange(new object[] { "7 ngày gần nhất", "30 ngày gần nhất", "12 tháng gần nhất" });
            cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKy.Font = new Font("Segoe UI", 10F);
            cboKy.Name = "cboKy";
            cboKy.Location = new Point(1125, 6);
            cboKy.Size = new Size(152, 25);
            cboKy.Text = "7 ngày gần nhất";
            // 
            // lblKhoang
            // 
            lblKhoang.AutoSize = true;
            lblKhoang.BackColor = Color.FromArgb(253, 246, 248);
            lblKhoang.Font = new Font("Segoe UI", 9F);
            lblKhoang.ForeColor = Color.FromArgb(122, 122, 133);
            lblKhoang.Name = "lblKhoang";
            lblKhoang.Location = new Point(1277, 35);
            // 
            // tlpThe
            // 
            tlpThe.BackColor = Color.FromArgb(253, 246, 248);
            tlpThe.Dock = DockStyle.Fill;
            tlpThe.ColumnCount = 4;
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.RowCount = 1;
            tlpThe.Controls.Add(cardDoanhThu, 0, 0);
            tlpThe.Controls.Add(cardDon, 1, 0);
            tlpThe.Controls.Add(cardSanPham, 2, 0);
            tlpThe.Controls.Add(cardHetHang, 3, 0);
            tlpThe.Name = "tlpThe";
            // 
            // cardDoanhThu
            // 
            cardDoanhThu.BackColor = Color.FromArgb(253, 246, 248);
            cardDoanhThu.Radius = 8;
            cardDoanhThu.Dock = DockStyle.Fill;
            cardDoanhThu.Controls.Add(lblTieuDeDoanhThu);
            cardDoanhThu.Controls.Add(lblDoanhThu);
            cardDoanhThu.Controls.Add(lblDoanhThuPhu);
            cardDoanhThu.Margin = new Padding(0, 0, 10, 11);
            cardDoanhThu.Name = "cardDoanhThu";
            // 
            // lblTieuDeDoanhThu
            // 
            lblTieuDeDoanhThu.AutoSize = true;
            lblTieuDeDoanhThu.BackColor = Color.White;
            lblTieuDeDoanhThu.Font = new Font("Segoe UI", 9.5F);
            lblTieuDeDoanhThu.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            lblTieuDeDoanhThu.Location = new Point(13, 14);
            lblTieuDeDoanhThu.Text = "Doanh thu";
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.BackColor = Color.FromArgb(255, 255, 255);
            lblDoanhThu.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.FromArgb(43, 43, 51);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Location = new Point(11, 41);
            lblDoanhThu.Text = "–";
            // 
            // lblDoanhThuPhu
            // 
            lblDoanhThuPhu.AutoSize = true;
            lblDoanhThuPhu.BackColor = Color.White;
            lblDoanhThuPhu.Font = new Font("Segoe UI", 8.5F);
            lblDoanhThuPhu.ForeColor = Color.FromArgb(122, 122, 133);
            lblDoanhThuPhu.Name = "lblDoanhThuPhu";
            lblDoanhThuPhu.Location = new Point(13, 82);
            // 
            // 
            // 
            // 
            // 
            // cardDon
            // 
            cardDon.BackColor = Color.FromArgb(253, 246, 248);
            cardDon.Radius = 8;
            cardDon.Dock = DockStyle.Fill;
            cardDon.Controls.Add(lblDonHang);
            cardDon.Controls.Add(lblDon);
            cardDon.Controls.Add(lblDonPhu);
            cardDon.Margin = new Padding(0, 0, 10, 11);
            cardDon.Name = "cardDon";
            // 
            // lblDonHang
            // 
            lblDonHang.AutoSize = true;
            lblDonHang.BackColor = Color.White;
            lblDonHang.Font = new Font("Segoe UI", 9.5F);
            lblDonHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblDonHang.Name = "lblDonHang";
            lblDonHang.Location = new Point(13, 14);
            lblDonHang.Text = "Đơn hàng";
            // 
            // lblDon
            // 
            lblDon.AutoSize = true;
            lblDon.BackColor = Color.FromArgb(255, 255, 255);
            lblDon.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblDon.ForeColor = Color.FromArgb(43, 43, 51);
            lblDon.Name = "lblDon";
            lblDon.Location = new Point(11, 41);
            lblDon.Text = "–";
            // 
            // lblDonPhu
            // 
            lblDonPhu.AutoSize = true;
            lblDonPhu.BackColor = Color.White;
            lblDonPhu.Font = new Font("Segoe UI", 8.5F);
            lblDonPhu.ForeColor = Color.FromArgb(122, 122, 133);
            lblDonPhu.Name = "lblDonPhu";
            lblDonPhu.Location = new Point(13, 82);
            // 
            // 
            // 
            // 
            // 
            // cardSanPham
            // 
            cardSanPham.BackColor = Color.FromArgb(253, 246, 248);
            cardSanPham.Radius = 8;
            cardSanPham.Dock = DockStyle.Fill;
            cardSanPham.Controls.Add(lblTieuDeSanPham);
            cardSanPham.Controls.Add(lblSanPham);
            cardSanPham.Controls.Add(lblSanPhamPhu);
            cardSanPham.Margin = new Padding(0, 0, 10, 11);
            cardSanPham.Name = "cardSanPham";
            // 
            // lblTieuDeSanPham
            // 
            lblTieuDeSanPham.AutoSize = true;
            lblTieuDeSanPham.BackColor = Color.White;
            lblTieuDeSanPham.Font = new Font("Segoe UI", 9.5F);
            lblTieuDeSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeSanPham.Name = "lblTieuDeSanPham";
            lblTieuDeSanPham.Location = new Point(13, 14);
            lblTieuDeSanPham.Text = "Sản phẩm";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.BackColor = Color.FromArgb(255, 255, 255);
            lblSanPham.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Location = new Point(11, 41);
            lblSanPham.Text = "–";
            // 
            // lblSanPhamPhu
            // 
            lblSanPhamPhu.AutoSize = true;
            lblSanPhamPhu.BackColor = Color.White;
            lblSanPhamPhu.Font = new Font("Segoe UI", 8.5F);
            lblSanPhamPhu.ForeColor = Color.FromArgb(122, 122, 133);
            lblSanPhamPhu.Name = "lblSanPhamPhu";
            lblSanPhamPhu.Location = new Point(13, 82);
            // 
            // 
            // 
            // 
            // 
            // cardHetHang
            // 
            cardHetHang.BackColor = Color.FromArgb(253, 246, 248);
            cardHetHang.Radius = 8;
            cardHetHang.Dock = DockStyle.Fill;
            cardHetHang.Controls.Add(lblSapHetHang);
            cardHetHang.Controls.Add(lblHetHang);
            cardHetHang.Controls.Add(lblHetHangPhu);
            cardHetHang.Margin = new Padding(0, 0, 10, 11);
            cardHetHang.Name = "cardHetHang";
            // 
            // lblSapHetHang
            // 
            lblSapHetHang.AutoSize = true;
            lblSapHetHang.BackColor = Color.White;
            lblSapHetHang.Font = new Font("Segoe UI", 9.5F);
            lblSapHetHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblSapHetHang.Name = "lblSapHetHang";
            lblSapHetHang.Location = new Point(13, 14);
            lblSapHetHang.Text = "Sắp hết hàng";
            // 
            // lblHetHang
            // 
            lblHetHang.AutoSize = true;
            lblHetHang.BackColor = Color.FromArgb(255, 255, 255);
            lblHetHang.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHetHang.ForeColor = Color.FromArgb(43, 43, 51);
            lblHetHang.Name = "lblHetHang";
            lblHetHang.Location = new Point(11, 41);
            lblHetHang.Text = "–";
            // 
            // lblHetHangPhu
            // 
            lblHetHangPhu.AutoSize = true;
            lblHetHangPhu.BackColor = Color.White;
            lblHetHangPhu.Font = new Font("Segoe UI", 8.5F);
            lblHetHangPhu.ForeColor = Color.FromArgb(122, 122, 133);
            lblHetHangPhu.Name = "lblHetHangPhu";
            lblHetHangPhu.Location = new Point(13, 82);
            // 
            // 
            // 
            // 
            // 
            // tlpGiua
            // 
            tlpGiua.BackColor = Color.FromArgb(253, 246, 248);
            tlpGiua.Dock = DockStyle.Fill;
            tlpGiua.ColumnCount = 2;
            tlpGiua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpGiua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpGiua.RowCount = 1;
            tlpGiua.Controls.Add(cardBieuDo, 0, 0);
            tlpGiua.Controls.Add(cardBanChay, 1, 0);
            tlpGiua.Name = "tlpGiua";
            // 
            // cardBieuDo
            // 
            cardBieuDo.BackColor = Color.FromArgb(253, 246, 248);
            cardBieuDo.Radius = 8;
            cardBieuDo.Dock = DockStyle.Fill;
            cardBieuDo.Controls.Add(lblChuThich);
            cardBieuDo.Controls.Add(lblDonViTrieu);
            cardBieuDo.Controls.Add(lblBieuDoTieuDe);
            cardBieuDo.Controls.Add(pnlKhungBieuDo);
            cardBieuDo.Margin = new Padding(0, 0, 10, 11);
            cardBieuDo.Name = "cardBieuDo";
            cardBieuDo.Padding = new Padding(13, 10, 13, 10);
            // 
            // lblChuThich
            // 
            lblChuThich.AutoSize = true;
            lblChuThich.BackColor = Color.White;
            lblChuThich.Font = new Font("Segoe UI", 8.5F);
            lblChuThich.ForeColor = Color.FromArgb(168, 95, 119);
            lblChuThich.Name = "lblChuThich";
            lblChuThich.Location = new Point(722, 11);
            lblChuThich.Text = "● Doanh thu";
            // 
            // lblDonViTrieu
            // 
            lblDonViTrieu.AutoSize = true;
            lblDonViTrieu.BackColor = Color.White;
            lblDonViTrieu.Font = new Font("Segoe UI", 8.5F);
            lblDonViTrieu.ForeColor = Color.FromArgb(122, 122, 133);
            lblDonViTrieu.Name = "lblDonViTrieu";
            lblDonViTrieu.Location = new Point(13, 33);
            lblDonViTrieu.Text = "Đơn vị: triệu ₫";
            // 
            // lblBieuDoTieuDe
            // 
            lblBieuDoTieuDe.AutoSize = true;
            lblBieuDoTieuDe.BackColor = Color.White;
            lblBieuDoTieuDe.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblBieuDoTieuDe.ForeColor = Color.FromArgb(43, 43, 51);
            lblBieuDoTieuDe.Name = "lblBieuDoTieuDe";
            lblBieuDoTieuDe.Location = new Point(13, 10);
            lblBieuDoTieuDe.Text = "Doanh thu theo ngày";
            // 
            // pnlKhungBieuDo
            // 
            pnlKhungBieuDo.BackColor = Color.White;
            pnlKhungBieuDo.Dock = DockStyle.Fill;
            pnlKhungBieuDo.Controls.Add(bieuDo);
            pnlKhungBieuDo.Name = "pnlKhungBieuDo";
            pnlKhungBieuDo.Padding = new Padding(12, 54, 12, 8);
            // 
            // bieuDo
            // 
            bieuDo.Dock = DockStyle.Fill;
            bieuDo.Name = "bieuDo";
            // 
            // cardBanChay
            // 
            cardBanChay.BackColor = Color.FromArgb(253, 246, 248);
            cardBanChay.Radius = 8;
            cardBanChay.Dock = DockStyle.Fill;
            cardBanChay.Controls.Add(lblSanPhamBanChay);
            cardBanChay.Controls.Add(lblTheoSoLuongBanTrongKy);
            cardBanChay.Controls.Add(pnlBanChay);
            cardBanChay.Margin = new Padding(0, 0, 0, 0);
            cardBanChay.Name = "cardBanChay";
            // 
            // lblSanPhamBanChay
            // 
            lblSanPhamBanChay.AutoSize = true;
            lblSanPhamBanChay.BackColor = Color.White;
            lblSanPhamBanChay.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSanPhamBanChay.ForeColor = Color.FromArgb(43, 43, 51);
            lblSanPhamBanChay.Name = "lblSanPhamBanChay";
            lblSanPhamBanChay.Location = new Point(13, 10);
            lblSanPhamBanChay.Text = "Sản phẩm bán chạy";
            // 
            // lblTheoSoLuongBanTrongKy
            // 
            lblTheoSoLuongBanTrongKy.AutoSize = true;
            lblTheoSoLuongBanTrongKy.BackColor = Color.White;
            lblTheoSoLuongBanTrongKy.Font = new Font("Segoe UI", 8.5F);
            lblTheoSoLuongBanTrongKy.ForeColor = Color.FromArgb(122, 122, 133);
            lblTheoSoLuongBanTrongKy.Name = "lblTheoSoLuongBanTrongKy";
            lblTheoSoLuongBanTrongKy.Location = new Point(13, 33);
            lblTheoSoLuongBanTrongKy.Text = "";
            // 
            // pnlBanChay
            // 
            pnlBanChay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            pnlBanChay.BackColor = Color.White;
            pnlBanChay.Name = "pnlBanChay";
            pnlBanChay.Location = new Point(13, 53);
            pnlBanChay.Size = new Size(434, 205);
            // 
            // cardDonGanDay
            // 
            cardDonGanDay.BackColor = Color.FromArgb(253, 246, 248);
            cardDonGanDay.Radius = 8;
            cardDonGanDay.Dock = DockStyle.Fill;
            cardDonGanDay.Controls.Add(lblDonHangGanDay);
            cardDonGanDay.Controls.Add(lblNgayHomNay);
            cardDonGanDay.Controls.Add(gridDon);
            cardDonGanDay.Margin = new Padding(0, 10, 0, 0);
            cardDonGanDay.Name = "cardDonGanDay";
            cardDonGanDay.Padding = new Padding(1, 42, 1, 6);
            // 
            // lblDonHangGanDay
            // 
            lblDonHangGanDay.AutoSize = true;
            lblDonHangGanDay.BackColor = Color.White;
            lblDonHangGanDay.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDonHangGanDay.ForeColor = Color.FromArgb(43, 43, 51);
            lblDonHangGanDay.Name = "lblDonHangGanDay";
            lblDonHangGanDay.Location = new Point(13, 11);
            lblDonHangGanDay.Text = "Đơn hàng gần đây";
            // 
            // lblNgayHomNay
            // 
            lblNgayHomNay.AutoSize = true;
            lblNgayHomNay.BackColor = Color.White;
            lblNgayHomNay.Font = new Font("Segoe UI", 9F);
            lblNgayHomNay.ForeColor = Color.FromArgb(122, 122, 133);
            lblNgayHomNay.Name = "lblNgayHomNay";
            lblNgayHomNay.Location = new Point(1201, 13);
            lblNgayHomNay.Text = "12/12/2026";
            // 
            // gridDon
            // 
            gridDon.BackColor = Color.FromArgb(253, 246, 248);
            gridDon.Columns.AddRange(new DataGridViewColumn[] { colMaDon, colKhachHang, colThoiGian, colTongTien, colTrangThai });
            gridDon.Dock = DockStyle.Fill;
            gridDon.Name = "gridDon";
            gridDon.AllowUserToAddRows = false;
            gridDon.AllowUserToDeleteRows = false;
            gridDon.ReadOnly = true;
            gridDon.RowHeadersVisible = false;
            // 
            // colMaDon
            // 
            colMaDon.FillWeight = 100F;
            colMaDon.HeaderText = "Mã đơn";
            colMaDon.Name = "colMaDon";
            colMaDon.ReadOnly = true;
            // 
            // colKhachHang
            // 
            colKhachHang.FillWeight = 100F;
            colKhachHang.HeaderText = "Khách hàng";
            colKhachHang.Name = "colKhachHang";
            colKhachHang.ReadOnly = true;
            // 
            // colThoiGian
            // 
            colThoiGian.FillWeight = 100F;
            colThoiGian.HeaderText = "Thời gian";
            colThoiGian.Name = "colThoiGian";
            colThoiGian.ReadOnly = true;
            // 
            // colTongTien
            // 
            colTongTien.FillWeight = 100F;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.FillWeight = 100F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // UcTongQuan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcTongQuan";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            tlpThe.ResumeLayout(false);
            cardDoanhThu.ResumeLayout(false);
            cardDon.ResumeLayout(false);
            cardSanPham.ResumeLayout(false);
            cardHetHang.ResumeLayout(false);
            tlpGiua.ResumeLayout(false);
            cardBieuDo.ResumeLayout(false);
            pnlKhungBieuDo.ResumeLayout(false);
            bieuDo.ResumeLayout(false);
            cardBanChay.ResumeLayout(false);
            pnlBanChay.ResumeLayout(false);
            cardDonGanDay.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThe, tlpGiua;
        private Panel pnlDau, pnlKhungBieuDo, pnlBanChay;
        private Label lblTongQuan, lblTheoDoiDoanhThuDonHang, lblKyBaoCao, lblKhoang, lblTieuDeDoanhThu, lblDoanhThu, lblDoanhThuPhu, lblDonHang, lblDon, lblDonPhu, lblTieuDeSanPham, lblSanPham, lblSanPhamPhu, lblSapHetHang, lblHetHang, lblHetHangPhu, lblChuThich, lblDonViTrieu, lblBieuDoTieuDe, lblSanPhamBanChay, lblTheoSoLuongBanTrongKy, lblDonHangGanDay, lblNgayHomNay;
        private ComboBox cboKy;
        private RoundedPanel cardDoanhThu, cardDon, cardSanPham, cardHetHang, cardBieuDo, cardBanChay, cardDonGanDay;
        private BieuDoCot bieuDo;
        private DataGridView gridDon;
        private DataGridViewTextBoxColumn colMaDon;
        private DataGridViewTextBoxColumn colKhachHang;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}
