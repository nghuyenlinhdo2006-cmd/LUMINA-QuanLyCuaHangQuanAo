using LuminaApp.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LuminaApp.DTO;

namespace LuminaApp.GUI
{
    public partial class frmLichSuMuaHang : Form
    {
        private readonly CustomerService _customerService;
        private readonly int _maKhachHang;
        private const int PageSize = 4;
        private List<CustomerOrderHistoryItemDTO> _allOrders = new();
        private int _currentPage = 1;
        public frmLichSuMuaHang(CustomerService customerService, int maKhachHang)
        {
            InitializeComponent();
            _customerService = customerService;
            _maKhachHang = maKhachHang;
            btnCloseX.Click += (_, _) => Close();

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
        }
        private async Task LoadDataAsync()
        {
            try
            {
                CustomerPurchaseHistoryViewDTO? data =
                    await _customerService.GetPurchaseHistoryViewAsync(_maKhachHang);

                if (data == null)
                {
                    MessageBox.Show("Không tìm thấy lịch sử của khách hàng này.");
                    Close();
                    return;
                }

                lblTenKH.Text = data.TenKhachHang;
                lblTrangThaiKH.Text = string.IsNullOrWhiteSpace(data.TrangThaiKhachHang)
                    ? "Đang sử dụng"
                    : data.TrangThaiKhachHang;
                lblMaKH.Text = data.MaKhachHangCode;
                lblSDT.Text = data.SDT ?? "—";
                lblEmail.Text = data.Email ?? "—";
                lblDiaChi.Text = $"Địa chỉ: {data.DiaChi ?? "—"}";

                lblTongDon.Text = data.TongDon.ToString("D2");
                lblTongChiTieu.Text = $"{data.TongChiTieu:#,##0} ₫";
                lblSoLanDoiTra.Text = data.SoLanDoiTra.ToString("D2");

                lblTongSoDon.Text = $"{data.TongDon} đơn hàng · Mới nhất trước";

                _allOrders = data.DonHangs ?? new List<CustomerOrderHistoryItemDTO>();
                _currentPage = 1;
                RenderPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải lịch sử mua hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private Task ChangePageAsync(int targetPage)
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_allOrders.Count / (double)PageSize));
            if (targetPage < 1 || targetPage > totalPages)
                return Task.CompletedTask;

            _currentPage = targetPage;
            RenderPage();
            return Task.CompletedTask;
        }
        private void RenderPage()
        {
            int totalItems = _allOrders.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);

            var pageItems = _allOrders
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = pageItems;

            int start = totalItems == 0 ? 0 : (_currentPage - 1) * PageSize + 1;
            int end = Math.Min(_currentPage * PageSize, totalItems);
        }

        private async void frmLichSuMuaHang_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }
    }
}
