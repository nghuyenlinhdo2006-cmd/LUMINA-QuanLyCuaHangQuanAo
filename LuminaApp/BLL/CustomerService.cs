using LuminaApp.DAL.Entities;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LuminaApp.BLL
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository;

        public CustomerService(CustomerRepository repository)
        {
            _repository = repository;
        }

        // Lấy toàn bộ khách hàng (cần quyền xem mục Khách hàng)
        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            return await _repository.GetAllAsync();
        }

        // Tìm khách hàng theo từ khóa (mã, tên, số điện thoại)
        // keyword: từ khóa; rỗng thì trả về tất cả
        public async Task<List<CustomerDTO>> SearchAsync(string keyword)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            List<CustomerDTO> theoDb = await _repository.SearchAsync(keyword);
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return theoDb;
            }

            // Bổ sung kết quả khớp không phân biệt dấu / hoa thường (vd "nguyen" khớp "Nguyễn")
            List<CustomerDTO> tatCa = await _repository.GetAllAsync();
            List<CustomerDTO> ketQua = new List<CustomerDTO>(theoDb);

            foreach (CustomerDTO khach in tatCa)
            {
                bool khop = VanBan.Khop(khach.TenKhachHang, keyword) || VanBan.Khop(khach.SDT, keyword);
                if (!khop)
                {
                    continue;
                }

                // Bỏ qua khách đã có trong kết quả tìm từ CSDL
                bool daCo = false;
                foreach (CustomerDTO daTim in theoDb)
                {
                    if (daTim.MaKhachHang == khach.MaKhachHang)
                    {
                        daCo = true;
                        break;
                    }
                }

                if (!daCo)
                {
                    ketQua.Add(khach);
                }
            }

            // Sắp xếp mã giảm dần
            ketQua = ketQua.OrderByDescending(khach => khach.MaKhachHang).ToList();
            return ketQua;
        }

        // Thêm khách hàng mới (cần quyền ghi); ném ArgumentException nếu dữ liệu không hợp lệ
        public async Task AddAsync(CustomerDTO customer)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            string error = await ValidateAsync(customer, isUpdate: false);
            if (!string.IsNullOrEmpty(error))
            {
                throw new ArgumentException(error);
            }

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
            {
                customer.TrangThai = "Hoạt động";
            }

            await _repository.AddAsync(customer);
        }

        // Cập nhật khách hàng (cần quyền ghi); ném ArgumentException nếu dữ liệu không hợp lệ
        public async Task UpdateAsync(CustomerDTO customer)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            string error = await ValidateAsync(customer, isUpdate: true);
            if (!string.IsNullOrEmpty(error))
            {
                throw new ArgumentException(error);
            }

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
            {
                customer.TrangThai = "Hoạt động";
            }

            await _repository.UpdateAsync(customer);
        }

        // Xóa khách hàng theo mã (cần quyền ghi)
        public async Task DeleteAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            if (maKhachHang <= 0)
            {
                throw new ArgumentException("Khách hàng không hợp lệ!");
            }

            await _repository.DeleteAsync(maKhachHang);
        }

        // Chưa có giao dịch -> xóa hẳn; đã có -> chuyển Ngừng hoạt động (giữ lịch sử). Trả về true nếu xóa thật.
        public async Task<bool> XoaHoacNgungAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            if (maKhachHang <= 0)
            {
                throw new ArgumentException("Khách hàng không hợp lệ!");
            }

            bool daCoGiaoDich = await _repository.DaCoGiaoDichAsync(maKhachHang);
            if (daCoGiaoDich)
            {
                await _repository.DatTrangThaiAsync(maKhachHang, "Ngừng hoạt động");
                return false;
            }

            await _repository.DeleteAsync(maKhachHang);
            return true;
        }

        // Kiểm tra dữ liệu khách hàng; trả về thông báo lỗi, hoặc chuỗi rỗng nếu hợp lệ
        // isUpdate: true khi đang cập nhật (bỏ qua chính khách này lúc kiểm tra trùng)
        private async Task<string> ValidateAsync(CustomerDTO customer, bool isUpdate)
        {
            if (isUpdate && customer.MaKhachHang <= 0)
            {
                return "Vui lòng chọn khách hàng cần cập nhật!";
            }

            if (string.IsNullOrWhiteSpace(customer.TenKhachHang))
            {
                return "Vui lòng nhập tên khách hàng!";
            }

            // Kiểm tra độ dài các trường
            if (customer.TenKhachHang.Trim().Length > 100)
            {
                return "Tên khách hàng tối đa 100 ký tự!";
            }

            string diaChi = "";
            if (customer.DiaChi != null)
            {
                diaChi = customer.DiaChi;
            }
            if (diaChi.Trim().Length > 255)
            {
                return "Địa chỉ tối đa 255 ký tự!";
            }

            string emailNhap = "";
            if (customer.Email != null)
            {
                emailNhap = customer.Email;
            }
            if (emailNhap.Trim().Length > 100)
            {
                return "Email tối đa 100 ký tự!";
            }

            // Chuẩn hóa số điện thoại: bỏ khoảng trắng
            if (!string.IsNullOrWhiteSpace(customer.SDT))
            {
                customer.SDT = customer.SDT.Replace(" ", "").Trim();
            }

            if (string.IsNullOrWhiteSpace(customer.SDT))
            {
                return "Vui lòng nhập số điện thoại khách hàng!";
            }

            // Kiểm tra định dạng và trùng số điện thoại
            string cleanPhone = customer.SDT.Replace(" ", "").Trim();
            if (!Regex.IsMatch(cleanPhone, @"^0\d{9,10}$"))
            {
                return "Số điện thoại không hợp lệ (cần bắt đầu bằng 0 và có 10–11 chữ số)!";
            }

            int? maBoQua = null;
            if (isUpdate)
            {
                maBoQua = customer.MaKhachHang;
            }

            bool trungSdt = await _repository.IsPhoneExistsAsync(customer.SDT, maBoQua);
            if (trungSdt)
            {
                return "Số điện thoại này đã tồn tại ở khách hàng khác!";
            }

            // Email không bắt buộc, nhưng nếu nhập thì phải đúng định dạng và không trùng
            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string email = customer.Email.Trim();
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    return "Email không đúng định dạng!";
                }

                bool trungEmail = await _repository.IsEmailExistsAsync(email, maBoQua);
                if (trungEmail)
                {
                    return "Email này đã tồn tại ở khách hàng khác!";
                }
            }

            return string.Empty;
        }

        // Lấy lịch sử mua hàng chi tiết của khách (cần quyền xem)
        public Task<LichSuKhachDTO?> LayLichSuChiTietAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            return _repository.LayLichSuChiTietAsync(maKhachHang);
        }

        // Lấy dữ liệu lịch sử mua hàng để hiển thị; mã không hợp lệ thì trả về null
        public async Task<CustomerPurchaseHistoryViewDTO?> GetPurchaseHistoryViewAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            if (maKhachHang <= 0)
            {
                return null;
            }

            return await _repository.GetPurchaseHistoryViewAsync(maKhachHang);
        }

        // Lấy mã khách hàng sẽ được cấp tiếp theo
        public async Task<int> GetNextMaKhachHangAsync()
        {
            return await _repository.GetNextMaKhachHangAsync();
        }
    }
}
