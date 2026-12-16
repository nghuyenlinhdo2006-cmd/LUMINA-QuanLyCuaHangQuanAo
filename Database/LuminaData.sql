/*
    LUMINA - DU LIEU MAU DUNG CHUNG
    SQL Server
    Database: LuminaDB

    Cach su dung (FILE 2/2):
    1. Chay LuminaDB.sql truoc de tao cau truc database.
    2. Chay file nay de nap du lieu mau (4 vai tro, 4 tai khoan, 3 thuong hieu, 4 san pham, bien the, khach, NCC,
       phieu nhap, hoa don ban, don dat hang, phieu doi size).
    3. Co kiem tra truoc khi them nen chay lai nhieu lan khong bi trung.
    4. Dang nhap lan dau: tai khoan mau (admin, kho01, banhang01, ketoan01) co MatKhau danh dau;
       ung dung tu dat mat khau mac dinh Lumina@123 o lan dang nhap dau tien.

    Luu y:
    - Tai khoan mau chi phuc vu du lieu/phan quyen; chua dang nhap duoc.
    - MatKhau duoc gan gia tri danh dau, KHONG phai mat khau that.
    - Du lieu giao dich mau co the dung de kiem thu nhap, ban, doi tra va ton kho.
*/

USE LuminaDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    /* =====================================================
       1. VAI TRO
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblVaiTro WHERE TenVaiTro = N'Admin')
        INSERT INTO tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Admin', N'Quan tri he thong');

    IF NOT EXISTS (SELECT 1 FROM tblVaiTro WHERE TenVaiTro = N'Nhân viên kho')
        INSERT INTO tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Nhân viên kho', N'Quan ly nhap hang va ton kho');

    IF NOT EXISTS (SELECT 1 FROM tblVaiTro WHERE TenVaiTro = N'Nhân viên bán hàng')
        INSERT INTO tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Nhân viên bán hàng', N'Quan ly dat hang, ban hang, doi tra');

    IF NOT EXISTS (SELECT 1 FROM tblVaiTro WHERE TenVaiTro = N'Kế toán')
        INSERT INTO tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Kế toán', N'Theo doi doanh thu va thong ke');

    /* =====================================================
       2. TAI KHOAN MAU
       MatKhau chua duoc dung de dang nhap.
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblTaiKhoan WHERE TenDangNhap = 'admin')
        INSERT INTO tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'admin', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Ngân', 'admin@lumina.local', '0900000001', N'Đang hoạt động'
        FROM tblVaiTro WHERE TenVaiTro = N'Admin';

    IF NOT EXISTS (SELECT 1 FROM tblTaiKhoan WHERE TenDangNhap = 'kho01')
        INSERT INTO tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'kho01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Vân', 'kho01@lumina.local', '0900000002', N'Đang hoạt động'
        FROM tblVaiTro WHERE TenVaiTro = N'Nhân viên kho';

    IF NOT EXISTS (SELECT 1 FROM tblTaiKhoan WHERE TenDangNhap = 'banhang01')
        INSERT INTO tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'banhang01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Thu', 'banhang01@lumina.local', '0900000003', N'Đang hoạt động'
        FROM tblVaiTro WHERE TenVaiTro = N'Nhân viên bán hàng';

    IF NOT EXISTS (SELECT 1 FROM tblTaiKhoan WHERE TenDangNhap = 'ketoan01')
        INSERT INTO tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'ketoan01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Kế toán mẫu', 'ketoan01@lumina.local', '0900000004', N'Đang hoạt động'
        FROM tblVaiTro WHERE TenVaiTro = N'Kế toán';

    /* =====================================================
       3. THUONG HIEU
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC')
        INSERT INTO tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'LUMINA BASIC', N'Dong thoi trang co ban', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblThuongHieu WHERE TenThuongHieu = N'URBAN STYLE')
        INSERT INTO tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'URBAN STYLE', N'Thong dung, tre trung', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblThuongHieu WHERE TenThuongHieu = N'CLASSIC WEAR')
        INSERT INTO tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'CLASSIC WEAR', N'Phong cach thanh lich', N'Đang hoạt động');

    /* =====================================================
       4. SAN PHAM
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblSanPham WHERE TenSanPham = N'Áo thun basic')
        INSERT INTO tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Áo thun basic', N'Áo thun cotton mặc hằng ngày', N'Đang hoạt động'
        FROM tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC';

    IF NOT EXISTS (SELECT 1 FROM tblSanPham WHERE TenSanPham = N'Áo sơ mi công sở')
        INSERT INTO tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Áo sơ mi công sở', N'Áo sơ mi dài tay', N'Đang hoạt động'
        FROM tblThuongHieu WHERE TenThuongHieu = N'CLASSIC WEAR';

    IF NOT EXISTS (SELECT 1 FROM tblSanPham WHERE TenSanPham = N'Quần jeans slim')
        INSERT INTO tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Quần jeans slim', N'Quần jeans dáng slim fit', N'Đang hoạt động'
        FROM tblThuongHieu WHERE TenThuongHieu = N'URBAN STYLE';

    IF NOT EXISTS (SELECT 1 FROM tblSanPham WHERE TenSanPham = N'Váy chữ A')
        INSERT INTO tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Váy chữ A', N'Váy chữ A đơn giản', N'Đang hoạt động'
        FROM tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC';

    /* =====================================================
       5. MAU SAC
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblMauSac WHERE TenMauSac = N'Trắng')
        INSERT INTO tblMauSac (TenMauSac, MaMau) VALUES (N'Trắng', '#FFFFFF');
    IF NOT EXISTS (SELECT 1 FROM tblMauSac WHERE TenMauSac = N'Đen')
        INSERT INTO tblMauSac (TenMauSac, MaMau) VALUES (N'Đen', '#000000');
    IF NOT EXISTS (SELECT 1 FROM tblMauSac WHERE TenMauSac = N'Xanh navy')
        INSERT INTO tblMauSac (TenMauSac, MaMau) VALUES (N'Xanh navy', '#1B2A49');
    IF NOT EXISTS (SELECT 1 FROM tblMauSac WHERE TenMauSac = N'Be')
        INSERT INTO tblMauSac (TenMauSac, MaMau) VALUES (N'Be', '#D8C3A5');

    /* =====================================================
       6. KICH CO
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblKichCo WHERE TenKichCo = N'S')
        INSERT INTO tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'S', N'Kich co nho', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM tblKichCo WHERE TenKichCo = N'M')
        INSERT INTO tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'M', N'Kich co vua', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM tblKichCo WHERE TenKichCo = N'L')
        INSERT INTO tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'L', N'Kich co lon', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM tblKichCo WHERE TenKichCo = N'XL')
        INSERT INTO tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'XL', N'Kich co rat lon', N'HoatDong');

    /* =====================================================
       7. KHACH HANG
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblKhachHang WHERE SDT = '0911000001')
        INSERT INTO tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Nguyễn Minh Anh', '0911000001', 'minhanh@example.local', N'Bắc Ninh', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblKhachHang WHERE SDT = '0911000002')
        INSERT INTO tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Trần Thu Hà', '0911000002', 'thuha@example.local', N'Hà Nội', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblKhachHang WHERE SDT = '0911000003')
        INSERT INTO tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Lê Hoàng Nam', '0911000003', 'hoangnam@example.local', N'Bắc Giang', N'Đang hoạt động');

    /* =====================================================
       8. NHA CUNG CAP
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblNhaCungCap WHERE SDT = '0988000001')
        INSERT INTO tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Công ty May mặc An Phú', '0988000001', N'Hà Nội', 'anphu@example.local', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblNhaCungCap WHERE SDT = '0988000002')
        INSERT INTO tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Thời trang Minh Long', '0988000002', N'Bắc Ninh', 'minhlong@example.local', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblNhaCungCap WHERE SDT = '0988000003')
        INSERT INTO tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Dệt may Việt Thành', '0988000003', N'Nam Định', 'vietthanh@example.local', N'Đang hoạt động');

    /* =====================================================
       9. BIEN THE
       Ton kho ban dau = 0; se duoc tang boi phieu nhap mau.
       ===================================================== */
    DECLARE @AoThun INT = (SELECT TOP 1 MaSanPham FROM tblSanPham WHERE TenSanPham = N'Áo thun basic');
    DECLARE @AoSoMi INT = (SELECT TOP 1 MaSanPham FROM tblSanPham WHERE TenSanPham = N'Áo sơ mi công sở');
    DECLARE @QuanJeans INT = (SELECT TOP 1 MaSanPham FROM tblSanPham WHERE TenSanPham = N'Quần jeans slim');
    DECLARE @Vay INT = (SELECT TOP 1 MaSanPham FROM tblSanPham WHERE TenSanPham = N'Váy chữ A');

    DECLARE @Trang INT = (SELECT TOP 1 MaMauSac FROM tblMauSac WHERE TenMauSac = N'Trắng');
    DECLARE @Den INT = (SELECT TOP 1 MaMauSac FROM tblMauSac WHERE TenMauSac = N'Đen');
    DECLARE @Navy INT = (SELECT TOP 1 MaMauSac FROM tblMauSac WHERE TenMauSac = N'Xanh navy');
    DECLARE @Be INT = (SELECT TOP 1 MaMauSac FROM tblMauSac WHERE TenMauSac = N'Be');

    DECLARE @SizeS INT = (SELECT TOP 1 MaKichCo FROM tblKichCo WHERE TenKichCo = N'S');
    DECLARE @SizeM INT = (SELECT TOP 1 MaKichCo FROM tblKichCo WHERE TenKichCo = N'M');
    DECLARE @SizeL INT = (SELECT TOP 1 MaKichCo FROM tblKichCo WHERE TenKichCo = N'L');
    DECLARE @SizeXL INT = (SELECT TOP 1 MaKichCo FROM tblKichCo WHERE TenKichCo = N'XL');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeS)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Trang, @SizeS, 199000, 90000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Trang, @SizeM, 199000, 90000, 0, N'Đang hoạt động');

        IF NOT EXISTS (
    SELECT 1 FROM tblBienThe
    WHERE MaSanPham = @AoThun
      AND MaMauSac = @Trang
      AND MaKichCo = @SizeL
)
    INSERT INTO tblBienThe
        (MaSanPham, MaMauSac, MaKichCo,
         GiaBan, GiaNhap, SoLuongTon, TrangThai)
    VALUES
        (@AoThun, @Trang, @SizeL,
         199000, 90000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeM)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Den, @SizeM, 199000, 90000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeL)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Den, @SizeL, 199000, 90000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeM)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoSoMi, @Navy, @SizeM, 329000, 160000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeL)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoSoMi, @Navy, @SizeL, 329000, 160000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@QuanJeans, @Den, @SizeM, 459000, 230000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeL)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@QuanJeans, @Den, @SizeL, 459000, 230000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @Vay AND MaMauSac = @Be AND MaKichCo = @SizeS)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@Vay, @Be, @SizeS, 389000, 190000, 0, N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM tblBienThe WHERE MaSanPham = @Vay AND MaMauSac = @Be AND MaKichCo = @SizeM)
        INSERT INTO tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@Vay, @Be, @SizeM, 389000, 190000, 0, N'Đang hoạt động');

    /* =====================================================
       10. PHIEU NHAP MAU + CHI TIET + CAP NHAT TON
       Chi chay phan cap nhat kho neu chua co phieu nhap mau.
       ===================================================== */
    DECLARE @NCC INT = (SELECT TOP 1 MaNhaCungCap FROM tblNhaCungCap WHERE SDT = '0988000001');
    DECLARE @TaiKhoanKho INT = (SELECT TOP 1 MaTaiKhoan FROM tblTaiKhoan WHERE TenDangNhap = 'kho01');
    DECLARE @MaPhieuNhap INT;

    IF NOT EXISTS (SELECT 1 FROM tblPhieuNhap WHERE GhiChu = N'DU LIEU MAU LUMINA - PHIEU NHAP')
    BEGIN
        INSERT INTO tblPhieuNhap (MaNhaCungCap, MaTaiKhoan, NgayNhap, TrangThai, GhiChu, TongTien)
        VALUES (@NCC, @TaiKhoanKho, '2026-01-05T09:00:00', N'DaNhapKho',
                N'DU LIEU MAU LUMINA - PHIEU NHAP', 0);

        SET @MaPhieuNhap = SCOPE_IDENTITY();

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 20, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeS;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 20, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 15, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeM;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeL;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeL;

        INSERT INTO tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 8, GiaNhap
        FROM tblBienThe
        WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeM;

        UPDATE bt
        SET SoLuongTon = SoLuongTon + ct.SoLuongNhap
        FROM tblBienThe bt
        INNER JOIN tblChiTietPhieuNhap ct ON ct.MaBienThe = bt.MaBienThe
        WHERE ct.MaPhieuNhap = @MaPhieuNhap;

        INSERT INTO tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        SELECT ct.MaBienThe, @TaiKhoanKho, N'NhapHang', ct.SoLuongNhap,
               bt.SoLuongTon - ct.SoLuongNhap, bt.SoLuongTon,
               @MaPhieuNhap, '2026-01-05T09:00:00', N'Nhap kho du lieu mau'
        FROM tblChiTietPhieuNhap ct
        INNER JOIN tblBienThe bt ON bt.MaBienThe = ct.MaBienThe
        WHERE ct.MaPhieuNhap = @MaPhieuNhap;

        UPDATE tblPhieuNhap
        SET TongTien = (SELECT SUM(ThanhTien) FROM tblChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
        WHERE MaPhieuNhap = @MaPhieuNhap;
    END;

    /* =====================================================
       11. HOA DON BAN MAU
       Ban 2 ao thun trang M va 1 quan jeans den M.
       ===================================================== */
    DECLARE @TaiKhoanBan INT = (SELECT TOP 1 MaTaiKhoan FROM tblTaiKhoan WHERE TenDangNhap = 'banhang01');
    DECLARE @KhachA INT = (SELECT TOP 1 MaKhachHang FROM tblKhachHang WHERE SDT = '0911000001');
    DECLARE @MaHoaDon INT;
    DECLARE @BienTheAoTrangM INT = (
        SELECT TOP 1 MaBienThe FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM
    );
    DECLARE @BienTheQuanDenM INT = (
        SELECT TOP 1 MaBienThe FROM tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM
    );
    DECLARE @BienTheAoTrangL INT = (
        SELECT TOP 1 MaBienThe FROM tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeL
    );

    IF NOT EXISTS (SELECT 1 FROM tblHoaDon WHERE GhiChu = N'DU LIEU MAU LUMINA - HOA DON BAN')
    BEGIN
        INSERT INTO tblHoaDon
            (MaKhachHang, MaTaiKhoan, NgayLap, NgayXacNhan, LoaiHoaDon,
             GiamGia, PhuongThucThanhToan, TongTien, TrangThai,
             DaTruKho, DaHoanKho, GhiChu)
        VALUES
            (@KhachA, @TaiKhoanBan, '2026-01-06T10:30:00', '2026-01-06T10:35:00',
             N'BanHang', 0, N'TienMat', 857000, N'DaHoanTat', 1, 0,
             N'DU LIEU MAU LUMINA - HOA DON BAN');

        SET @MaHoaDon = SCOPE_IDENTITY();

        INSERT INTO tblChiTietBan (MaHoaDon, MaBienThe, SoLuong, DonGiaBan)
        VALUES
            (@MaHoaDon, @BienTheAoTrangM, 2, 199000),
            (@MaHoaDon, @BienTheQuanDenM, 1, 459000);

        UPDATE bt
        SET SoLuongTon = SoLuongTon - ct.SoLuong
        FROM tblBienThe bt
        INNER JOIN tblChiTietBan ct ON ct.MaBienThe = bt.MaBienThe
        WHERE ct.MaHoaDon = @MaHoaDon;

        INSERT INTO tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        SELECT ct.MaBienThe, @TaiKhoanBan, N'BanHang', -ct.SoLuong,
               bt.SoLuongTon + ct.SoLuong, bt.SoLuongTon,
               @MaHoaDon, '2026-01-06T10:35:00', N'Ban hang du lieu mau'
        FROM tblChiTietBan ct
        INNER JOIN tblBienThe bt ON bt.MaBienThe = ct.MaBienThe
        WHERE ct.MaHoaDon = @MaHoaDon;
    END;

    /* =====================================================
       12. HOA DON DAT HANG MAU (CHUA TRU KHO)
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM tblHoaDon WHERE GhiChu = N'DU LIEU MAU LUMINA - DON DAT HANG')
    BEGIN
        INSERT INTO tblHoaDon
            (MaKhachHang, MaTaiKhoan, NgayLap, LoaiHoaDon, GiamGia,
             TongTien, TrangThai, DaTruKho, DaHoanKho, GhiChu)
        VALUES
            ((SELECT TOP 1 MaKhachHang FROM tblKhachHang WHERE SDT = '0911000002'),
             @TaiKhoanBan, '2026-01-07T14:00:00', N'DatHang', 0,
             398000, N'ChoXacNhan', 0, 0,
             N'DU LIEU MAU LUMINA - DON DAT HANG');

        DECLARE @MaDonDat INT = SCOPE_IDENTITY();

        INSERT INTO tblChiTietBan (MaHoaDon, MaBienThe, SoLuong, DonGiaBan)
        VALUES (@MaDonDat, @BienTheAoTrangM, 2, 199000);
    END;

    /* =====================================================
       13. DOI SIZE MAU
       Tra 1 ao thun trang M, doi sang ao thun trang L.
       Chi cap nhat kho neu chua tao phieu doi tra mau.
       ===================================================== */
    DECLARE @MaHoaDonBanMau INT = (
        SELECT TOP 1 MaHoaDon FROM tblHoaDon
        WHERE GhiChu = N'DU LIEU MAU LUMINA - HOA DON BAN'
    );
    DECLARE @MaChiTietBanMau INT = (
        SELECT TOP 1 MaChiTietBan FROM tblChiTietBan
        WHERE MaHoaDon = @MaHoaDonBanMau AND MaBienThe = @BienTheAoTrangM
    );

    IF @MaHoaDonBanMau IS NOT NULL
       AND @MaChiTietBanMau IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM tblPhieuDoiTra WHERE GhiChu = N'DU LIEU MAU LUMINA - PHIEU DOI SIZE')
    BEGIN
        DECLARE @MaPhieuDoiTra INT;

        INSERT INTO tblPhieuDoiTra
            (MaHoaDon, MaTaiKhoan, NgayDoiTra, LoaiDoiTra, LyDo,
             TongTienHoan, TrangThai, GhiChu)
        VALUES
            (@MaHoaDonBanMau, @TaiKhoanBan, '2026-01-08T11:00:00',
             N'DoiHang', N'Khach doi size M sang size L', 0,
             N'DaHoanTat', N'DU LIEU MAU LUMINA - PHIEU DOI SIZE');

        SET @MaPhieuDoiTra = SCOPE_IDENTITY();

        INSERT INTO tblChiTietDoiTra
            (MaPhieuDoiTra, MaChiTietBan, MaBienTheTra, MaBienTheDoi,
             SoLuongTra, SoLuongDoi, DonGiaHoan, DonGiaDoi)
        VALUES
            (@MaPhieuDoiTra, @MaChiTietBanMau, @BienTheAoTrangM, @BienTheAoTrangL,
             1, 1, 199000, 199000);

        DECLARE @TonAoM INT = (SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe = @BienTheAoTrangM);
        DECLARE @TonAoL INT = (SELECT SoLuongTon FROM tblBienThe WHERE MaBienThe = @BienTheAoTrangL);

        UPDATE tblBienThe SET SoLuongTon = SoLuongTon + 1
        WHERE MaBienThe = @BienTheAoTrangM;

        UPDATE tblBienThe SET SoLuongTon = SoLuongTon - 1
        WHERE MaBienThe = @BienTheAoTrangL;

        INSERT INTO tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        VALUES
            (@BienTheAoTrangM, @TaiKhoanBan, N'DoiHang', 1,
             @TonAoM, @TonAoM + 1, @MaPhieuDoiTra, '2026-01-08T11:00:00', N'Nhan lai size M khi doi hang'),
            (@BienTheAoTrangL, @TaiKhoanBan, N'DoiHang', -1,
             @TonAoL, @TonAoL - 1, @MaPhieuDoiTra, '2026-01-08T11:00:00', N'Xuat size L khi doi hang');
    END;

    /* =====================================================
       14. THUONG HIEU <-> NHA CUNG CAP
       Man Nhap kho chi cho chon san pham thuoc cac thuong hieu cua NCC dang chon.
       ===================================================== */
    UPDATE th SET MaNhaCungCap = (SELECT TOP 1 MaNhaCungCap FROM tblNhaCungCap WHERE SDT = '0988000003')
    FROM tblThuongHieu th WHERE th.TenThuongHieu = N'LUMINA BASIC' AND th.MaNhaCungCap IS NULL;
    UPDATE th SET MaNhaCungCap = (SELECT TOP 1 MaNhaCungCap FROM tblNhaCungCap WHERE SDT = '0988000002')
    FROM tblThuongHieu th WHERE th.TenThuongHieu IN (N'URBAN STYLE', N'CLASSIC WEAR') AND th.MaNhaCungCap IS NULL;
    COMMIT TRANSACTION;
    PRINT N'Da nap du lieu mau Lumina thanh cong.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

