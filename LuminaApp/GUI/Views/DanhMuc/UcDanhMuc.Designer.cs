using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.DanhMuc
{
    partial class UcDanhMuc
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
            lblQuanLyDanhMuc = new Label();
            lblQuanLyThuongHieuMauSac = new Label();
            cardDanhMuc = new RoundedPanel();
            tlpThan = new TableLayoutPanel();
            flpTab = new FlowLayoutPanel();
            btnThuongHieu = new RoundedButton();
            btnMauSac = new RoundedButton();
            btnKichCo = new RoundedButton();
            tlpThaoTac = new TableLayoutPanel();
            pnlTim = new RoundedPanel();
            pnlLoc = new RoundedPanel();
            cboLoc = new ComboBox();
            txtTim = new TextBox();
            btnTimKiem = new RoundedButton();
            pnlLuoi = new Panel();
            btnThem = new RoundedButton();
            btnSua = new RoundedButton();
            btnNgung = new RoundedButton();
            pnlTrong = new Panel();
            grid = new DataGridView();
            lblDem = new Label();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colSP = new DataGridViewTextBoxColumn();
            colTT = new DataGridViewTextBoxColumn();
            colNCC = new DataGridViewTextBoxColumn();
            tlpGoc.SuspendLayout();
            pnlDau.SuspendLayout();
            cardDanhMuc.SuspendLayout();
            tlpThan.SuspendLayout();
            flpTab.SuspendLayout();
            tlpThaoTac.SuspendLayout();
            pnlTim.SuspendLayout();
            pnlLoc.SuspendLayout();
            pnlLuoi.SuspendLayout();
            pnlTrong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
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
            tlpGoc.Controls.Add(cardDanhMuc, 0, 1);
            tlpGoc.MinimumSize = new Size(900, 532);
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Padding = new Padding(19, 13, 19, 13);
            // 
            // pnlDau
            // 
            pnlDau.BackColor = Color.FromArgb(253, 246, 248);
            pnlDau.Dock = DockStyle.Fill;
            pnlDau.Controls.Add(lblQuanLyDanhMuc);
            pnlDau.Controls.Add(lblQuanLyThuongHieuMauSac);
            pnlDau.Name = "pnlDau";
            // 
            // lblQuanLyDanhMuc
            // 
            lblQuanLyDanhMuc.AutoSize = true;
            lblQuanLyDanhMuc.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyDanhMuc.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblQuanLyDanhMuc.ForeColor = Color.FromArgb(43, 43, 51);
            lblQuanLyDanhMuc.Name = "lblQuanLyDanhMuc";
            lblQuanLyDanhMuc.Location = new Point(0, 0);
            lblQuanLyDanhMuc.Text = "Quản lý danh mục";
            // 
            // lblQuanLyThuongHieuMauSac
            // 
            lblQuanLyThuongHieuMauSac.AutoSize = true;
            lblQuanLyThuongHieuMauSac.BackColor = Color.FromArgb(253, 246, 248);
            lblQuanLyThuongHieuMauSac.Font = new Font("Segoe UI", 10F);
            lblQuanLyThuongHieuMauSac.ForeColor = Color.FromArgb(122, 122, 133);
            lblQuanLyThuongHieuMauSac.Name = "lblQuanLyThuongHieuMauSac";
            lblQuanLyThuongHieuMauSac.Location = new Point(0, 38);
            lblQuanLyThuongHieuMauSac.Text = "";
            // 
            // cardDanhMuc
            // 
            cardDanhMuc.BackColor = Color.FromArgb(253, 246, 248);
            cardDanhMuc.Radius = 8;
            cardDanhMuc.Dock = DockStyle.Fill;
            cardDanhMuc.Controls.Add(tlpThan);
            cardDanhMuc.Margin = new Padding(0, 0, 0, 0);
            cardDanhMuc.Name = "cardDanhMuc";
            // 
            // tlpThan
            // 
            tlpThan.BackColor = Color.White;
            tlpThan.Dock = DockStyle.Fill;
            tlpThan.ColumnCount = 1;
            tlpThan.RowCount = 4;
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThan.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpThan.Controls.Add(flpTab, 0, 0);
            tlpThan.Controls.Add(tlpThaoTac, 0, 1);
            tlpThan.Controls.Add(pnlTrong, 0, 2);
            tlpThan.Controls.Add(lblDem, 0, 3);
            tlpThan.Name = "tlpThan";
            // 
            // flpTab
            // 
            flpTab.BackColor = Color.White;
            flpTab.Dock = DockStyle.Fill;
            flpTab.FlowDirection = FlowDirection.LeftToRight;
            flpTab.WrapContents = false;
            flpTab.Controls.Add(btnThuongHieu);
            flpTab.Controls.Add(btnMauSac);
            flpTab.Controls.Add(btnKichCo);
            flpTab.Name = "flpTab";
            flpTab.Padding = new Padding(14, 14, 0, 0);
            // 
            // btnThuongHieu
            // 
            btnThuongHieu.BackColor = Color.White;
            btnThuongHieu.Radius = 8;
            btnThuongHieu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThuongHieu.Margin = new Padding(0, 0, 8, 0);
            btnThuongHieu.Name = "btnThuongHieu";
            btnThuongHieu.Size = new Size(122, 40);
            btnThuongHieu.Text = "Thương hiệu";
            // 
            // btnMauSac
            // 
            btnMauSac.BackColor = Color.White;
            btnMauSac.BorderColor = Color.FromArgb(226, 191, 204);
            btnMauSac.NormalColor = Color.White;
            btnMauSac.HoverColor = Color.FromArgb(253, 241, 244);
            btnMauSac.Radius = 8;
            btnMauSac.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMauSac.ForeColor = Color.FromArgb(43, 43, 51);
            btnMauSac.Margin = new Padding(0, 0, 8, 0);
            btnMauSac.Name = "btnMauSac";
            btnMauSac.Size = new Size(122, 40);
            btnMauSac.Text = "Màu sắc";
            // 
            // btnKichCo
            // 
            btnKichCo.BackColor = Color.White;
            btnKichCo.BorderColor = Color.FromArgb(226, 191, 204);
            btnKichCo.NormalColor = Color.White;
            btnKichCo.HoverColor = Color.FromArgb(253, 241, 244);
            btnKichCo.Radius = 8;
            btnKichCo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKichCo.ForeColor = Color.FromArgb(43, 43, 51);
            btnKichCo.Margin = new Padding(0, 0, 8, 0);
            btnKichCo.Name = "btnKichCo";
            btnKichCo.Size = new Size(122, 40);
            btnKichCo.Text = "Kích cỡ";
            // 
            // tlpThaoTac
            // 
            tlpThaoTac.BackColor = Color.White;
            tlpThaoTac.Dock = DockStyle.Fill;
            tlpThaoTac.ColumnCount = 7;
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpThaoTac.RowCount = 1;
            tlpThaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThaoTac.Controls.Add(pnlTim, 0, 0);
            tlpThaoTac.Controls.Add(btnTimKiem, 1, 0);
            tlpThaoTac.Controls.Add(pnlLoc, 2, 0);
            tlpThaoTac.Controls.Add(pnlLuoi, 3, 0);
            tlpThaoTac.Controls.Add(btnThem, 4, 0);
            tlpThaoTac.Controls.Add(btnSua, 5, 0);
            tlpThaoTac.Controls.Add(btnNgung, 6, 0);
            tlpThaoTac.Name = "tlpThaoTac";
            tlpThaoTac.Padding = new Padding(11, 8, 11, 8);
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
            txtTim.PlaceholderText = "Tìm theo mã hoặc tên...";
            txtTim.Font = new Font("Segoe UI", 10F);
            txtTim.Name = "txtTim";
            txtTim.Location = new Point(8, 14);
            txtTim.Size = new Size(336, 18);
            // 
            // pnlLoc
            // 
            pnlLoc.BackColor = Color.White;
            pnlLoc.Dock = DockStyle.Fill;
            pnlLoc.Controls.Add(cboLoc);
            pnlLoc.Margin = new Padding(8, 0, 0, 0);
            pnlLoc.Name = "pnlLoc";
            // 
            // cboLoc
            // 
            cboLoc.BackColor = Color.White;
            cboLoc.Items.AddRange(new object[] { "Mọi trạng thái", "Đang hoạt động", "Ngừng hoạt động" });
            cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoc.Font = new Font("Segoe UI", 10F);
            cboLoc.Name = "cboLoc";
            cboLoc.Location = new Point(8, 10);
            cboLoc.Size = new Size(156, 25);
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
            // pnlLuoi
            // 
            pnlLuoi.BackColor = Color.White;
            pnlLuoi.Dock = DockStyle.Fill;
            pnlLuoi.Name = "pnlLuoi";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Radius = 8;
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.Margin = new Padding(0, 0, 0, 0);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.White;
            btnSua.BorderColor = Color.FromArgb(226, 191, 204);
            btnSua.NormalColor = Color.White;
            btnSua.HoverColor = Color.FromArgb(253, 241, 244);
            btnSua.Radius = 8;
            btnSua.Dock = DockStyle.Fill;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.FromArgb(43, 43, 51);
            btnSua.Margin = new Padding(6, 0, 0, 0);
            btnSua.Name = "btnSua";
            btnSua.Text = "Sửa";
            // 
            // btnNgung
            // 
            btnNgung.BackColor = Color.White;
            btnNgung.BorderColor = Color.FromArgb(226, 191, 204);
            btnNgung.NormalColor = Color.White;
            btnNgung.HoverColor = Color.FromArgb(253, 241, 244);
            btnNgung.Radius = 8;
            btnNgung.Dock = DockStyle.Fill;
            btnNgung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNgung.ForeColor = Color.FromArgb(168, 95, 119);
            btnNgung.Margin = new Padding(6, 0, 0, 0);
            btnNgung.Name = "btnNgung";
            btnNgung.Text = "Ngừng hoạt động";
            // 
            // pnlTrong
            // 
            pnlTrong.BackColor = Color.White;
            pnlTrong.Dock = DockStyle.Fill;
            pnlTrong.Controls.Add(grid);
            pnlTrong.Name = "pnlTrong";
            pnlTrong.Padding = new Padding(14, 0, 14, 0);
            // 
            // grid
            // 
            grid.BackColor = Color.White;
            grid.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colSP, colTT, colNCC });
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
            lblDem.Margin = new Padding(18, 8, 0, 0);
            lblDem.Name = "lblDem";
            lblDem.Text = "6 thương hiệu · Đang chọn TH-001";
            // 
            // colMa
            // 
            colMa.FillWeight = 14F;
            colMa.HeaderText = "Mã thương hiệu";
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.FillWeight = 26F;
            colTen.HeaderText = "Tên thương hiệu";
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colSP
            // 
            colSP.FillWeight = 14F;
            colSP.HeaderText = "Sản phẩm";
            colSP.Name = "colSP";
            colSP.ReadOnly = true;
            // 
            // colTT
            // 
            colTT.FillWeight = 22F;
            colTT.HeaderText = "Trạng thái";
            colTT.Name = "colTT";
            colTT.ReadOnly = true;
            // 
            // colNCC
            // 
            colNCC.FillWeight = 24F;
            colNCC.HeaderText = "Nhà cung cấp";
            colNCC.Name = "colNCC";
            colNCC.ReadOnly = true;
            // 
            // UcDanhMuc
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(253, 246, 248);
            Controls.Add(tlpGoc);
            Name = "UcDanhMuc";
            Size = new Size(1100, 700);
            tlpGoc.ResumeLayout(false);
            pnlDau.ResumeLayout(false);
            cardDanhMuc.ResumeLayout(false);
            tlpThan.ResumeLayout(false);
            flpTab.ResumeLayout(false);
            tlpThaoTac.ResumeLayout(false);
            pnlTim.ResumeLayout(false);
            pnlLoc.ResumeLayout(false);
            pnlLuoi.ResumeLayout(false);
            pnlTrong.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpGoc, tlpThan, tlpThaoTac;
        private Panel pnlDau, pnlLuoi, pnlTrong;
        private Label lblQuanLyDanhMuc, lblQuanLyThuongHieuMauSac, lblDem;
        private RoundedPanel cardDanhMuc, pnlTim;
        private FlowLayoutPanel flpTab;
        private RoundedButton btnThuongHieu, btnMauSac, btnKichCo, btnTimKiem, btnThem, btnSua, btnNgung;
        private TextBox txtTim;
        private RoundedPanel pnlLoc;
        private ComboBox cboLoc;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colSP;
        private DataGridViewTextBoxColumn colTT;
        private DataGridViewTextBoxColumn colNCC;
    }
}
