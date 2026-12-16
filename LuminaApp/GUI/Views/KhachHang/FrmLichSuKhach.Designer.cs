using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.KhachHang
{
    partial class FrmLichSuKhach
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpGoc = new TableLayoutPanel();
            cardDau = new RoundedPanel();
            lblTen = new Label();
            lblThongTin = new Label();
            lblDiaChi = new Label();
            tlpThongKe = new TableLayoutPanel();
            cardDon = new RoundedPanel();
            lblTieuDeThongKe1 = new Label();
            lblDon = new Label();
            cardChiTieu = new RoundedPanel();
            lblTieuDeThongKe2 = new Label();
            lblChiTieu = new Label();
            cardDoi = new RoundedPanel();
            lblTieuDeThongKe3 = new Label();
            lblDoi = new Label();
            cardDanhSachDon = new RoundedPanel();
            tlpDon = new TableLayoutPanel();
            lblTieuDeDon = new Label();
            gridDon = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colNgay = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colPt = new DataGridViewTextBoxColumn();
            colTong = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            cardChiTiet = new RoundedPanel();
            tlpCt = new TableLayoutPanel();
            lblTieuDeCt = new Label();
            gridCt = new DataGridView();
            colSP = new DataGridViewTextBoxColumn();
            colMC = new DataGridViewTextBoxColumn();
            colSLCt = new DataGridViewTextBoxColumn();
            colDG = new DataGridViewTextBoxColumn();
            colTTCt = new DataGridViewTextBoxColumn();
            pnlChan = new Panel();
            btnDong = new RoundedButton();
            tlpGoc.SuspendLayout();
            cardDau.SuspendLayout();
            tlpThongKe.SuspendLayout();
            cardDon.SuspendLayout();
            cardChiTieu.SuspendLayout();
            cardDoi.SuspendLayout();
            cardDanhSachDon.SuspendLayout();
            tlpDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDon).BeginInit();
            cardChiTiet.SuspendLayout();
            tlpCt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCt).BeginInit();
            pnlChan.SuspendLayout();
            SuspendLayout();
            //
            // tlpGoc
            //
            tlpGoc.BackColor = Color.FromArgb(253, 246, 248);
            tlpGoc.ColumnCount = 1;
            tlpGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGoc.Controls.Add(cardDau, 0, 0);
            tlpGoc.Controls.Add(tlpThongKe, 0, 1);
            tlpGoc.Controls.Add(cardDanhSachDon, 0, 2);
            tlpGoc.Controls.Add(cardChiTiet, 0, 3);
            tlpGoc.Controls.Add(pnlChan, 0, 4);
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(20, 16, 20, 14);
            tlpGoc.RowCount = 5;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            //
            // cardDau
            //
            cardDau.BackColor = Color.FromArgb(253, 246, 248);
            cardDau.BorderColor = Color.FromArgb(243, 220, 227);
            cardDau.Controls.Add(lblTen);
            cardDau.Controls.Add(lblThongTin);
            cardDau.Controls.Add(lblDiaChi);
            cardDau.Dock = DockStyle.Fill;
            cardDau.FillColor = Color.White;
            cardDau.Margin = new Padding(0, 0, 0, 12);
            cardDau.Name = "cardDau";
            cardDau.Radius = 8;
            //
            // lblTen
            //
            lblTen.AutoSize = true;
            lblTen.BackColor = Color.White;
            lblTen.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTen.ForeColor = Color.FromArgb(43, 43, 51);
            lblTen.Location = new Point(18, 12);
            lblTen.Name = "lblTen";
            lblTen.Text = "";
            //
            // lblThongTin
            //
            lblThongTin.AutoSize = true;
            lblThongTin.BackColor = Color.White;
            lblThongTin.Font = new Font("Segoe UI", 9.5F);
            lblThongTin.ForeColor = Color.FromArgb(122, 122, 133);
            lblThongTin.Location = new Point(18, 46);
            lblThongTin.Name = "lblThongTin";
            //
            // lblDiaChi
            //
            lblDiaChi.AutoSize = true;
            lblDiaChi.BackColor = Color.White;
            lblDiaChi.Font = new Font("Segoe UI", 9.5F);
            lblDiaChi.ForeColor = Color.FromArgb(122, 122, 133);
            lblDiaChi.Location = new Point(18, 66);
            lblDiaChi.Name = "lblDiaChi";
            //
            // tlpThongKe
            //
            tlpThongKe.BackColor = Color.FromArgb(253, 246, 248);
            tlpThongKe.ColumnCount = 3;
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpThongKe.Controls.Add(cardDon, 0, 0);
            tlpThongKe.Controls.Add(cardChiTieu, 1, 0);
            tlpThongKe.Controls.Add(cardDoi, 2, 0);
            tlpThongKe.Dock = DockStyle.Fill;
            tlpThongKe.Margin = new Padding(0, 0, 0, 12);
            tlpThongKe.Name = "tlpThongKe";
            tlpThongKe.RowCount = 1;
            tlpThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // cardDon
            //
            cardDon.BackColor = Color.FromArgb(253, 246, 248);
            cardDon.BorderColor = Color.FromArgb(243, 220, 227);
            cardDon.Controls.Add(lblTieuDeThongKe1);
            cardDon.Controls.Add(lblDon);
            cardDon.Dock = DockStyle.Fill;
            cardDon.FillColor = Color.White;
            cardDon.Margin = new Padding(0, 0, 12, 12);
            cardDon.Name = "cardDon";
            cardDon.Radius = 8;
            //
            // lblTieuDeThongKe1
            //
            lblTieuDeThongKe1.AutoSize = true;
            lblTieuDeThongKe1.BackColor = Color.White;
            lblTieuDeThongKe1.Font = new Font("Segoe UI", 9F);
            lblTieuDeThongKe1.ForeColor = Color.FromArgb(122, 122, 133);
            lblTieuDeThongKe1.Location = new Point(14, 8);
            lblTieuDeThongKe1.Name = "lblTieuDeThongKe1";
            lblTieuDeThongKe1.Text = "Đơn hoàn tất";
            //
            // lblDon
            //
            lblDon.AutoSize = true;
            lblDon.BackColor = Color.White;
            lblDon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDon.ForeColor = Color.FromArgb(43, 43, 51);
            lblDon.Location = new Point(14, 28);
            lblDon.Name = "lblDon";
            lblDon.Text = "0";
            //
            // cardChiTieu
            //
            cardChiTieu.BackColor = Color.FromArgb(253, 246, 248);
            cardChiTieu.BorderColor = Color.FromArgb(243, 220, 227);
            cardChiTieu.Controls.Add(lblTieuDeThongKe2);
            cardChiTieu.Controls.Add(lblChiTieu);
            cardChiTieu.Dock = DockStyle.Fill;
            cardChiTieu.FillColor = Color.White;
            cardChiTieu.Margin = new Padding(0, 0, 12, 12);
            cardChiTieu.Name = "cardChiTieu";
            cardChiTieu.Radius = 8;
            //
            // lblTieuDeThongKe2
            //
            lblTieuDeThongKe2.AutoSize = true;
            lblTieuDeThongKe2.BackColor = Color.White;
            lblTieuDeThongKe2.Font = new Font("Segoe UI", 9F);
            lblTieuDeThongKe2.ForeColor = Color.FromArgb(122, 122, 133);
            lblTieuDeThongKe2.Location = new Point(14, 8);
            lblTieuDeThongKe2.Name = "lblTieuDeThongKe2";
            lblTieuDeThongKe2.Text = "Tổng chi tiêu";
            //
            // lblChiTieu
            //
            lblChiTieu.AutoSize = true;
            lblChiTieu.BackColor = Color.White;
            lblChiTieu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChiTieu.ForeColor = Color.FromArgb(43, 43, 51);
            lblChiTieu.Location = new Point(14, 28);
            lblChiTieu.Name = "lblChiTieu";
            lblChiTieu.Text = "0";
            //
            // cardDoi
            //
            cardDoi.BackColor = Color.FromArgb(253, 246, 248);
            cardDoi.BorderColor = Color.FromArgb(243, 220, 227);
            cardDoi.Controls.Add(lblTieuDeThongKe3);
            cardDoi.Controls.Add(lblDoi);
            cardDoi.Dock = DockStyle.Fill;
            cardDoi.FillColor = Color.White;
            cardDoi.Margin = new Padding(0, 0, 0, 12);
            cardDoi.Name = "cardDoi";
            cardDoi.Radius = 8;
            //
            // lblTieuDeThongKe3
            //
            lblTieuDeThongKe3.AutoSize = true;
            lblTieuDeThongKe3.BackColor = Color.White;
            lblTieuDeThongKe3.Font = new Font("Segoe UI", 9F);
            lblTieuDeThongKe3.ForeColor = Color.FromArgb(122, 122, 133);
            lblTieuDeThongKe3.Location = new Point(14, 8);
            lblTieuDeThongKe3.Name = "lblTieuDeThongKe3";
            lblTieuDeThongKe3.Text = "Phiếu đổi hàng";
            //
            // lblDoi
            //
            lblDoi.AutoSize = true;
            lblDoi.BackColor = Color.White;
            lblDoi.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDoi.ForeColor = Color.FromArgb(43, 43, 51);
            lblDoi.Location = new Point(14, 28);
            lblDoi.Name = "lblDoi";
            lblDoi.Text = "0";
            //
            // cardDanhSachDon
            //
            cardDanhSachDon.BackColor = Color.FromArgb(253, 246, 248);
            cardDanhSachDon.BorderColor = Color.FromArgb(243, 220, 227);
            cardDanhSachDon.Controls.Add(tlpDon);
            cardDanhSachDon.Dock = DockStyle.Fill;
            cardDanhSachDon.FillColor = Color.White;
            cardDanhSachDon.Margin = new Padding(0, 0, 0, 12);
            cardDanhSachDon.Name = "cardDanhSachDon";
            cardDanhSachDon.Radius = 8;
            //
            // tlpDon
            //
            tlpDon.BackColor = Color.White;
            tlpDon.ColumnCount = 1;
            tlpDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDon.Controls.Add(lblTieuDeDon, 0, 0);
            tlpDon.Controls.Add(gridDon, 0, 1);
            tlpDon.Dock = DockStyle.Fill;
            tlpDon.Name = "tlpDon";
            tlpDon.Padding = new Padding(14, 10, 14, 10);
            tlpDon.RowCount = 2;
            tlpDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // lblTieuDeDon
            //
            lblTieuDeDon.AutoSize = true;
            lblTieuDeDon.BackColor = Color.White;
            lblTieuDeDon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTieuDeDon.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeDon.Name = "lblTieuDeDon";
            lblTieuDeDon.Text = "Danh sách đơn hàng";
            //
            // gridDon
            //
            gridDon.Columns.AddRange(new DataGridViewColumn[] { colMa, colNgay, colSL, colPt, colTong, colTT });
            gridDon.Dock = DockStyle.Fill;
            gridDon.Name = "gridDon";
            //
            // colMa
            //
            colMa.FillWeight = 14F; colMa.HeaderText = "Mã đơn"; colMa.Name = "colMa";
            colNgay.FillWeight = 22F; colNgay.HeaderText = "Ngày lập"; colNgay.Name = "colNgay";
            colSL.FillWeight = 8F; colSL.HeaderText = "SL"; colSL.Name = "colSL";
            colPt.FillWeight = 18F; colPt.HeaderText = "Thanh toán"; colPt.Name = "colPt";
            colTong.FillWeight = 20F; colTong.HeaderText = "Tổng tiền"; colTong.Name = "colTong";
            colTT.FillWeight = 18F; colTT.HeaderText = "Trạng thái"; colTT.Name = "colTT";
            //
            // cardChiTiet
            //
            cardChiTiet.BackColor = Color.FromArgb(253, 246, 248);
            cardChiTiet.BorderColor = Color.FromArgb(243, 220, 227);
            cardChiTiet.Controls.Add(tlpCt);
            cardChiTiet.Dock = DockStyle.Fill;
            cardChiTiet.FillColor = Color.White;
            cardChiTiet.Margin = new Padding(0);
            cardChiTiet.Name = "cardChiTiet";
            cardChiTiet.Radius = 8;
            //
            // tlpCt
            //
            tlpCt.BackColor = Color.White;
            tlpCt.ColumnCount = 1;
            tlpCt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCt.Controls.Add(lblTieuDeCt, 0, 0);
            tlpCt.Controls.Add(gridCt, 0, 1);
            tlpCt.Dock = DockStyle.Fill;
            tlpCt.Name = "tlpCt";
            tlpCt.Padding = new Padding(14, 10, 14, 10);
            tlpCt.RowCount = 2;
            tlpCt.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpCt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // lblTieuDeCt
            //
            lblTieuDeCt.AutoSize = true;
            lblTieuDeCt.BackColor = Color.White;
            lblTieuDeCt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTieuDeCt.ForeColor = Color.FromArgb(43, 43, 51);
            lblTieuDeCt.Name = "lblTieuDeCt";
            lblTieuDeCt.Text = "Chi tiết đơn hàng";
            //
            // gridCt
            //
            gridCt.Columns.AddRange(new DataGridViewColumn[] { colSP, colMC, colSLCt, colDG, colTTCt });
            gridCt.Dock = DockStyle.Fill;
            gridCt.Name = "gridCt";
            colSP.FillWeight = 34F; colSP.HeaderText = "Sản phẩm"; colSP.Name = "colSP";
            colMC.FillWeight = 22F; colMC.HeaderText = "Màu / Cỡ"; colMC.Name = "colMC";
            colSLCt.FillWeight = 8F; colSLCt.HeaderText = "SL"; colSLCt.Name = "colSLCt";
            colDG.FillWeight = 18F; colDG.HeaderText = "Đơn giá"; colDG.Name = "colDG";
            colTTCt.FillWeight = 18F; colTTCt.HeaderText = "Thành tiền"; colTTCt.Name = "colTTCt";
            //
            // pnlChan
            //
            pnlChan.BackColor = Color.FromArgb(253, 246, 248);
            pnlChan.Controls.Add(btnDong);
            pnlChan.Dock = DockStyle.Fill;
            pnlChan.Name = "pnlChan";
            //
            // btnDong
            //
            btnDong.Anchor = AnchorStyles.Right;
            btnDong.BorderColor = Color.FromArgb(226, 191, 204);
            btnDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(168, 95, 119);
            btnDong.HoverColor = Color.FromArgb(253, 241, 244);
            btnDong.Location = new Point(0, 8);
            btnDong.Name = "btnDong";
            btnDong.NormalColor = Color.White;
            btnDong.Radius = 8;
            btnDong.Size = new Size(110, 40);
            btnDong.Text = "Đóng";
            //
            // FrmLichSuKhach
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(253, 246, 248);
            ClientSize = new Size(980, 740);
            Controls.Add(tlpGoc);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(996, 779);
            Name = "FrmLichSuKhach";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lịch sử mua hàng";
            tlpGoc.ResumeLayout(false);
            cardDau.ResumeLayout(false);
            cardDau.PerformLayout();
            tlpThongKe.ResumeLayout(false);
            cardDon.ResumeLayout(false);
            cardDon.PerformLayout();
            cardChiTieu.ResumeLayout(false);
            cardChiTieu.PerformLayout();
            cardDoi.ResumeLayout(false);
            cardDoi.PerformLayout();
            cardDanhSachDon.ResumeLayout(false);
            tlpDon.ResumeLayout(false);
            tlpDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridDon).EndInit();
            cardChiTiet.ResumeLayout(false);
            tlpCt.ResumeLayout(false);
            tlpCt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridCt).EndInit();
            pnlChan.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpGoc, tlpThongKe, tlpDon, tlpCt;
        private RoundedPanel cardDau, cardDon, cardChiTieu, cardDoi, cardDanhSachDon, cardChiTiet;
        private Label lblTen, lblThongTin, lblDiaChi, lblTieuDeThongKe1, lblTieuDeThongKe2, lblTieuDeThongKe3, lblDon, lblChiTieu, lblDoi, lblTieuDeDon, lblTieuDeCt;
        private DataGridView gridDon, gridCt;
        private DataGridViewTextBoxColumn colMa, colNgay, colSL, colPt, colTong, colTT, colSP, colMC, colSLCt, colDG, colTTCt;
        private Panel pnlChan;
        private RoundedButton btnDong;
    }
}
