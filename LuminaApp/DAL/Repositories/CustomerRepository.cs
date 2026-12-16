using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LuminaApp.DAL.Repositories
{
    public class CustomerRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public CustomerRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Dòng chi tiết bán tạm (dùng nội bộ cho LayLichSuChiTietAsync)
        private class ChiTietTam
        {
            public int MaHoaDon { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGiaBan { get; set; }
            public decimal? ThanhTien { get; set; }
            public string SanPham { get; set; } = "";
            public string Mau { get; set; } = "";
            public string Co { get; set; } = "";
        }

        // Dòng chi tiết tạm (dùng nội bộ cho GetPurchaseHistoryViewAsync)
        private class ChiTietRow
        {
            public int MaHoaDon { get; set; }
            public int SoLuong { get; set; }
            public int MaSanPham { get; set; }
            public int MaMauSac { get; set; }
            public int MaKichCo { get; set; }
        }

        // Chuyển một khách hàng (Entity) sang CustomerDTO
        private CustomerDTO ChuyenSangDTO(TblKhachHang khach)
        {
            CustomerDTO dto = new CustomerDTO();
            dto.MaKhachHang = khach.MaKhachHang;
            dto.TenKhachHang = khach.TenKhachHang;
            dto.SDT = khach.Sdt;
            dto.Email = khach.Email;
            dto.DiaChi = khach.DiaChi;
            dto.TrangThai = khach.TrangThai;
            return dto;
        }

        // 1. Lấy danh sách khách hàng (mã mới nhất đứng trước)
        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                List<TblKhachHang> dsKhach = await context.Set<TblKhachHang>()
                    .OrderByDescending(kh => kh.MaKhachHang)
                    .ToListAsync();

                List<CustomerDTO> ketQua = new List<CustomerDTO>();
                foreach (TblKhachHang khach in dsKhach)
                {
                    ketQua.Add(ChuyenSangDTO(khach));
                }
                return ketQua;
            }
        }

        // 2. Tìm kiếm khách hàng theo mã, tên hoặc số điện thoại
        // tuKhoa: từ khóa tìm kiếm; rỗng thì lấy tất cả
        public async Task<List<CustomerDTO>> SearchAsync(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return await GetAllAsync();
            }
            tuKhoa = tuKhoa.Trim();
            string tuKhoaKhongDauGach = tuKhoa.Replace("-", string.Empty);

            // Lấy các chữ số trong từ khóa để thử tìm theo mã khách hàng
            string digitsOnly = new string(tuKhoa.Where(char.IsDigit).ToArray());
            int maKH;
            bool hasDigits = int.TryParse(digitsOnly, out maKH);

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                IQueryable<TblKhachHang> truyVan = context.Set<TblKhachHang>();

                if (hasDigits)
                {
                    // Có số: khớp đúng mã hoặc khớp tên / SĐT / mã dạng chuỗi
                    truyVan = truyVan.Where(kh => kh.MaKhachHang == maKH ||
                        kh.MaKhachHang.ToString().Contains(tuKhoa) ||
                        kh.TenKhachHang.Contains(tuKhoa) ||
                        (kh.Sdt != null && (kh.Sdt.Contains(tuKhoa) || kh.Sdt.Contains(tuKhoaKhongDauGach))));
                }
                else
                {
                    truyVan = truyVan.Where(kh => kh.MaKhachHang.ToString().Contains(tuKhoa) ||
                        kh.TenKhachHang.Contains(tuKhoa) ||
                        (kh.Sdt != null && (kh.Sdt.Contains(tuKhoa) || kh.Sdt.Contains(tuKhoaKhongDauGach))));
                }

                truyVan = truyVan.OrderByDescending(kh => kh.MaKhachHang);
                List<TblKhachHang> dsKhach = await truyVan.ToListAsync();

                List<CustomerDTO> ketQua = new List<CustomerDTO>();
                foreach (TblKhachHang khach in dsKhach)
                {
                    ketQua.Add(ChuyenSangDTO(khach));
                }
                return ketQua;
            }
        }

        // 3. Kiểm tra trùng số điện thoại
        // sdt: số cần kiểm tra; excludeMaKH: mã khách được bỏ qua (khi cập nhật)
        public async Task<bool> IsPhoneExistsAsync(string sdt, int? excludeMaKH = null)
        {
            if (string.IsNullOrWhiteSpace(sdt))
            {
                return false;
            }

            string normalized = sdt.Trim();

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                IQueryable<TblKhachHang> truyVan = context.Set<TblKhachHang>().Where(kh => kh.Sdt == normalized);
                if (excludeMaKH.HasValue)
                {
                    int maBoQua = excludeMaKH.Value;
                    truyVan = truyVan.Where(kh => kh.MaKhachHang != maBoQua);
                }
                return await truyVan.AnyAsync();
            }
        }

        // Kiểm tra trùng email (bỏ qua khách có mã excludeMaKH nếu có)
        public async Task<bool> IsEmailExistsAsync(string email, int? excludeMaKH = null)
        {
            string emailChuan = "";
            if (email != null)
            {
                emailChuan = email.Trim();
            }
            if (emailChuan.Length == 0)
            {
                return false;
            }

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                IQueryable<TblKhachHang> truyVan = context.Set<TblKhachHang>().Where(kh => kh.Email == emailChuan);
                if (excludeMaKH.HasValue)
                {
                    int maBoQua = excludeMaKH.Value;
                    truyVan = truyVan.Where(kh => kh.MaKhachHang != maBoQua);
                }
                return await truyVan.AnyAsync();
            }
        }

        // 4. Thêm khách hàng mới (chuỗi rỗng lưu thành null; trạng thái mặc định "Hoạt động")
        public async Task AddAsync(CustomerDTO dto)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblKhachHang entity = new TblKhachHang();
                entity.TenKhachHang = dto.TenKhachHang.Trim();

                if (string.IsNullOrWhiteSpace(dto.SDT))
                {
                    entity.Sdt = null;
                }
                else
                {
                    entity.Sdt = dto.SDT.Trim();
                }

                if (string.IsNullOrWhiteSpace(dto.Email))
                {
                    entity.Email = null;
                }
                else
                {
                    entity.Email = dto.Email.Trim();
                }

                if (string.IsNullOrWhiteSpace(dto.DiaChi))
                {
                    entity.DiaChi = null;
                }
                else
                {
                    entity.DiaChi = dto.DiaChi.Trim();
                }

                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                {
                    entity.TrangThai = "Hoạt động";
                }
                else
                {
                    entity.TrangThai = dto.TrangThai.Trim();
                }

                context.Set<TblKhachHang>().Add(entity);
                await context.SaveChangesAsync();
            }
        }

        // Lấy mã khách hàng sẽ được cấp tiếp theo (dựa trên giá trị IDENTITY hiện tại)
        public async Task<int> GetNextMaKhachHangAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                // Lấy tên bảng thực tế được EF Core ánh xạ cho TblKhachHang
                string tableName = "tblKhachHang";
                var entityType = context.Model.FindEntityType(typeof(TblKhachHang));
                if (entityType != null)
                {
                    string? tenBang = entityType.GetTableName();
                    if (tenBang != null)
                    {
                        tableName = tenBang;
                    }
                }

                // Truy vấn trực tiếp giá trị IDENTITY hiện tại của bảng
                var conn = context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                int currentIdentity = 0;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"SELECT CAST(ISNULL(IDENT_CURRENT('{tableName}'), 0) AS INT)";
                    object? result = await cmd.ExecuteScalarAsync();
                    currentIdentity = Convert.ToInt32(result);
                }

                // Bảng chưa có dòng nào và IDENTITY = 1 thì mã tiếp theo là 1
                bool hasAnyRow = await context.Set<TblKhachHang>().AnyAsync();
                if (!hasAnyRow && currentIdentity == 1)
                {
                    return 1;
                }

                return currentIdentity + 1;
            }
        }

        // 5. Cập nhật thông tin khách hàng (ném lỗi nếu không tìm thấy)
        public async Task UpdateAsync(CustomerDTO dto)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblKhachHang? entity = await context.Set<TblKhachHang>().FindAsync(dto.MaKhachHang);

                if (entity == null)
                {
                    throw new InvalidOperationException("Không tìm thấy khách hàng cần cập nhật.");
                }

                entity.TenKhachHang = dto.TenKhachHang.Trim();

                if (string.IsNullOrWhiteSpace(dto.SDT))
                {
                    entity.Sdt = null;
                }
                else
                {
                    entity.Sdt = dto.SDT.Trim();
                }

                if (string.IsNullOrWhiteSpace(dto.Email))
                {
                    entity.Email = null;
                }
                else
                {
                    entity.Email = dto.Email.Trim();
                }

                if (string.IsNullOrWhiteSpace(dto.DiaChi))
                {
                    entity.DiaChi = null;
                }
                else
                {
                    entity.DiaChi = dto.DiaChi.Trim();
                }

                // Chỉ đổi trạng thái khi có giá trị mới
                if (!string.IsNullOrWhiteSpace(dto.TrangThai))
                {
                    entity.TrangThai = dto.TrangThai.Trim();
                }

                await context.SaveChangesAsync();
            }
        }

        // Xóa khách hàng; không cho xóa nếu khách đã có hóa đơn
        public async Task DeleteAsync(int maKhachHang)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblKhachHang? khachHang = await context.Set<TblKhachHang>()
                    .FirstOrDefaultAsync(kh => kh.MaKhachHang == maKhachHang);

                if (khachHang == null)
                {
                    throw new Exception("Không tìm thấy khách hàng cần xóa.");
                }

                bool daCoHoaDon = await context.TblHoaDons.AnyAsync(h => h.MaKhachHang == maKhachHang);
                if (daCoHoaDon)
                {
                    throw new InvalidOperationException("Khách hàng đã phát sinh giao dịch, không được xóa. Hãy chuyển sang trạng thái ngừng.");
                }

                context.Set<TblKhachHang>().Remove(khachHang);
                await context.SaveChangesAsync();
            }
        }

        // Kiểm tra khách hàng đã có hóa đơn (giao dịch) hay chưa
        public async Task<bool> DaCoGiaoDichAsync(int ma)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.TblHoaDons.AnyAsync(h => h.MaKhachHang == ma);
            }
        }

        // Đặt trạng thái cho khách hàng (ném lỗi nếu không tìm thấy)
        public async Task DatTrangThaiAsync(int ma, string trangThai)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblKhachHang? khach = await context.Set<TblKhachHang>().FindAsync(ma);
                if (khach == null)
                {
                    throw new InvalidOperationException("Không tìm thấy khách hàng.");
                }

                khach.TrangThai = trangThai;
                await context.SaveChangesAsync();
            }
        }

        // Lịch sử mua hàng đầy đủ: từng đơn kèm tên sản phẩm, màu/cỡ, số lượng, đơn giá
        // Trả về null nếu không tìm thấy khách hàng
        public async Task<LichSuKhachDTO?> LayLichSuChiTietAsync(int maKhachHang)
        {
            using (AppDbContext db = _contextFactory.CreateDbContext())
            {
                TblKhachHang? khach = await db.TblKhachHangs.AsNoTracking()
                    .FirstOrDefaultAsync(k => k.MaKhachHang == maKhachHang);
                if (khach == null)
                {
                    return null;
                }

                // Các hóa đơn của khách, mới nhất trước
                List<TblHoaDon> dsHoaDon = await db.TblHoaDons.AsNoTracking()
                    .Where(h => h.MaKhachHang == maKhachHang)
                    .OrderByDescending(h => h.NgayLap)
                    .ToListAsync();

                List<int> dsMaHoaDon = new List<int>();
                foreach (TblHoaDon hoaDon in dsHoaDon)
                {
                    dsMaHoaDon.Add(hoaDon.MaHoaDon);
                }

                // Chi tiết bán của tất cả hóa đơn trên
                List<ChiTietTam> dsChiTiet = await db.TblChiTietBans.AsNoTracking()
                    .Where(c => dsMaHoaDon.Contains(c.MaHoaDon))
                    .Select(c => new ChiTietTam
                    {
                        MaHoaDon = c.MaHoaDon,
                        SoLuong = c.SoLuong,
                        DonGiaBan = c.DonGiaBan,
                        ThanhTien = c.ThanhTien,
                        SanPham = c.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham,
                        Mau = c.MaBienTheNavigation.MaMauSacNavigation.TenMauSac,
                        Co = c.MaBienTheNavigation.MaKichCoNavigation.TenKichCo
                    })
                    .ToListAsync();

                int soPhieuDoi = await db.TblPhieuDoiTras
                    .CountAsync(p => dsMaHoaDon.Contains(p.MaHoaDon) && p.TrangThai != "DaHuy");

                // Dựng danh sách đơn kèm các dòng hàng
                List<DonLichSuDTO> dsDon = new List<DonLichSuDTO>();
                foreach (TblHoaDon hoaDon in dsHoaDon)
                {
                    List<DongLichSuDTO> dsDong = new List<DongLichSuDTO>();
                    int tongSoLuong = 0;

                    foreach (ChiTietTam chiTiet in dsChiTiet)
                    {
                        if (chiTiet.MaHoaDon != hoaDon.MaHoaDon)
                        {
                            continue;
                        }

                        DongLichSuDTO dong = new DongLichSuDTO();
                        dong.SanPham = chiTiet.SanPham;
                        dong.MauCo = chiTiet.Mau + " / " + chiTiet.Co;
                        dong.SoLuong = chiTiet.SoLuong;
                        dong.DonGia = chiTiet.DonGiaBan;

                        // Nếu chưa có thành tiền thì tính = số lượng x đơn giá
                        if (chiTiet.ThanhTien.HasValue)
                        {
                            dong.ThanhTien = chiTiet.ThanhTien.Value;
                        }
                        else
                        {
                            dong.ThanhTien = chiTiet.SoLuong * chiTiet.DonGiaBan;
                        }

                        dsDong.Add(dong);
                        tongSoLuong = tongSoLuong + dong.SoLuong;
                    }

                    DonLichSuDTO don = new DonLichSuDTO();
                    don.MaHoaDon = hoaDon.MaHoaDon;
                    don.NgayLap = hoaDon.NgayLap;
                    don.TrangThai = hoaDon.TrangThai;
                    don.GiamGia = hoaDon.GiamGia;
                    don.TongTien = hoaDon.TongTien;
                    if (hoaDon.PhuongThucThanhToan != null)
                    {
                        don.PhuongThuc = hoaDon.PhuongThucThanhToan;
                    }
                    else
                    {
                        don.PhuongThuc = "";
                    }
                    don.SoLuong = tongSoLuong;
                    don.Dong = dsDong;
                    dsDon.Add(don);
                }

                // Thống kê chỉ tính các đơn đã hoàn tất
                int tongDonHoanTat = 0;
                decimal tongChiTieu = 0;
                foreach (DonLichSuDTO don in dsDon)
                {
                    if (don.TrangThai == "DaHoanTat")
                    {
                        tongDonHoanTat = tongDonHoanTat + 1;
                        tongChiTieu = tongChiTieu + don.TongTien;
                    }
                }

                LichSuKhachDTO ketQua = new LichSuKhachDTO();
                ketQua.MaKhachHang = khach.MaKhachHang;
                ketQua.Ten = khach.TenKhachHang;
                ketQua.TrangThai = khach.TrangThai;
                ketQua.Sdt = khach.Sdt;
                ketQua.Email = khach.Email;
                ketQua.DiaChi = khach.DiaChi;
                ketQua.TongDonHoanTat = tongDonHoanTat;
                ketQua.TongChiTieu = tongChiTieu;
                ketQua.SoPhieuDoi = soPhieuDoi;
                ketQua.Don = dsDon;
                return ketQua;
            }
        }

        // Lấy dữ liệu màn hình lịch sử mua hàng của khách (null nếu không có khách)
        public async Task<CustomerPurchaseHistoryViewDTO?> GetPurchaseHistoryViewAsync(int maKhachHang)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblKhachHang? khachHang = await context.Set<TblKhachHang>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(kh => kh.MaKhachHang == maKhachHang);

                if (khachHang == null)
                {
                    return null;
                }

                // Các hóa đơn của khách, mới nhất trước
                List<TblHoaDon> hoaDons = await context.Set<TblHoaDon>()
                    .AsNoTracking()
                    .Where(hd => hd.MaKhachHang == maKhachHang)
                    .OrderByDescending(hd => hd.NgayLap)
                    .ToListAsync();

                List<int> maHoaDonList = new List<int>();
                foreach (TblHoaDon hd in hoaDons)
                {
                    maHoaDonList.Add(hd.MaHoaDon);
                }

                // Chi tiết bán ghép với biến thể để biết sản phẩm / màu / cỡ
                List<ChiTietRow> chiTietRows = await (
                    from ct in context.Set<TblChiTietBan>().AsNoTracking()
                    join bt in context.Set<TblBienThe>().AsNoTracking()
                        on ct.MaBienThe equals bt.MaBienThe
                    where maHoaDonList.Contains(ct.MaHoaDon)
                    select new ChiTietRow
                    {
                        MaHoaDon = ct.MaHoaDon,
                        SoLuong = ct.SoLuong,
                        MaSanPham = bt.MaSanPham,
                        MaMauSac = bt.MaMauSac,
                        MaKichCo = bt.MaKichCo
                    })
                    .ToListAsync();

                // Dựng danh sách đơn hàng hiển thị
                List<CustomerOrderHistoryItemDTO> items = new List<CustomerOrderHistoryItemDTO>();
                foreach (TblHoaDon hd in hoaDons)
                {
                    List<ChiTietRow> ctCuaHoaDon = new List<ChiTietRow>();
                    foreach (ChiTietRow dong in chiTietRows)
                    {
                        if (dong.MaHoaDon == hd.MaHoaDon)
                        {
                            ctCuaHoaDon.Add(dong);
                        }
                    }

                    // Mô tả sản phẩm: dựa vào dòng đầu tiên của hóa đơn
                    string moTaSp;
                    if (ctCuaHoaDon.Count == 0)
                    {
                        if (string.IsNullOrWhiteSpace(hd.GhiChu))
                        {
                            moTaSp = "Không có chi tiết sản phẩm";
                        }
                        else
                        {
                            moTaSp = hd.GhiChu;
                        }
                    }
                    else
                    {
                        ChiTietRow dauTien = ctCuaHoaDon[0];
                        moTaSp = $"SP #{dauTien.MaSanPham} · Màu #{dauTien.MaMauSac} · Cỡ #{dauTien.MaKichCo}";
                        if (ctCuaHoaDon.Count > 1)
                        {
                            moTaSp = moTaSp + $" (+{ctCuaHoaDon.Count - 1} dòng khác)";
                        }
                    }

                    int tongSl = 0;
                    foreach (ChiTietRow dong in ctCuaHoaDon)
                    {
                        tongSl = tongSl + dong.SoLuong;
                    }

                    CustomerOrderHistoryItemDTO item = new CustomerOrderHistoryItemDTO();
                    item.MaHoaDon = hd.MaHoaDon;
                    item.NgayLap = hd.NgayLap;
                    item.MoTaSanPham = moTaSp;
                    item.SoLuong = tongSl;
                    item.TongTien = hd.TongTien;
                    item.TrangThai = hd.TrangThai;
                    items.Add(item);
                }

                // Đếm số hóa đơn liên quan đổi/trả và cộng tổng chi tiêu
                int soLanDoiTra = 0;
                decimal tongChiTieu = 0;
                foreach (TblHoaDon hd in hoaDons)
                {
                    bool laDoiTra = false;
                    if (!string.IsNullOrWhiteSpace(hd.LoaiHoaDon))
                    {
                        if (hd.LoaiHoaDon.Contains("Đổi", StringComparison.OrdinalIgnoreCase))
                        {
                            laDoiTra = true;
                        }
                        if (hd.LoaiHoaDon.Contains("Trả", StringComparison.OrdinalIgnoreCase))
                        {
                            laDoiTra = true;
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(hd.TrangThai))
                    {
                        if (hd.TrangThai.Contains("Đổi", StringComparison.OrdinalIgnoreCase))
                        {
                            laDoiTra = true;
                        }
                    }

                    if (laDoiTra)
                    {
                        soLanDoiTra = soLanDoiTra + 1;
                    }
                    tongChiTieu = tongChiTieu + hd.TongTien;
                }

                CustomerPurchaseHistoryViewDTO ketQua = new CustomerPurchaseHistoryViewDTO();
                ketQua.MaKhachHang = khachHang.MaKhachHang;
                ketQua.TenKhachHang = khachHang.TenKhachHang;
                ketQua.TrangThaiKhachHang = khachHang.TrangThai;
                ketQua.SDT = khachHang.Sdt;
                ketQua.Email = khachHang.Email;
                ketQua.DiaChi = khachHang.DiaChi;
                ketQua.TongDon = hoaDons.Count;
                ketQua.TongChiTieu = tongChiTieu;
                ketQua.SoLanDoiTra = soLanDoiTra;
                ketQua.DonHangs = items;
                return ketQua;
            }
        }
    }
}
