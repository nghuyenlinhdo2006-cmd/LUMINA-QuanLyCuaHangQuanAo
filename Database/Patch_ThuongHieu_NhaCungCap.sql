-- Patch: thương hiệu thuộc nhà cung cấp nào (cho phép NULL = chưa gán). Chạy được nhiều lần.
USE LuminaDB;
GO
IF COL_LENGTH('dbo.tblThuongHieu', 'MaNhaCungCap') IS NULL
    ALTER TABLE dbo.tblThuongHieu ADD MaNhaCungCap INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ThuongHieu_NhaCungCap')
    ALTER TABLE dbo.tblThuongHieu ADD CONSTRAINT FK_ThuongHieu_NhaCungCap
        FOREIGN KEY (MaNhaCungCap) REFERENCES dbo.tblNhaCungCap (MaNhaCungCap);
GO
