using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // DÙNG CHUNG (Ngọ, Vân, Duyên): ghi lịch sử kho trong CÙNG transaction với việc cập nhật SoLuongTon.
    //   await LichSuKhoRepository.GhiAsync(db, maBienThe, maTaiKhoan, "BanHang", -2, 0, maHoaDon, "ghi chú");  // trong transaction
    // GhiAsync khóa dòng, kiểm tra không âm, cập nhật SoLuongTon và ghi lịch sử; người gọi không tự cộng/trừ tồn.
    // Loại hợp lệ: NhapHang, BanHang, TraHang, DoiHang, HuyDon, DieuChinh.
    public class LichSuKhoRepository
    {
        public static readonly string[] LoaiHopLe = { "NhapHang", "BanHang", "TraHang", "DoiHang", "HuyDon", "DieuChinh" };

        private readonly DbContextOptions<AppDbContext> _options;

        public LichSuKhoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tạo một dòng lịch sử kho và thêm vào db (chưa SaveChanges).
        // soLuongTruoc: tồn trước khi thay đổi; kiểm tra loại hợp lệ và tồn sau không âm.
        public static TblLichSuKho Ghi(AppDbContext db, int maBienThe, int maTaiKhoan, string loai,
            int soLuongThayDoi, int soLuongTruoc, int? maChungTu = null, string? ghiChu = null)
        {
            if (!LoaiHopLe.Contains(loai))
            {
                throw new ArgumentException("LoaiGiaoDich không hợp lệ: " + loai);
            }
            if (soLuongTruoc + soLuongThayDoi < 0)
            {
                throw new InvalidOperationException("Tồn kho không được âm.");
            }

            TblLichSuKho dong = new TblLichSuKho();
            dong.MaBienThe = maBienThe;
            dong.MaTaiKhoan = maTaiKhoan;
            dong.LoaiGiaoDich = loai;
            dong.SoLuongThayDoi = soLuongThayDoi;
            dong.SoLuongTruoc = soLuongTruoc;
            dong.SoLuongSau = soLuongTruoc + soLuongThayDoi;
            dong.MaChungTu = maChungTu;
            dong.NgayGiaoDich = DateTime.Now;
            dong.GhiChu = ghiChu;

            db.TblLichSuKhos.Add(dong);
            return dong;
        }

        // ĐIỀU CHỈNH TỒN AN TOÀN KHI NHIỀU NGƯỜI CÙNG THAO TÁC (trong giao dịch hiện tại của db):
        //  1) Khóa dòng biến thể (UPDLOCK) và đọc tồn THỰC TẾ trong DB, không tin số đã đọc trước đó;
        //  2) Từ chối nếu tồn sau thay đổi < 0 (không bán vượt, không tồn âm);
        //  3) Cập nhật SoLuongTon bằng một câu UPDATE tương đối (tồn = tồn + delta), không ghi đè giá trị cũ;
        //  4) Ghi lịch sử kho với số trước/sau đúng thực tế.
        // Người gọi KHÔNG tự cộng/trừ bt.SoLuongTon nữa. Dùng SQL trực tiếp vì entity MaLichSuKho là long
        // trong khi cột có thể là INT (EF lỗi ép kiểu khi đọc lại khóa vừa sinh).
        // Tham số soLuongTruocBoQua không dùng (giữ lại cho tương thích chữ ký).
        public static async Task<int> GhiAsync(AppDbContext db, int maBienThe, int maTaiKhoan, string loai,
            int soLuongThayDoi, int soLuongTruocBoQua, int? maChungTu = null, string? ghiChu = null)
        {
            if (!LoaiHopLe.Contains(loai))
            {
                throw new ArgumentException("LoaiGiaoDich không hợp lệ: " + loai);
            }

            // Bước 1: khóa dòng và đọc tồn thực tế
            List<int> danhSachTon = await db.Database.SqlQuery<int>(
                $"SELECT SoLuongTon AS Value FROM dbo.tblBienThe WITH (UPDLOCK, ROWLOCK) WHERE MaBienThe = {maBienThe}").ToListAsync();
            if (danhSachTon.Count == 0)
            {
                throw new InvalidOperationException("Không tìm thấy biến thể #" + maBienThe + ".");
            }

            int tonTruoc = danhSachTon[0];
            int tonSau = tonTruoc + soLuongThayDoi;

            // Bước 2: không cho tồn âm
            if (tonSau < 0)
            {
                throw new InvalidOperationException("Không đủ tồn kho (biến thể #" + maBienThe + ": còn " + tonTruoc + ", cần " + (-soLuongThayDoi) + ").");
            }

            // Bước 3: cập nhật tồn theo kiểu cộng thêm
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dbo.tblBienThe SET SoLuongTon = SoLuongTon + {soLuongThayDoi} WHERE MaBienThe = {maBienThe}");

            // Đồng bộ đối tượng đang được EF theo dõi để SaveChanges sau đó không ghi đè lại
            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TblBienThe>? bienTheDangTheoDoi =
                db.ChangeTracker.Entries<TblBienThe>().FirstOrDefault(entry => entry.Entity.MaBienThe == maBienThe);
            if (bienTheDangTheoDoi != null)
            {
                bienTheDangTheoDoi.Property(bt => bt.SoLuongTon).CurrentValue = tonSau;
                bienTheDangTheoDoi.Property(bt => bt.SoLuongTon).OriginalValue = tonSau;
                bienTheDangTheoDoi.Property(bt => bt.SoLuongTon).IsModified = false;
            }

            // Bước 4: ghi lịch sử kho
            DateTime ngayGiaoDich = DateTime.Now;
            int soDongThem = await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO dbo.tblLichSuKho (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi, SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu) VALUES ({maBienThe}, {maTaiKhoan}, {loai}, {soLuongThayDoi}, {tonTruoc}, {tonSau}, {maChungTu}, {ngayGiaoDich}, {ghiChu})");
            return soDongThem;
        }

        // Lấy lịch sử kho của một biến thể, mới nhất trước (mặc định 100 dòng).
        public async Task<List<TblLichSuKho>> GetTheoBienTheAsync(int maBienThe, int top = 100)
        {
            using (AppDbContext db = new AppDbContext(_options))
            {
                IQueryable<TblLichSuKho> truyVan = db.TblLichSuKhos.AsNoTracking().Where(ls => ls.MaBienThe == maBienThe);
                IOrderedQueryable<TblLichSuKho> daSapXep = truyVan
                    .OrderByDescending(ls => ls.NgayGiaoDich)
                    .ThenByDescending(ls => ls.MaLichSuKho);

                List<TblLichSuKho> ketQua = await daSapXep.Take(top).ToListAsync();
                return ketQua;
            }
        }
    }
}
