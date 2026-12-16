-- Patch: thêm cột TrangThai cho bảng màu sắc (giống kích cỡ / thương hiệu) để "Ngừng hoạt động" thay cho xóa.
-- Dữ liệu cũ mặc định là HoatDong. Chạy được nhiều lần.
USE LuminaDB;
GO
IF COL_LENGTH('dbo.tblMauSac', 'TrangThai') IS NULL
    ALTER TABLE dbo.tblMauSac ADD TrangThai NVARCHAR(20) NOT NULL
        CONSTRAINT DF_MauSac_TrangThai DEFAULT N'HoatDong';
GO
