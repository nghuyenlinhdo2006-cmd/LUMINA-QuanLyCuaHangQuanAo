using LuminaApp.BLL;
using LuminaApp.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuminaApp.GUI
{
    public partial class ucCustomers : UserControl
    {
        private readonly CustomerService _customerService;
        private int _selectedMaKH = 0;
        private bool _dangTimKiem = false;

        public ucCustomers(CustomerService customerService)
        {
            InitializeComponent();
            _customerService = customerService;

            dataGridView1.AutoGenerateColumns = false;

            this.Load += ucCustomers_Load;
            btnThemmoi.Click += btnThemmoi_Click;
            btnCapnhat.Click += btnCapnhat_Click;
            btnDatlai.Click += btnDatlai_Click;
            btnTimkiem.Click += btnTimkiem_Click;
            btnXoa.Click += btnXoa_Click;
            btnHienthi.Click += btnHienthi_Click;
            txtTimkiem.TextChanged += txtTimkiem_TextChanged;
            dataGridView1.Click += dataGridView1_Click;
            CapNhatTrangThaiNut();
        }

        private async void ucCustomers_Load(object sender, EventArgs e)
        {
            _dangTimKiem = false;
            await LoadCustomersAsync();
        }
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _customerService.GetAllAsync();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = customers;
                lblTrangthai.Text = $"{customers.Count} khách hàng";

                _selectedMaKH = 0;
                CapNhatTrangThaiNut();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnHienthi_Click(object sender, EventArgs e)
        {
            _dangTimKiem = false;
            txtTimkiem.Clear();
            await LoadCustomersAsync();
        }

        private async void btnDatlai_Click(object sender, EventArgs e)
        {
            _selectedMaKH = 0;
            txtHoten.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiachi.Clear();
            dataGridView1.ClearSelection();
            //lblTrangthai.Text = $"{dataGridView1.Rows.Count} khách hàng";
            if (_dangTimKiem && !string.IsNullOrWhiteSpace(txtTimkiem.Text))
            {
                await TimKiemTheoTuKhoaAsync(txtTimkiem.Text.Trim());
            }
            else
            {
                _dangTimKiem = false;
                txtTimkiem.Clear();
                await LoadCustomersAsync();
            }
        }

        private void CapNhatTrangThaiNut()
        {
            bool daChonKhach = _selectedMaKH > 0;
            btnCapnhat.Enabled = daChonKhach;
            btnXoa.Enabled = daChonKhach;
            btnDatlai.Enabled = daChonKhach;
            btnHienthi.Enabled = _dangTimKiem;
            btnXemlichsu.Enabled = daChonKhach;
        }

        private async void btnThemmoi_Click(object sender, EventArgs e)
        {       
            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!");
                txtHoten.Focus();
                return;
            }

            try
            {
                var customer = new CustomerDTO
                {
                    TenKhachHang = txtHoten.Text.Trim(),
                    SDT = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    DiaChi = txtDiachi.Text.Trim(),
                    TrangThai = "Hoạt động"
                };

                await _customerService.AddAsync(customer);

                MessageBox.Show("Thêm khách hàng thành công!");

                _dangTimKiem = false;
                txtTimkiem.Clear();
                await LoadCustomersAsync();
                btnDatlai_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (_selectedMaKH <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!");
                txtHoten.Focus();
                return;
            }

            try
            {
                var customer = new CustomerDTO
                {
                    MaKhachHang = _selectedMaKH,
                    TenKhachHang = txtHoten.Text.Trim(),
                    SDT = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    DiaChi = txtDiachi.Text.Trim(),
                    TrangThai = "Đang Hoạt động"
                };

                await _customerService.UpdateAsync(customer);

                MessageBox.Show("Cập nhật khách hàng thành công!");

                _dangTimKiem = false;
                txtTimkiem.Clear();
                await LoadCustomersAsync();
                btnDatlai_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnTimkiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimkiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                _dangTimKiem = false;
                await LoadCustomersAsync();
                return;
            }
            await TimKiemTheoTuKhoaAsync(tuKhoa);

            //try
            //{
            //    var customers = await _customerService.SearchAsync(tuKhoa);
            //    dataGridView1.DataSource = null;
            //    dataGridView1.DataSource = customers;
            //    lblTrangthai.Text = $"{customers.Count} khách hàng";

            //    _selectedMaKH = 0;
            //    CapNhatTrangThaiNut();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(
            //        "Lỗi tìm kiếm khách hàng: " + ex.Message,
            //        "Lỗi",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error);
            //}
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                return;
            }

            if (dataGridView1.CurrentRow.DataBoundItem is CustomerDTO customer)
            {
                _selectedMaKH = customer.MaKhachHang;
                txtHoten.Text = customer.TenKhachHang;
                txtSDT.Text = customer.SDT ?? string.Empty;
                txtEmail.Text = customer.Email ?? string.Empty;
                txtDiachi.Text = customer.DiaChi ?? string.Empty;
                lblTrangthai.Text = $"{dataGridView1.Rows.Count} khách hàng · Đang chọn KH-{customer.MaKhachHang:D3}";

                CapNhatTrangThaiNut();
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaKH <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khách hàng KH-{_selectedMaKH:D3} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _customerService.DeleteAsync(_selectedMaKH);

                MessageBox.Show("Xóa khách hàng thành công!");

                await LoadCustomersAsync();
                btnDatlai_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async Task TimKiemTheoTuKhoaAsync(string tuKhoa)
        {
            try
            {
                var customers = await _customerService.SearchAsync(tuKhoa);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = customers;
                lblTrangthai.Text = $"{customers.Count} khách hàng";

                _dangTimKiem = true;
                _selectedMaKH = 0;
                CapNhatTrangThaiNut();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async void txtTimkiem_TextChanged(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimkiem.Text) && _dangTimKiem)
            {
                _dangTimKiem = false;
                await LoadCustomersAsync();
            }
        }

        private void btnXemlichsu_Click(object sender, EventArgs e)
        {
            if (_selectedMaKH <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xem lịch sử mua hàng!");
                return;
            }

            using var frm = new frmLichSuMuaHang(_customerService, _selectedMaKH);
            frm.ShowDialog(this);
        }
    }
}