/* =========================================================
   14. CAC TRUY VAN KIEM TRA SAU KHI NAP
   ========================================================= */
SELECT N'Vai tro' AS NhomDuLieu, COUNT(*) AS SoLuong FROM tblVaiTro
UNION ALL SELECT N'Tai khoan', COUNT(*) FROM tblTaiKhoan
UNION ALL SELECT N'Thuong hieu', COUNT(*) FROM tblThuongHieu
UNION ALL SELECT N'San pham', COUNT(*) FROM tblSanPham
UNION ALL SELECT N'Mau sac', COUNT(*) FROM tblMauSac
UNION ALL SELECT N'Kich co', COUNT(*) FROM tblKichCo
UNION ALL SELECT N'Bien the', COUNT(*) FROM tblBienThe
UNION ALL SELECT N'Khach hang', COUNT(*) FROM tblKhachHang
UNION ALL SELECT N'Nha cung cap', COUNT(*) FROM tblNhaCungCap
UNION ALL SELECT N'Phieu nhap', COUNT(*) FROM tblPhieuNhap
UNION ALL SELECT N'Hoa don', COUNT(*) FROM tblHoaDon
UNION ALL SELECT N'Phieu doi tra', COUNT(*) FROM tblPhieuDoiTra;
GO

SELECT
    sp.TenSanPham,
    ms.TenMauSac,
    kc.TenKichCo,
    bt.GiaBan,
    bt.GiaNhap,
    bt.SoLuongTon,
    bt.TrangThai
