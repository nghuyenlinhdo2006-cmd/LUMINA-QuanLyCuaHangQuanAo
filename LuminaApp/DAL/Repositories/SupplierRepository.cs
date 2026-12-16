using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LuminaApp.DAL;
using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class SupplierRepository
    {
        // Sử dụng DbContextFactory để tạo DbContext riêng cho mỗi thao tác
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public SupplierRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // 1. Lấy danh sách nhà cung cấp
        public async Task<List<TblNhaCungCap>> GetAllAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                List<TblNhaCungCap> danhSach = await context.Set<TblNhaCungCap>().ToListAsync();
                return danhSach;
            }
        }

        // Mã sẽ được cấp cho nhà cung cấp tiếp theo (cột IDENTITY không dùng lại mã đã xóa/bỏ qua)
        public async Task<int> LayMaTiepTheoAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var ketNoi = context.Database.GetDbConnection();
                await ketNoi.OpenAsync();
                try
                {
                    using (var lenh = ketNoi.CreateCommand())
                    {
                        lenh.CommandText = "SELECT CAST(IDENT_CURRENT('dbo.tblNhaCungCap') + IDENT_INCR('dbo.tblNhaCungCap') AS int)";
                        object? ketQua = await lenh.ExecuteScalarAsync();
                        return Convert.ToInt32(ketQua);
                    }
                }
                finally
                {
                    await ketNoi.CloseAsync();
                }
            }
        }

        // 2. Tìm kiếm nhà cung cấp theo mã (nếu từ khóa là số), tên hoặc số điện thoại
        // tuKhoa: từ khóa tìm kiếm; rỗng thì lấy tất cả
        public async Task<List<TblNhaCungCap>> SearchAsync(string tuKhoa)
        {
            // Nếu không nhập từ khóa thì lấy tất cả
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return await GetAllAsync();
            }

            tuKhoa = tuKhoa.Trim();

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                IQueryable<TblNhaCungCap> truyVan = context.Set<TblNhaCungCap>();

                int maNCC;
                if (int.TryParse(tuKhoa, out maNCC))
                {
                    // Từ khóa là số: tìm theo mã, tên hoặc số điện thoại
                    truyVan = truyVan.Where(ncc => ncc.MaNhaCungCap == maNCC ||
                        ncc.TenNhaCungCap.Contains(tuKhoa) ||
                        (ncc.Sdt != null && ncc.Sdt.Contains(tuKhoa)));
                }
                else
                {
                    // Không phải số: tìm theo tên hoặc số điện thoại
                    truyVan = truyVan.Where(ncc => ncc.TenNhaCungCap.Contains(tuKhoa) ||
                        (ncc.Sdt != null && ncc.Sdt.Contains(tuKhoa)));
                }

                List<TblNhaCungCap> danhSach = await truyVan.ToListAsync();
                return danhSach;
            }
        }

        // 3. Thêm nhà cung cấp
        public async Task AddAsync(TblNhaCungCap nhaCungCap)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                context.Set<TblNhaCungCap>().Add(nhaCungCap);
                await context.SaveChangesAsync();
            }
        }

        // 4. Cập nhật thông tin nhà cung cấp
        public async Task UpdateAsync(TblNhaCungCap nhaCungCap)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                context.Set<TblNhaCungCap>().Update(nhaCungCap);
                await context.SaveChangesAsync();
            }
        }

        // 5. Ngừng hoạt động nhà cung cấp (không làm gì nếu không tìm thấy mã)
        public async Task NgungHoatDongAsync(int maNCC)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                TblNhaCungCap? nhaCungCap = await context.Set<TblNhaCungCap>().FindAsync(maNCC);

                if (nhaCungCap != null)
                {
                    nhaCungCap.TrangThai = "Ngừng hoạt động";
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
