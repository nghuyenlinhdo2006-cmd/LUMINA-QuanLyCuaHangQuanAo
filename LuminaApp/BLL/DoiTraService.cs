using System.Text.RegularExpressions;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class DoiTraService
    {
        public static readonly string[] LyDoMau = { "Không vừa kích cỡ", "Sản phẩm bị lỗi", "Khách đổi ý", "Khác" };

        private readonly DoiTraRepository _repo;

        public DoiTraService(DoiTraRepository repo)
        {
            _repo = repo;
        }

        // Gợi ý ô tìm đơn: danh sách mã đơn (DH-0001...) rồi đến tên các khách (không lặp, bỏ "Khách lẻ")
        public async Task<List<string>> GoiYDonAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            List<(int ma, string khach)> cacDon = await _repo.LayDonHoanTatGanDayAsync();

            List<string> ketQua = new List<string>();
            foreach ((int ma, string khach) don in cacDon)
            {
                ketQua.Add("DH-" + don.ma.ToString("D4"));
            }
            foreach ((int ma, string khach) don in cacDon)
            {
                if (don.khach != "Khách lẻ" && !ketQua.Contains(don.khach))
                {
                    ketQua.Add(don.khach);
                }
            }
            return ketQua;
        }

        // Tìm đơn gốc để đổi hàng. Nhận "DH-0186", "186"... hoặc tên khách.
        // Ném lỗi dễ hiểu nếu không có hoặc đơn chưa hoàn tất
        public async Task<DonGocDTO> TimDonAsync(string? maDon)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            string nhap = (maDon ?? "").Trim();
            Match khopMa = Regex.Match(nhap, @"^\s*(?:dh)?[-\s]*(\d+)", RegexOptions.IgnoreCase);

            // Không phải mã đơn mà gõ tên khách: lấy đơn hoàn tất gần nhất khớp tên (không phân biệt dấu)
            if (!khopMa.Success && nhap.Length > 0)
            {
                List<(int ma, string khach)> cacDon = await _repo.LayDonHoanTatGanDayAsync();
                List<(int ma, string khach)> donKhop = new List<(int ma, string khach)>();
                foreach ((int ma, string khach) don in cacDon)
                {
                    if (VanBan.Khop(don.khach, nhap))
                    {
                        donKhop.Add(don);
                    }
                }

                if (donKhop.Count == 0)
                {
                    throw new InvalidOperationException("Không có đơn hoàn tất nào của khách \"" + nhap + "\".");
                }

                // Nhiều khách khác nhau cùng khớp thì không đoán được, bắt người dùng chọn
                List<string> cacKhachKhop = new List<string>();
                foreach ((int ma, string khach) don in donKhop)
                {
                    if (!cacKhachKhop.Contains(don.khach))
                    {
                        cacKhachKhop.Add(don.khach);
                    }
                }
                if (cacKhachKhop.Count > 1)
                {
                    throw new InvalidOperationException("Có nhiều khách khớp \"" + nhap + "\", vui lòng chọn một đơn trong gợi ý hoặc nhập mã đơn.");
                }

                return await TimDonAsync("DH-" + donKhop[0].ma);
            }

            string chuSo = "";
            if (khopMa.Success)
            {
                chuSo = khopMa.Groups[1].Value;
            }
            if (chuSo.Length == 0 || chuSo.Length >= 9)
            {
                throw new InvalidOperationException("Vui lòng nhập mã đơn hợp lệ, ví dụ DH-0001.");
            }

            (DonGocDTO? don, string trangThai) ketQuaTim = await _repo.LayDonAsync(int.Parse(chuSo));
            DonGocDTO? donGoc = ketQuaTim.don;
            if (donGoc == null)
            {
                throw new InvalidOperationException("Không tìm thấy đơn " + nhap + ".");
            }

            // Chỉ đơn đã hoàn tất mới đổi hàng được
            if (ketQuaTim.trangThai != "DaHoanTat")
            {
                throw new InvalidOperationException("Đơn " + donGoc.MaHienThi + " chưa hoàn tất hoặc đã hủy nên không đổi hàng được.");
            }
            return donGoc;
        }

        // Lấy các sản phẩm có thể chọn làm hàng thay thế
        public Task<List<LuaChonDTO>> LaySanPhamDoiAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            return _repo.LaySanPhamDoiAsync();
        }

        // Lấy các biến thể còn tồn của một sản phẩm để chọn làm hàng thay thế
        public Task<List<BienTheDoiDTO>> LayBienTheDoiAsync(int maSanPham)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            return _repo.LayBienTheDoiAsync(maSanPham);
        }

        // Tính chênh lệch để giao diện hiện trước khi xác nhận (> 0 thu thêm, < 0 hoàn lại)
        public static decimal TinhChenhLech(decimal donGiaTra, int soLuong, decimal? giaThayThe)
        {
            if (giaThayThe == null)
            {
                return -donGiaTra * soLuong;
            }
            return (giaThayThe.Value - donGiaTra) * soLuong;
        }

        // Đổi 1 mặt hàng lấy nhiều sản phẩm: tổng giá trị hàng đổi phải >= giá trị hàng cũ
        public Task<KetQuaDoiTraDTO> XacNhanNhieuAsync(int maHoaDon, int maChiTietBan, int soLuongTra, string? lyDo, IReadOnlyList<(int maBienThe, int soLuong)> doi)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DoiTra);
            if (doi == null || doi.Count == 0)
            {
                throw new InvalidOperationException("Vui lòng chọn ít nhất một sản phẩm thay thế.");
            }
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                throw new InvalidOperationException("Vui lòng chọn lý do.");
            }

            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.XacNhanNhieuAsync(maTaiKhoan, maHoaDon, maChiTietBan, soLuongTra, lyDo.Trim(), doi);
        }

        // Đổi 1 mặt hàng lấy 1 sản phẩm thay thế. Cửa hàng không nhận trả hàng hoàn tiền nên bắt buộc có sản phẩm thay thế
        public Task<KetQuaDoiTraDTO> XacNhanAsync(int maHoaDon, int maChiTietBan, int soLuong, string? lyDo, int? maBienTheDoi)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DoiTra);
            if (maBienTheDoi == null)
            {
                throw new InvalidOperationException("Cửa hàng chỉ áp dụng đổi hàng, không nhận trả hàng hoàn tiền. Vui lòng chọn sản phẩm thay thế.");
            }
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                throw new InvalidOperationException("Vui lòng chọn lý do.");
            }

            int maTaiKhoan = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.XacNhanAsync(maTaiKhoan, maHoaDon, maChiTietBan, soLuong, lyDo.Trim(), maBienTheDoi);
        }
    }
}
