namespace LuminaApp.GUI
{
    partial class frmLichSuMuaHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            btnCloseX = new Button();
            panel1 = new Panel();
            lblDiaChi = new Label();
            lblEmail = new Label();
            lblSDT = new Label();
            lblMaKH = new Label();
            lblTrangThaiKH = new Label();
            lblTenKH = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlTongDon = new Panel();
            label4 = new Label();
            lblTongDon = new Label();
            label1 = new Label();
            pnlTongChiTieu = new Panel();
            label7 = new Label();
            lblTongChiTieu = new Label();
            label5 = new Label();
            pnlSoLanDoiTra = new Panel();
            label11 = new Label();
            lblSoLanDoiTra = new Label();
            label8 = new Label();
            label9 = new Label();
            dataGridView1 = new DataGridView();
            MaHoaDonCode = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            MoTaSanPham = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            lblTongSoDon = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlTongDon.SuspendLayout();
            pnlTongChiTieu.SuspendLayout();
            pnlSoLanDoiTra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            label2.Location = new Point(38, 33);
            label2.Name = "label2";
            label2.Size = new Size(530, 45);
            label2.TabIndex = 1;
            label2.Text = "Lịch sử mua hàng của khách hàng";
            // 
            // btnCloseX
            // 
            btnCloseX.Location = new Point(1042, 12);
            btnCloseX.Name = "btnCloseX";
            btnCloseX.Size = new Size(58, 34);
            btnCloseX.TabIndex = 2;
            btnCloseX.Text = "x";
            btnCloseX.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(253, 245, 248);
            panel1.Controls.Add(lblDiaChi);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblSDT);
            panel1.Controls.Add(lblMaKH);
            panel1.Controls.Add(lblTrangThaiKH);
            panel1.Controls.Add(lblTenKH);
            panel1.Location = new Point(38, 123);
            panel1.Name = "panel1";
            panel1.Size = new Size(904, 131);
            panel1.TabIndex = 3;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(54, 91);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(65, 25);
            lblDiaChi.TabIndex = 5;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(351, 48);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(189, 48);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(43, 25);
            lblSDT.TabIndex = 3;
            lblSDT.Text = "SDT";
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(54, 48);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(65, 25);
            lblMaKH.TabIndex = 2;
            lblMaKH.Text = "Mã KH";
            // 
            // lblTrangThaiKH
            // 
            lblTrangThaiKH.AutoSize = true;
            lblTrangThaiKH.Location = new Point(238, 13);
            lblTrangThaiKH.Name = "lblTrangThaiKH";
            lblTrangThaiKH.Size = new Size(89, 25);
            lblTrangThaiKH.TabIndex = 1;
            lblTrangThaiKH.Text = "Trạng thái";
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTenKH.Location = new Point(45, 8);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(86, 30);
            lblTenKH.TabIndex = 0;
            lblTenKH.Text = "Tên KH";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(pnlTongDon, 0, 0);
            tableLayoutPanel1.Controls.Add(pnlTongChiTieu, 1, 0);
            tableLayoutPanel1.Controls.Add(pnlSoLanDoiTra, 2, 0);
            tableLayoutPanel1.Location = new Point(38, 288);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(919, 94);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // pnlTongDon
            // 
            pnlTongDon.BackColor = Color.FromArgb(253, 245, 248);
            pnlTongDon.Controls.Add(label4);
            pnlTongDon.Controls.Add(lblTongDon);
            pnlTongDon.Controls.Add(label1);
            pnlTongDon.Location = new Point(3, 3);
            pnlTongDon.Name = "pnlTongDon";
            pnlTongDon.Size = new Size(300, 88);
            pnlTongDon.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(166, 51);
            label4.Name = "label4";
            label4.Size = new Size(89, 25);
            label4.TabIndex = 2;
            label4.Text = "đơn hàng";
            // 
            // lblTongDon
            // 
            lblTongDon.AutoSize = true;
            lblTongDon.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblTongDon.ForeColor = Color.IndianRed;
            lblTongDon.Location = new Point(82, 45);
            lblTongDon.Name = "lblTongDon";
            lblTongDon.Size = new Size(78, 32);
            lblTongDon.TabIndex = 1;
            lblTongDon.Text = "label3";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(5, 8);
            label1.Name = "label1";
            label1.Size = new Size(101, 28);
            label1.TabIndex = 0;
            label1.Text = "Tổng đơn";
            // 
            // pnlTongChiTieu
            // 
            pnlTongChiTieu.BackColor = Color.FromArgb(253, 245, 248);
            pnlTongChiTieu.Controls.Add(label7);
            pnlTongChiTieu.Controls.Add(lblTongChiTieu);
            pnlTongChiTieu.Controls.Add(label5);
            pnlTongChiTieu.Location = new Point(309, 3);
            pnlTongChiTieu.Name = "pnlTongChiTieu";
            pnlTongChiTieu.Size = new Size(300, 88);
            pnlTongChiTieu.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(190, 51);
            label7.Name = "label7";
            label7.Size = new Size(23, 25);
            label7.TabIndex = 2;
            label7.Text = "₫";
            // 
            // lblTongChiTieu
            // 
            lblTongChiTieu.AutoSize = true;
            lblTongChiTieu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblTongChiTieu.ForeColor = Color.IndianRed;
            lblTongChiTieu.Location = new Point(83, 45);
            lblTongChiTieu.Name = "lblTongChiTieu";
            lblTongChiTieu.Size = new Size(78, 32);
            lblTongChiTieu.TabIndex = 1;
            lblTongChiTieu.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label5.Location = new Point(14, 8);
            label5.Name = "label5";
            label5.Size = new Size(132, 28);
            label5.TabIndex = 0;
            label5.Text = "Tổng chi tiêu";
            // 
            // pnlSoLanDoiTra
            // 
            pnlSoLanDoiTra.BackColor = Color.FromArgb(253, 245, 248);
            pnlSoLanDoiTra.Controls.Add(label11);
            pnlSoLanDoiTra.Controls.Add(lblSoLanDoiTra);
            pnlSoLanDoiTra.Controls.Add(label8);
            pnlSoLanDoiTra.Location = new Point(615, 3);
            pnlSoLanDoiTra.Name = "pnlSoLanDoiTra";
            pnlSoLanDoiTra.Size = new Size(300, 88);
            pnlSoLanDoiTra.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(197, 51);
            label11.Name = "label11";
            label11.Size = new Size(35, 25);
            label11.TabIndex = 2;
            label11.Text = "lần";
            // 
            // lblSoLanDoiTra
            // 
            lblSoLanDoiTra.AutoSize = true;
            lblSoLanDoiTra.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblSoLanDoiTra.ForeColor = Color.IndianRed;
            lblSoLanDoiTra.Location = new Point(90, 45);
            lblSoLanDoiTra.Name = "lblSoLanDoiTra";
            lblSoLanDoiTra.Size = new Size(91, 32);
            lblSoLanDoiTra.TabIndex = 1;
            lblSoLanDoiTra.Text = "label10";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label8.Location = new Point(31, 8);
            label8.Name = "label8";
            label8.Size = new Size(103, 28);
            label8.TabIndex = 0;
            label8.Text = "Số lần đổi";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label9.Location = new Point(38, 406);
            label9.Name = "label9";
            label9.Size = new Size(197, 30);
            label9.TabIndex = 5;
            label9.Text = "Đơn hàng đã mua";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { MaHoaDonCode, NgayLap, MoTaSanPham, SoLuong, TongTien, TrangThai });
            dataGridView1.Location = new Point(41, 453);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(923, 193);
            dataGridView1.TabIndex = 6;
            // 
            // MaHoaDonCode
            // 
            MaHoaDonCode.HeaderText = "Mã hóa đơn";
            MaHoaDonCode.MinimumWidth = 8;
            MaHoaDonCode.Name = "MaHoaDonCode";
            MaHoaDonCode.Width = 150;
            // 
            // NgayLap
            // 
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 8;
            NgayLap.Name = "NgayLap";
            NgayLap.Width = 150;
            // 
            // MoTaSanPham
            // 
            MoTaSanPham.HeaderText = "Sản phẩm · Màu · Cỡ";
            MoTaSanPham.MinimumWidth = 8;
            MoTaSanPham.Name = "MoTaSanPham";
            MoTaSanPham.Width = 150;
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 8;
            SoLuong.Name = "SoLuong";
            SoLuong.Width = 150;
            // 
            // TongTien
            // 
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 8;
            TongTien.Name = "TongTien";
            TongTien.Width = 150;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 8;
            TrangThai.Name = "TrangThai";
            TrangThai.Width = 150;
            // 
            // lblTongSoDon
            // 
            lblTongSoDon.AutoSize = true;
            lblTongSoDon.Location = new Point(762, 411);
            lblTongSoDon.Name = "lblTongSoDon";
            lblTongSoDon.Size = new Size(59, 25);
            lblTongSoDon.TabIndex = 7;
            lblTongSoDon.Text = "label3";
            // 
            // frmLichSuMuaHang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1112, 658);
            Controls.Add(lblTongSoDon);
            Controls.Add(dataGridView1);
            Controls.Add(label9);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(btnCloseX);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLichSuMuaHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmLichSuMuaHang";
            Load += frmLichSuMuaHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            pnlTongDon.ResumeLayout(false);
            pnlTongDon.PerformLayout();
            pnlTongChiTieu.ResumeLayout(false);
            pnlTongChiTieu.PerformLayout();
            pnlSoLanDoiTra.ResumeLayout(false);
            pnlSoLanDoiTra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button btnCloseX;
        private Panel panel1;
        private Label lblDiaChi;
        private Label lblEmail;
        private Label lblSDT;
        private Label lblMaKH;
        private Label lblTrangThaiKH;
        private Label lblTenKH;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label9;
        private DataGridView dataGridView1;
        private Panel pnlTongDon;
        private Label label4;
        private Label lblTongDon;
        private Label label1;
        private Panel pnlTongChiTieu;
        private Label label7;
        private Label lblTongChiTieu;
        private Label label5;
        private Panel pnlSoLanDoiTra;
        private Label label11;
        private Label lblSoLanDoiTra;
        private Label label8;
        private Label lblTongSoDon;
        private DataGridViewTextBoxColumn MaHoaDonCode;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn MoTaSanPham;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn TrangThai;
    }
}