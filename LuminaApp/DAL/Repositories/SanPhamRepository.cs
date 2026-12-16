using System;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class SanPhamRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public SanPhamRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tìm sản phẩm để quản lý (tối đa 1000 dòng, sắp theo mã).
        // tuKhoa: tên hoặc mã sản phẩm (không phân biệt dấu); maThuongHieu: lọc theo thương hiệu (null = tất cả)
        // dangBan: null = tất cả, true = đang bán, false = ngừng bán
        public async Task<List<SanPhamQLDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, bool? dangBan)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblSanPham> truyVan = db.TblSanPhams.AsQueryable();

                string tuKhoaDaCat = (tuKhoa ?? "").Trim();
                if (tuKhoaDaCat.Length > 0)
                {
                    // Lấy phần số trong từ khóa để so với mã sản phẩm (SP-014 / 14)
                    string chuSo = "";
                    foreach (char kyTu in tuKhoaDaCat)
                    {
                        if (char.IsDigit(kyTu))
                        {
                            chuSo = chuSo + kyTu;
                        }
                    }

                    int maSanPham = -1;
                    if (chuSo.Length > 0 && chuSo.Length < 9)
                    {
                        maSanPham = int.Parse(chuSo);
                    }

                    // Tìm theo tên không phân biệt dấu: lọc trong bộ nhớ rồi lấy danh sách mã
                    var tatCaSanPham = await db.TblSanPhams.Select(sanPham => new { sanPham.MaSanPham, sanPham.TenSanPham }).ToListAsync();
                    List<int> danhSachMaKhop = new List<int>();
                    foreach (var sanPham in tatCaSanPham)
                    {
                        if (VanBan.Khop(sanPham.TenSanPham, tuKhoaDaCat))
                        {
                            danhSachMaKhop.Add(sanPham.MaSanPham);
                        }
                    }

                    truyVan = truyVan.Where(sanPham => danhSachMaKhop.Contains(sanPham.MaSanPham) || sanPham.MaSanPham == maSanPham);
                }

                if (maThuongHieu != null)
                {
                    truyVan = truyVan.Where(sanPham => sanPham.MaThuongHieu == maThuongHieu);
                }

                // Trạng thái bắt đầu bằng "Ng" nghĩa là ngừng bán
                if (dangBan == true)
                {
                    truyVan = truyVan.Where(sanPham => !sanPham.TrangThai.StartsWith("Ng"));
                }
                if (dangBan == false)
                {
                    truyVan = truyVan.Where(sanPham => sanPham.TrangThai.StartsWith("Ng"));
                }

                // Dựng DTO ngay trên SQL (giá thấp nhất và số biến thể được tính bằng SQL)
                IQueryable<SanPhamQLDTO> truyVanDto = truyVan
                    .OrderBy(sanPham => sanPham.MaSanPham)
                    .Take(1000)
                    .Select(sanPham => new SanPhamQLDTO
                    {
                        MaSanPham = sanPham.MaSanPham,
                        TenSanPham = sanPham.TenSanPham,
                        MaThuongHieu = sanPham.MaThuongHieu,
                        TenThuongHieu = sanPham.MaThuongHieuNavigation.TenThuongHieu,
                        GiaBan = sanPham.TblBienThes.Min(bienThe => (decimal?)bienThe.GiaBan),
                        DangBan = !sanPham.TrangThai.StartsWith("Ng"),
                        SoBienThe = sanPham.TblBienThes.Count()
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy danh sách thương hiệu (chiHoatDong = true: bỏ thương hiệu ngừng hoạt động)
        public async Task<List<LuaChonDTO>> LayThuongHieuAsync(bool chiHoatDong)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblThuongHieu> truyVan = db.TblThuongHieus.AsQueryable();
                if (chiHoatDong)
                {
                    truyVan = truyVan.Where(thuongHieu => !thuongHieu.TrangThai.StartsWith("Ng"));
                }

                IQueryable<LuaChonDTO> truyVanDto = truyVan
                    .OrderBy(thuongHieu => thuongHieu.TenThuongHieu)
                    .Select(thuongHieu => new LuaChonDTO { Ma = thuongHieu.MaThuongHieu, Ten = thuongHieu.TenThuongHieu });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy danh sách màu sắc còn hoạt động
        public async Task<List<LuaChonDTO>> LayMauAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<LuaChonDTO> truyVanDto = db.TblMauSacs
                    .Where(mau => !mau.TrangThai.StartsWith("Ng"))
                    .OrderBy(mau => mau.TenMauSac)
                    .Select(mau => new LuaChonDTO { Ma = mau.MaMauSac, Ten = mau.TenMauSac });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy danh sách kích cỡ còn hoạt động
        public async Task<List<LuaChonDTO>> LayCoAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<LuaChonDTO> truyVanDto = db.TblKichCos
                    .Where(kichCo => !kichCo.TrangThai.StartsWith("Ng"))
                    .OrderBy(kichCo => kichCo.MaKichCo)
                    .Select(kichCo => new LuaChonDTO { Ma = kichCo.MaKichCo, Ten = kichCo.TenKichCo });

                return await truyVanDto.ToListAsync();
            }
        }

        // Lấy các biến thể (màu - cỡ) của một sản phẩm, sắp theo màu rồi cỡ
        public async Task<List<BienTheQLDTO>> LayBienTheAsync(int maSanPham)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<BienTheQLDTO> truyVanDto = db.TblBienThes
                    .Where(bienThe => bienThe.MaSanPham == maSanPham)
                    .OrderBy(bienThe => bienThe.MaMauSac)
                    .ThenBy(bienThe => bienThe.MaKichCo)
                    .Select(bienThe => new BienTheQLDTO
                    {
                        MaBienThe = bienThe.MaBienThe,
                        MauSac = bienThe.MaMauSacNavigation.TenMauSac,
                        KichCo = bienThe.MaKichCoNavigation.TenKichCo,
                        SoLuongTon = bienThe.SoLuongTon,
                        MaMauSac = bienThe.MaMauSac,
                        MaKichCo = bienThe.MaKichCo,
                        GiaBan = bienThe.GiaBan,
                        GiaNhap = bienThe.GiaNhap
                    });

                return await truyVanDto.ToListAsync();
            }
        }

        // Thêm sản phẩm mới (trạng thái HoatDong). Trả về mã sản phẩm vừa tạo
        public async Task<int> ThemAsync(string ten, int maThuongHieu)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblSanPham sanPham = new TblSanPham { TenSanPham = ten, MaThuongHieu = maThuongHieu, TrangThai = "HoatDong" };
                db.TblSanPhams.Add(sanPham);
                await db.SaveChangesAsync();
                return sanPham.MaSanPham;
            }
        }

        // Sửa tên + thương hiệu của sản phẩm.
        // gia khác null: áp giá bán mới cho mọi biến thể (giá bán không được thấp hơn giá nhập)
        public async Task SuaAsync(int ma, string ten, int maThuongHieu, decimal? gia)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblSanPham? sanPham = await db.TblSanPhams.FindAsync(ma);
                if (sanPham == null)
                {
                    throw new InvalidOperationException("Không tìm thấy sản phẩm.");
                }

                sanPham.TenSanPham = ten;
                sanPham.MaThuongHieu = maThuongHieu;

                if (gia != null)
                {
                    List<TblBienThe> cacBienThe = await db.TblBienThes.Where(bienThe => bienThe.MaSanPham == ma).ToListAsync();

                    // Quy tắc: giá bán mới không được thấp hơn giá nhập của bất kỳ biến thể nào
                    bool coGiaNhapCaoHon = false;
                    decimal giaNhapCaoNhat = decimal.MinValue;
                    foreach (TblBienThe bienThe in cacBienThe)
                    {
                        if (bienThe.GiaNhap > gia.Value)
                        {
                            coGiaNhapCaoHon = true;
                        }
                        if (bienThe.GiaNhap > giaNhapCaoNhat)
                        {
                            giaNhapCaoNhat = bienThe.GiaNhap;
                        }
                    }
                    if (coGiaNhapCaoHon)
                    {
                        throw new InvalidOperationException("Giá bán không được thấp hơn giá nhập của biến thể (giá nhập cao nhất: " + giaNhapCaoNhat.ToString("N0") + " ₫).");
                    }

                    foreach (TblBienThe bienThe in cacBienThe)
                    {
                        bienThe.GiaBan = gia.Value;
                    }
                }

                await db.SaveChangesAsync();
            }
        }

        // Lấy mã sản phẩm sẽ được cấp tiếp theo (dựa vào IDENTITY của bảng)
        public async Task<int> LayMaTiepTheoAsync()
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                System.Data.Common.DbConnection ketNoi = db.Database.GetDbConnection();
                await ketNoi.OpenAsync();
                try
                {
                    using (System.Data.Common.DbCommand lenh = ketNoi.CreateCommand())
                    {
                        lenh.CommandText = "SELECT CAST(IDENT_CURRENT('dbo.tblSanPham') + IDENT_INCR('dbo.tblSanPham') AS int)";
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

        // Đổi trạng thái sản phẩm: dangBan = true -> HoatDong, false -> NgungHoatDong
        public async Task DoiTrangThaiAsync(int ma, bool dangBan)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblSanPham? sanPham = await db.TblSanPhams.FindAsync(ma);
                if (sanPham == null)
                {
                    throw new InvalidOperationException("Không tìm thấy sản phẩm.");
                }

                if (dangBan)
                {
                    sanPham.TrangThai = "HoatDong";
                }
                else
                {
                    sanPham.TrangThai = "NgungHoatDong";
                }
                await db.SaveChangesAsync();
            }
        }

        // Xóa hẳn sản phẩm + biến thể; chặn nếu đã phát sinh giao dịch (bán, đổi trả, nhập kho)
        public async Task XoaAsync(int ma)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblSanPham? sanPham = await db.TblSanPhams
                    .Include(sp => sp.TblBienThes)
                    .FirstOrDefaultAsync(sp => sp.MaSanPham == ma);
                if (sanPham == null)
                {
                    throw new InvalidOperationException("Không tìm thấy sản phẩm.");
                }

                List<int> danhSachMaBienThe = new List<int>();
                foreach (TblBienThe bienThe in sanPham.TblBienThes)
                {
                    danhSachMaBienThe.Add(bienThe.MaBienThe);
                }

                // Kiểm tra lần lượt: đã bán, đã nhập kho, đã đổi trả
                bool coGiaoDich = await db.TblChiTietBans.AnyAsync(chiTiet => danhSachMaBienThe.Contains(chiTiet.MaBienThe));
                if (!coGiaoDich)
                {
                    coGiaoDich = await db.TblChiTietPhieuNhaps.AnyAsync(chiTiet => danhSachMaBienThe.Contains(chiTiet.MaBienThe));
                }
                if (!coGiaoDich)
                {
                    coGiaoDich = await db.TblChiTietDoiTras.AnyAsync(chiTiet => danhSachMaBienThe.Contains(chiTiet.MaBienTheTra)
                        || (chiTiet.MaBienTheDoi != null && danhSachMaBienThe.Contains(chiTiet.MaBienTheDoi.Value)));
                }

                if (coGiaoDich)
                {
                    throw new InvalidOperationException("Sản phẩm \"" + sanPham.TenSanPham + "\" đã có giao dịch (bán/nhập/đổi trả) nên không thể xóa. Hãy dùng Ngừng bán.");
                }

                db.TblBienThes.RemoveRange(sanPham.TblBienThes);
                db.TblSanPhams.Remove(sanPham);
                await db.SaveChangesAsync();
            }
        }

        // Tạo hàng loạt các biến thể (cặp màu, cỡ) đã chọn trong 1 transaction; cặp đã có thì bỏ qua.
        // Trả về (số biến thể đã thêm, số cặp bị bỏ qua)
        public async Task<(int them, int boQua)> ThemNhieuBienTheAsync(int maSanPham, IReadOnlyList<(int maMau, int maCo)> cacCap, decimal giaBan, decimal giaNhap)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                int them = 0;
                int boQua = 0;

                // Transaction chạy trong execution strategy để tự thử lại khi lỗi kết nối tạm thời
                await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
                {
                    db.ChangeTracker.Clear();
                    them = 0;
                    boQua = 0;
                    using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich = await db.Database.BeginTransactionAsync())
                    {
                        List<TblBienThe> bienTheDaCo = await db.TblBienThes
                            .AsNoTracking()
                            .Where(bienThe => bienThe.MaSanPham == maSanPham)
                            .ToListAsync();

                        foreach ((int maMau, int maCo) cap in cacCap.Distinct())
                        {
                            // Cặp màu - cỡ đã có thì bỏ qua
                            bool daTonTai = false;
                            foreach (TblBienThe bienThe in bienTheDaCo)
                            {
                                if (bienThe.MaMauSac == cap.maMau && bienThe.MaKichCo == cap.maCo)
                                {
                                    daTonTai = true;
                                }
                            }

                            if (daTonTai)
                            {
                                boQua++;
                                continue;
                            }

                            TblBienThe bienTheMoi = new TblBienThe
                            {
                                MaSanPham = maSanPham,
                                MaMauSac = cap.maMau,
                                MaKichCo = cap.maCo,
                                GiaBan = giaBan,
                                GiaNhap = giaNhap,
                                SoLuongTon = 0,
                                TrangThai = "HoatDong"
                            };
                            db.TblBienThes.Add(bienTheMoi);
                            them++;
                        }

                        await db.SaveChangesAsync();
                        await giaoDich.CommitAsync();
                    }
                });

                return (them, boQua);
            }
        }

        // Sửa giá bán + giá nhập của một biến thể (không đụng tồn kho)
        public async Task SuaGiaBienTheAsync(int maBienThe, decimal giaBan, decimal giaNhap)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                TblBienThe? bienThe = await db.TblBienThes.FindAsync(maBienThe);
                if (bienThe == null)
                {
                    throw new InvalidOperationException("Không tìm thấy biến thể.");
                }

                bienThe.GiaBan = giaBan;
                bienThe.GiaNhap = giaNhap;
                await db.SaveChangesAsync();
            }
        }

        // Thêm một biến thể (màu - cỡ) cho sản phẩm; không cho trùng cặp màu/cỡ
        public async Task ThemBienTheAsync(int maSanPham, int maMau, int maCo, decimal giaBan, decimal giaNhap)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                bool daCo = await db.TblBienThes.AnyAsync(bienThe => bienThe.MaSanPham == maSanPham && bienThe.MaMauSac == maMau && bienThe.MaKichCo == maCo);
                if (daCo)
                {
                    throw new InvalidOperationException("Biến thể màu/cỡ này đã có.");
                }

                TblBienThe bienTheMoi = new TblBienThe
                {
                    MaSanPham = maSanPham,
                    MaMauSac = maMau,
                    MaKichCo = maCo,
                    GiaBan = giaBan,
                    GiaNhap = giaNhap,
                    SoLuongTon = 0,
                    TrangThai = "HoatDong"
                };
                db.TblBienThes.Add(bienTheMoi);
                await db.SaveChangesAsync();
            }
        }
    }
}
