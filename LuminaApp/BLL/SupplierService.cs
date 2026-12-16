using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using LuminaApp.DAL.Entities;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class SupplierService
    {
        private readonly SupplierRepository _supplierRepository;

        public SupplierService(SupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        // Lấy mã sẽ được cấp cho nhà cung cấp tiếp theo
        public Task<int> LayMaTiepTheoAsync()
        {
            return _supplierRepository.LayMaTiepTheoAsync();
        }

        // Chuyển Entity sang DTO (giá trị null được đổi thành chuỗi rỗng)
        private SupplierDTO ChuyenSangDTO(TblNhaCungCap ncc)
        {
            SupplierDTO dto = new SupplierDTO();

            dto.MaNhaCungCap = ncc.MaNhaCungCap;
            dto.TenNhaCungCap = ncc.TenNhaCungCap;

            if (ncc.Sdt != null)
            {
                dto.Sdt = ncc.Sdt;
            }
            else
            {
                dto.Sdt = "";
            }

            if (ncc.DiaChi != null)
            {
                dto.DiaChi = ncc.DiaChi;
            }
            else
            {
                dto.DiaChi = "";
            }

            if (ncc.Email != null)
            {
                dto.Email = ncc.Email;
            }
            else
            {
                dto.Email = "";
            }

            dto.TrangThai = ncc.TrangThai;

            return dto;
        }

        // Chuyển DTO sang Entity
        private TblNhaCungCap ChuyenSangEntity(SupplierDTO ncc)
        {
            TblNhaCungCap entity = new TblNhaCungCap();
            entity.MaNhaCungCap = ncc.MaNhaCungCap;
            entity.TenNhaCungCap = ncc.TenNhaCungCap;
            entity.Sdt = ncc.Sdt;
            entity.DiaChi = ncc.DiaChi;
            entity.Email = ncc.Email;
            entity.TrangThai = ncc.TrangThai;
            return entity;
        }

        // 1. Lấy danh sách nhà cung cấp (cần quyền xem mục Nhà cung cấp)
        public async Task<List<SupplierDTO>> GetAllAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhaCungCap);
            List<TblNhaCungCap> danhSach = await _supplierRepository.GetAllAsync();

            List<SupplierDTO> ketQua = new List<SupplierDTO>();

            foreach (TblNhaCungCap ncc in danhSach)
            {
                ketQua.Add(ChuyenSangDTO(ncc));
            }

            return ketQua;
        }

        // 2. Tìm kiếm nhà cung cấp theo từ khóa (mã, tên, số điện thoại)
        public async Task<List<SupplierDTO>> SearchAsync(string tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhaCungCap);
            List<TblNhaCungCap> danhSach = await _supplierRepository.SearchAsync(tuKhoa);

            // Bổ sung kết quả khớp không phân biệt dấu / hoa thường
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                List<TblNhaCungCap> tatCa = await _supplierRepository.GetAllAsync();
                List<TblNhaCungCap> danhSachMoi = new List<TblNhaCungCap>(danhSach);

                foreach (TblNhaCungCap ncc in tatCa)
                {
                    bool khop = VanBan.Khop(ncc.TenNhaCungCap, tuKhoa) || VanBan.Khop(ncc.Sdt, tuKhoa);
                    if (!khop)
                    {
                        continue;
                    }

                    // Bỏ qua nhà cung cấp đã có trong kết quả tìm từ CSDL
                    bool daCo = false;
                    foreach (TblNhaCungCap daTim in danhSach)
                    {
                        if (daTim.MaNhaCungCap == ncc.MaNhaCungCap)
                        {
                            daCo = true;
                            break;
                        }
                    }

                    if (!daCo)
                    {
                        danhSachMoi.Add(ncc);
                    }
                }

                danhSach = danhSachMoi;
            }

            List<SupplierDTO> ketQua = new List<SupplierDTO>();

            foreach (TblNhaCungCap ncc in danhSach)
            {
                ketQua.Add(ChuyenSangDTO(ncc));
            }

            return ketQua;
        }

        // Kiểm tra và chuẩn hóa dữ liệu nhà cung cấp; ném InvalidOperationException nếu không hợp lệ
        // boQua: mã nhà cung cấp được bỏ qua khi kiểm tra trùng SĐT (null khi thêm mới)
        private async Task KiemTraAsync(SupplierDTO ncc, int? boQua)
        {
            // Chuẩn hóa các trường (bỏ khoảng trắng thừa, null thành rỗng)
            string ten = "";
            if (ncc.TenNhaCungCap != null)
            {
                ten = ncc.TenNhaCungCap;
            }
            ncc.TenNhaCungCap = ten.Trim();

            if (ncc.TenNhaCungCap.Length == 0)
            {
                throw new InvalidOperationException("Vui lòng nhập tên nhà cung cấp.");
            }
            if (ncc.TenNhaCungCap.Length > 150)
            {
                throw new InvalidOperationException("Tên nhà cung cấp tối đa 150 ký tự.");
            }

            string sdt = "";
            if (ncc.Sdt != null)
            {
                sdt = ncc.Sdt;
            }
            ncc.Sdt = sdt.Replace(" ", "").Trim();

            string email = "";
            if (ncc.Email != null)
            {
                email = ncc.Email;
            }
            ncc.Email = email.Trim();

            string diaChi = "";
            if (ncc.DiaChi != null)
            {
                diaChi = ncc.DiaChi;
            }
            ncc.DiaChi = diaChi.Trim();

            if (ncc.DiaChi.Length > 255)
            {
                throw new InvalidOperationException("Địa chỉ tối đa 255 ký tự.");
            }

            // Email không bắt buộc, nhưng nếu nhập thì phải đúng định dạng
            if (ncc.Email.Length > 0)
            {
                bool emailQuaDai = ncc.Email.Length > 100;
                bool emailSaiDinhDang = !Regex.IsMatch(ncc.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (emailQuaDai || emailSaiDinhDang)
                {
                    throw new InvalidOperationException("Email không hợp lệ.");
                }
            }

            // Số điện thoại không bắt buộc, nhưng nếu nhập thì phải đúng định dạng và không trùng
            if (ncc.Sdt.Length > 0)
            {
                if (!Regex.IsMatch(ncc.Sdt, @"^0\d{9,10}$"))
                {
                    throw new InvalidOperationException("Số điện thoại không hợp lệ (10-11 số, bắt đầu bằng 0).");
                }

                List<TblNhaCungCap> danhSach = await _supplierRepository.GetAllAsync();
                foreach (TblNhaCungCap daCo in danhSach)
                {
                    bool trungSdt = daCo.Sdt == ncc.Sdt;
                    bool laChinhNo = boQua.HasValue && daCo.MaNhaCungCap == boQua.Value;
                    if (trungSdt && !laChinhNo)
                    {
                        throw new InvalidOperationException("Số điện thoại đã tồn tại ở nhà cung cấp khác.");
                    }
                }
            }
        }

        // 3. Thêm nhà cung cấp (cần quyền ghi); trạng thái mặc định "Đang hoạt động"
        public async Task AddAsync(SupplierDTO ncc)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await KiemTraAsync(ncc, null);
            ncc.TrangThai = "Đang hoạt động";

            TblNhaCungCap nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.AddAsync(nhaCungCap);
        }

        // 4. Cập nhật nhà cung cấp (cần quyền ghi)
        public async Task UpdateAsync(SupplierDTO ncc)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await KiemTraAsync(ncc, ncc.MaNhaCungCap);
            TblNhaCungCap nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.UpdateAsync(nhaCungCap);
        }

        // 5. Ngừng hoạt động nhà cung cấp theo mã (cần quyền ghi)
        public async Task NgungHoatDongAsync(int maNCC)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await _supplierRepository.NgungHoatDongAsync(maNCC);
        }
    }
}
