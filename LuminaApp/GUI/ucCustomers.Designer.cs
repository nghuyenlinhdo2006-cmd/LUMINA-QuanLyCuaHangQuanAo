namespace LuminaApp.GUI
{
    partial class ucCustomers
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMota = new Label();
            pnlTimkiem = new Panel();
            btnHienthi = new Button();
            btnTimkiem = new Button();
            txtTimkiem = new TextBox();
            pnlDanhsach = new Panel();
            lblTieudenho = new Label();
            lblTrangthai = new Label();
            dataGridView1 = new DataGridView();
            colCustomerCode = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colPhoneNumber = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            label2 = new Label();
            pnlThongtinKH = new Panel();
            btnXemlichsu = new Button();
            btnXoa = new Button();
            btnThemmoi = new Button();
            btnCapnhat = new Button();
            btnDatlai = new Button();
            txtDiachi = new TextBox();
            txtEmail = new TextBox();
            txtHoten = new TextBox();
            txtSDT = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            lblThongtinKH = new Label();
            lblTieude = new Label();
            pnlTimkiem.SuspendLayout();
            pnlDanhsach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlThongtinKH.SuspendLayout();
            SuspendLayout();
            // 
            // lblMota
            // 
            lblMota.AutoSize = true;
            lblMota.Font = new Font("Segoe UI", 9.5F);
            lblMota.ForeColor = Color.FromArgb(122, 112, 117);
            lblMota.Location = new Point(82, 83);
            lblMota.Name = "lblMota";
            lblMota.Size = new Size(329, 25);
            lblMota.TabIndex = 1;
            lblMota.Text = "Tra cứu và cập nhật hồ sơ khách hàng";
            // 
            // pnlTimkiem
            // 
            pnlTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTimkiem.BackColor = Color.White;
            pnlTimkiem.Controls.Add(btnHienthi);
            pnlTimkiem.Controls.Add(btnTimkiem);
            pnlTimkiem.Controls.Add(txtTimkiem);
            pnlTimkiem.Location = new Point(24, 108);
            pnlTimkiem.Margin = new Padding(0, 0, 0, 12);
            pnlTimkiem.Name = "pnlTimkiem";
            pnlTimkiem.Padding = new Padding(16);
            pnlTimkiem.Size = new Size(1351, 69);
            pnlTimkiem.TabIndex = 2;
            // 
            // btnHienthi
            // 
            btnHienthi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHienthi.Location = new Point(1181, 18);
            btnHienthi.Name = "btnHienthi";
            btnHienthi.Size = new Size(151, 31);
            btnHienthi.TabIndex = 2;
            btnHienthi.Text = "Hiển thị tất cả";
            btnHienthi.UseVisualStyleBackColor = true;
            btnHienthi.Click += btnHienthi_Click;
            // 
            // btnTimkiem
            // 
            btnTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimkiem.Location = new Point(1063, 18);
            btnTimkiem.Name = "btnTimkiem";
            btnTimkiem.Size = new Size(112, 32);
            btnTimkiem.TabIndex = 1;
            btnTimkiem.Text = "Tìm kiếm";
            btnTimkiem.UseVisualStyleBackColor = true;
            btnTimkiem.Click += btnTimkiem_Click;
            // 
            // txtTimkiem
            // 
            txtTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimkiem.Location = new Point(34, 18);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.PlaceholderText = "Nhập mã, tên hoặc số điện thoại...";
            txtTimkiem.Size = new Size(994, 31);
            txtTimkiem.TabIndex = 0;
            // 
            // pnlDanhsach
            // 
            pnlDanhsach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDanhsach.BackColor = Color.White;
            pnlDanhsach.Controls.Add(lblTieudenho);
            pnlDanhsach.Controls.Add(lblTrangthai);
            pnlDanhsach.Controls.Add(dataGridView1);
            pnlDanhsach.Controls.Add(label2);
            pnlDanhsach.Location = new Point(3, 196);
            pnlDanhsach.Name = "pnlDanhsach";
            pnlDanhsach.Size = new Size(956, 590);
            pnlDanhsach.TabIndex = 3;
            // 
            // lblTieudenho
            // 
            lblTieudenho.AutoSize = true;
            lblTieudenho.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTieudenho.Location = new Point(15, 10);
            lblTieudenho.Name = "lblTieudenho";
            lblTieudenho.Size = new Size(261, 32);
            lblTieudenho.TabIndex = 3;
            lblTieudenho.Text = "Danh sách khách hàng";
            // 
            // lblTrangthai
            // 
            lblTrangthai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTrangthai.AutoSize = true;
            lblTrangthai.Font = new Font("Segoe UI", 9.5F);
            lblTrangthai.ForeColor = Color.FromArgb(122, 112, 117);
            lblTrangthai.Location = new Point(15, 552);
            lblTrangthai.Name = "lblTrangthai";
            lblTrangthai.Size = new Size(243, 25);
            lblTrangthai.TabIndex = 2;
            lblTrangthai.Text = "Chưa chọn khách hàng nào";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colCustomerCode, colFullName, colPhoneNumber, colEmail });
            dataGridView1.Location = new Point(3, 50);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(932, 499);
            dataGridView1.TabIndex = 1;
            dataGridView1.Click += dataGridView1_Click;
            // 
            // colCustomerCode
            // 
            colCustomerCode.DataPropertyName = "MaKhachHang";
            colCustomerCode.HeaderText = "Mã KH";
            colCustomerCode.MinimumWidth = 8;
            colCustomerCode.Name = "colCustomerCode";
            // 
            // colFullName
            // 
            colFullName.DataPropertyName = "TenKhachHang";
            colFullName.HeaderText = "Họ và tên";
            colFullName.MinimumWidth = 8;
            colFullName.Name = "colFullName";
            // 
            // colPhoneNumber
            // 
            colPhoneNumber.DataPropertyName = "SDT";
            colPhoneNumber.HeaderText = "Điện thoại";
            colPhoneNumber.MinimumWidth = 8;
            colPhoneNumber.Name = "colPhoneNumber";
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 8;
            colEmail.Name = "colEmail";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 8);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 0;
            // 
            // pnlThongtinKH
            // 
            pnlThongtinKH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlThongtinKH.BackColor = Color.White;
            pnlThongtinKH.Controls.Add(btnXemlichsu);
            pnlThongtinKH.Controls.Add(btnXoa);
            pnlThongtinKH.Controls.Add(btnThemmoi);
            pnlThongtinKH.Controls.Add(btnCapnhat);
            pnlThongtinKH.Controls.Add(btnDatlai);
            pnlThongtinKH.Controls.Add(txtDiachi);
            pnlThongtinKH.Controls.Add(txtEmail);
            pnlThongtinKH.Controls.Add(txtHoten);
            pnlThongtinKH.Controls.Add(txtSDT);
            pnlThongtinKH.Controls.Add(label8);
            pnlThongtinKH.Controls.Add(label7);
            pnlThongtinKH.Controls.Add(label6);
            pnlThongtinKH.Controls.Add(label5);
            pnlThongtinKH.Controls.Add(lblThongtinKH);
            pnlThongtinKH.Location = new Point(965, 196);
            pnlThongtinKH.Name = "pnlThongtinKH";
            pnlThongtinKH.Size = new Size(396, 590);
            pnlThongtinKH.TabIndex = 4;
            // 
            // btnXemlichsu
            // 
            btnXemlichsu.Location = new Point(86, 552);
            btnXemlichsu.Name = "btnXemlichsu";
            btnXemlichsu.Size = new Size(207, 34);
            btnXemlichsu.TabIndex = 13;
            btnXemlichsu.Text = "Xem lịch sử mua hàng";
            btnXemlichsu.UseVisualStyleBackColor = true;
            btnXemlichsu.Click += btnXemlichsu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoa.Location = new Point(227, 445);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 34);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThemmoi
            // 
            btnThemmoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThemmoi.Location = new Point(227, 494);
            btnThemmoi.Name = "btnThemmoi";
            btnThemmoi.Size = new Size(150, 34);
            btnThemmoi.TabIndex = 11;
            btnThemmoi.Text = "Thêm mới";
            btnThemmoi.UseVisualStyleBackColor = true;
            btnThemmoi.Click += btnThemmoi_Click;
            // 
            // btnCapnhat
            // 
            btnCapnhat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCapnhat.Location = new Point(16, 494);
            btnCapnhat.Name = "btnCapnhat";
            btnCapnhat.Size = new Size(150, 34);
            btnCapnhat.TabIndex = 10;
            btnCapnhat.Text = "Cập nhật";
            btnCapnhat.UseVisualStyleBackColor = true;
            btnCapnhat.Click += btnCapnhat_Click;
            // 
            // btnDatlai
            // 
            btnDatlai.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDatlai.Location = new Point(16, 445);
            btnDatlai.Name = "btnDatlai";
            btnDatlai.Size = new Size(150, 34);
            btnDatlai.TabIndex = 9;
            btnDatlai.Text = "Đặt lại";
            btnDatlai.UseVisualStyleBackColor = true;
            btnDatlai.Click += btnDatlai_Click;
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(51, 390);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(313, 31);
            txtDiachi.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(51, 297);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(313, 31);
            txtEmail.TabIndex = 7;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(51, 104);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(313, 31);
            txtHoten.TabIndex = 6;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(51, 206);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(313, 31);
            txtSDT.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label8.Location = new Point(16, 348);
            label8.Name = "label8";
            label8.Size = new Size(71, 28);
            label8.TabIndex = 4;
            label8.Text = "Địa chỉ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label7.Location = new Point(16, 251);
            label7.Name = "label7";
            label7.Size = new Size(59, 28);
            label7.TabIndex = 3;
            label7.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label6.Location = new Point(16, 154);
            label6.Name = "label6";
            label6.Size = new Size(128, 28);
            label6.TabIndex = 2;
            label6.Text = "Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(16, 64);
            label5.Name = "label5";
            label5.Size = new Size(96, 28);
            label5.TabIndex = 1;
            label5.Text = "Họ và tên";
            // 
            // lblThongtinKH
            // 
            lblThongtinKH.AutoSize = true;
            lblThongtinKH.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblThongtinKH.Location = new Point(16, 10);
            lblThongtinKH.Name = "lblThongtinKH";
            lblThongtinKH.Size = new Size(253, 32);
            lblThongtinKH.TabIndex = 0;
            lblThongtinKH.Text = "Thông tin khách hàng";
            // 
            // lblTieude
            // 
            lblTieude.AutoSize = true;
            lblTieude.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTieude.ForeColor = Color.FromArgb(45, 42, 46);
            lblTieude.Location = new Point(46, 29);
            lblTieude.Name = "lblTieude";
            lblTieude.Size = new Size(381, 54);
            lblTieude.TabIndex = 5;
            lblTieude.Text = "Quản lý khách hàng";
            // 
            // ucCustomers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 245, 248);
            Controls.Add(lblTieude);
            Controls.Add(pnlThongtinKH);
            Controls.Add(pnlDanhsach);
            Controls.Add(pnlTimkiem);
            Controls.Add(lblMota);
            Name = "ucCustomers";
            Padding = new Padding(24);
            Size = new Size(1387, 806);
            Load += ucCustomers_Load;
            pnlTimkiem.ResumeLayout(false);
            pnlTimkiem.PerformLayout();
            pnlDanhsach.ResumeLayout(false);
            pnlDanhsach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlThongtinKH.ResumeLayout(false);
            pnlThongtinKH.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMota;
        private Panel pnlTimkiem;
        private Button btnHienthi;
        private Button btnTimkiem;
        private TextBox txtTimkiem;
        private Panel pnlDanhsach;
        private Label label2;
        private DataGridView dataGridView1;
        private Label lblTrangthai;
        private Panel pnlThongtinKH;
        private TextBox txtDiachi;
        private TextBox txtEmail;
        private TextBox txtHoten;
        private TextBox txtSDT;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label lblThongtinKH;
        private Button btnDatlai;
        private Button btnThemmoi;
        private Button btnCapnhat;
        private Label lblTieude;
        private Label lblTieudenho;
        private DataGridViewTextBoxColumn colCustomerCode;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colPhoneNumber;
        private DataGridViewTextBoxColumn colEmail;
        private Button btnXoa;
        private Button btnXemlichsu;
    }
}