FROM tblBienThe bt
INNER JOIN tblSanPham sp ON sp.MaSanPham = bt.MaSanPham
INNER JOIN tblMauSac ms ON ms.MaMauSac = bt.MaMauSac
INNER JOIN tblKichCo kc ON kc.MaKichCo = bt.MaKichCo
ORDER BY sp.TenSanPham, ms.TenMauSac, kc.TenKichCo;
GO

SELECT
    hd.MaHoaDon, hd.LoaiHoaDon, hd.NgayLap,
    kh.TenKhachHang, tk.HoTen AS NhanVien,
    hd.TongTien, hd.TrangThai, hd.DaTruKho
FROM tblHoaDon hd
LEFT JOIN tblKhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
INNER JOIN tblTaiKhoan tk ON tk.MaTaiKhoan = hd.MaTaiKhoan
WHERE hd.GhiChu LIKE N'DU LIEU MAU LUMINA%'
ORDER BY hd.MaHoaDon;
GO

SELECT
    pn.MaPhieuNhap, ncc.TenNhaCungCap, pn.NgayNhap,
    pn.TongTien, pn.TrangThai
FROM tblPhieuNhap pn
INNER JOIN tblNhaCungCap ncc ON ncc.MaNhaCungCap = pn.MaNhaCungCap
WHERE pn.GhiChu = N'DU LIEU MAU LUMINA - PHIEU NHAP';
GO

SELECT
    pdt.MaPhieuDoiTra, pdt.LoaiDoiTra, pdt.NgayDoiTra,
    pdt.LyDo, pdt.TrangThai
FROM tblPhieuDoiTra pdt
WHERE pdt.GhiChu = N'DU LIEU MAU LUMINA - PHIEU DOI SIZE';
GO
