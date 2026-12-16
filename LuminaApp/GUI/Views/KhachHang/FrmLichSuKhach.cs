using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;
using static LuminaApp.GUI.Controls.DungChung;

namespace LuminaApp.GUI.Views.KhachHang
{
    // Lịch sử mua hàng của một khách: thông tin + thống kê, danh sách đơn, chi tiết từng đơn.
    // Giao diện nằm trong FrmLichSuKhach.Designer.cs (kéo thả được).
    public partial class FrmLichSuKhach : Form
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";

        private CustomerService _service = null!;
        private int _maKhach;
        private LichSuKhachDTO? _dl;

        public FrmLichSuKhach()
        {
            InitializeComponent();
            GiaoDien.ApDungFont(this);
            KieuLuoiThietKe(gridDon, 40);
            KieuLuoiThietKe(gridCt, 38);
            gridCt.DefaultCellStyle.SelectionBackColor = Color.White;
            gridCt.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            if (DesignMode) return;

            MinimumSize = Size;
            CancelButton = btnDong;
            btnDong.Click += (s, e) => Close();
            gridDon.CellPainting += (s, e) => VeO(gridDon, e, 5, MauChipDon);
            gridDon.SelectionChanged += (s, e) => HienChiTiet();
            pnlChan.Resize += (s, e) => btnDong.Left = pnlChan.Width - btnDong.Width;
            Load += async (s, e) => await TaiAsync();
        }

        public FrmLichSuKhach(CustomerService service, int maKhach) : this()
        {
            _service = service; _maKhach = maKhach;
        }

        private static string TenTt(string ma) => ma == "DaHoanTat" ? "Hoàn tất" : ma == "DaHuy" ? "Đã hủy" : ma == "ChoXacNhan" ? "Chờ xác nhận" : ma;
        private static (Color nen, Color chu) MauChipDon(string t) =>
            t == "Hoàn tất" ? (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh)
            : t == "Chờ xác nhận" ? (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12))
            : (Color.FromArgb(0xFB, 0xE1, 0xE4), Color.FromArgb(0xB0, 0x3A, 0x48));

        private async Task TaiAsync()
        {
            try
            {
                _dl = await _service.LayLichSuChiTietAsync(_maKhach);
                if (_dl == null) { GiaoDien.ThongBao("Không tìm thấy khách hàng này."); Close(); return; }
                Text = "Lịch sử mua hàng · " + _dl.Ten;
                lblTen.Text = _dl.Ten + "  ·  " + _dl.MaHienThi;
                lblThongTin.Text = "Điện thoại: " + (string.IsNullOrWhiteSpace(_dl.Sdt) ? "—" : _dl.Sdt) + "      Email: " + (string.IsNullOrWhiteSpace(_dl.Email) ? "—" : _dl.Email)
                    + "      Trạng thái: " + (string.IsNullOrWhiteSpace(_dl.TrangThai) ? "—" : _dl.TrangThai);
                lblDiaChi.Text = "Địa chỉ: " + (string.IsNullOrWhiteSpace(_dl.DiaChi) ? "—" : _dl.DiaChi);
                lblDon.Text = _dl.TongDonHoanTat.ToString("N0", Vi);
                lblChiTieu.Text = Tien(_dl.TongChiTieu);
                lblDoi.Text = _dl.SoPhieuDoi.ToString("N0", Vi);
                lblTieuDeDon.Text = "Danh sách đơn hàng (" + _dl.Don.Count + " đơn, mới nhất trước)";
                gridDon.Rows.Clear();
                foreach (var d in _dl.Don)
                {
                    int i = gridDon.Rows.Add(d.MaHienThi, d.NgayLap.ToString("dd/MM/yyyy HH:mm"), d.SoLuong, d.PhuongThuc == "TienMat" ? "Tiền mặt" : d.PhuongThuc == "ChuyenKhoan" ? "Chuyển khoản" : d.PhuongThuc, Tien(d.TongTien), TenTt(d.TrangThai));
                    gridDon.Rows[i].Tag = d.MaHoaDon;
                }
                gridDon.ClearSelection();
                if (gridDon.Rows.Count > 0) { gridDon.Rows[0].Selected = true; gridDon.CurrentCell = gridDon.Rows[0].Cells[0]; }
                else { lblTieuDeCt.Text = "Khách hàng này chưa có đơn hàng nào"; gridCt.Rows.Clear(); }
                HienChiTiet();
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private void HienChiTiet()
        {
            gridCt.Rows.Clear();
            if (_dl == null || gridDon.SelectedRows.Count == 0) return;
            if (gridDon.SelectedRows[0].Tag is not int maDon) return;   // dòng vừa Add, chưa gán Tag
            var d = _dl.Don.FirstOrDefault(x => x.MaHoaDon == maDon);
            if (d == null) return;
            lblTieuDeCt.Text = "Chi tiết " + d.MaHienThi + (d.GiamGia > 0 ? "  ·  Giảm giá " + Tien(d.GiamGia) : "");
            foreach (var c in d.Dong) gridCt.Rows.Add(c.SanPham, c.MauCo, c.SoLuong, Tien(c.DonGia), Tien(c.ThanhTien));
            gridCt.ClearSelection();
        }
    }
}
