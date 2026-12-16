using LuminaApp.BLL;
using LuminaApp.DTO;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuminaApp.GUI
{
    public partial class ucSuppliers : UserControl
    {
        private readonly SupplierService _supplierService;

        public ucSuppliers(SupplierService supplierService)
        {
            InitializeComponent();

            _supplierService = supplierService;

            this.Load += ucSuppliers_Load;
            btnThemMoi.Click += btnThemMoi_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnNgungHoatDong.Click += btnNgungHoatDong_Click;
            btnDatLai.Click += btnDatLai_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            btnHienThiTatCa.Click += btnHienThiTatCa_Click;
            dgvNhaCungCap.CellClick += dgvNhaCungCap_CellClick;
        }

        private async void ucSuppliers_Load(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private async Task LoadSuppliersAsync()
        {
            try
            {
                var suppliers = await _supplierService.GetAllAsync();
                dgvNhaCungCap.AutoGenerateColumns = false;
                dgvNhaCungCap.DataSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách nhà cung cấp: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnHienThiTatCa_Click(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            cboTrangThai.SelectedIndex = -1;

            dgvNhaCungCap.ClearSelection();
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                await LoadSuppliersAsync();
                return;
            }

            try
            {
                var suppliers = await _supplierService.SearchAsync(tuKhoa);

                dgvNhaCungCap.AutoGenerateColumns = false;
                dgvNhaCungCap.DataSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm nhà cung cấp: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnNgungHoatDong_Click(object sender, EventArgs e)
        {
            if (dgvNhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần ngừng hoạt động!");
                return;
            }

            int maNCC = Convert.ToInt32(
                dgvNhaCungCap.CurrentRow.Cells["colMa"].Value);

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn ngừng hoạt động nhà cung cấp này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _supplierService.NgungHoatDongAsync(maNCC);

                    MessageBox.Show("Ngừng hoạt động nhà cung cấp thành công!");

                    await LoadSuppliersAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi ngừng hoạt động: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

            }
        }
        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];

            txtMaNCC.Text = row.Cells["colMa"].Value.ToString();
            txtTenNCC.Text = row.Cells["colTen"].Value.ToString();
            txtSoDienThoai.Text = row.Cells["colSdt"].Value.ToString();
            txtEmail.Text = row.Cells["colEmail"].Value.ToString();
            txtDiaChi.Text = row.Cells["colDiaChi"].Value.ToString();
            cboTrangThai.Text = row.Cells["colTrangThai"].Value.ToString();
        }

    
        private async void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!");
                txtTenNCC.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Vui lòng chọn trạng thái nhà cung cấp!");
                cboTrangThai.Focus();
                return;
            }

            try
            {
                SupplierDTO supplier = new SupplierDTO();

                supplier.TenNhaCungCap = txtTenNCC.Text.Trim();
                supplier.Sdt = txtSoDienThoai.Text.Trim();
                supplier.Email = txtEmail.Text.Trim();
                supplier.DiaChi = txtDiaChi.Text.Trim();
                supplier.TrangThai = cboTrangThai.Text;

                await _supplierService.AddAsync(supplier);

                MessageBox.Show("Thêm nhà cung cấp thành công!");

                await LoadSuppliersAsync();

                btnDatLai_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm nhà cung cấp: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần cập nhật!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!");
                txtTenNCC.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Vui lòng chọn trạng thái nhà cung cấp!");
                cboTrangThai.Focus();
                return;
            }

            try
            {
                SupplierDTO supplier = new SupplierDTO();

                supplier.MaNhaCungCap = Convert.ToInt32(txtMaNCC.Text);
                supplier.TenNhaCungCap = txtTenNCC.Text.Trim();
                supplier.Sdt = txtSoDienThoai.Text.Trim();
                supplier.Email = txtEmail.Text.Trim();
                supplier.DiaChi = txtDiaChi.Text.Trim();
                supplier.TrangThai = cboTrangThai.Text;

                await _supplierService.UpdateAsync(supplier);

                MessageBox.Show("Cập nhật nhà cung cấp thành công!");

                await LoadSuppliersAsync();

                btnDatLai_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật nhà cung cấp: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
    }
