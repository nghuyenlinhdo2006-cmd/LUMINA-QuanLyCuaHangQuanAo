/*
    LUMINA - CAU TRUC DATABASE (SQL Server)  -  FILE 1/2
    Khop voi AppDbContext + Entities cua LuminaApp (EF Core).

    Cach dung:
      1. Chay file nay TRUOC: tao database LuminaDB, 16 bang, rang buoc, khoa ngoai, chi muc.
      2. Chay LuminaData.sql de nap du lieu mau (tai khoan, san pham, phieu nhap, hoa don, doi hang...).
    Chay lai nhieu lan van an toan (bang da co thi bo qua).

    Ghi chu thiet ke:
      - Khong dung trigger / stored procedure / view / function: moi nghiep vu (tru kho, doanh thu,
        doi hang, phan quyen...) nam o tang BLL + DAL cua ung dung (transaction bang EF Core).
      - Rang buoc o muc CSDL: PRIMARY KEY, UNIQUE, FOREIGN KEY, CHECK (gia, so luong >= 0), DEFAULT,
        va 4 chi muc loc/tim kiem.
    Neu DB cu thieu cot moi: chay Patch_MauSac_TrangThai.sql va Patch_ThuongHieu_NhaCungCap.sql.
*/
IF DB_ID(N'LuminaDB') IS NULL
    CREATE DATABASE LuminaDB;
GO

USE LuminaDB;
GO

IF OBJECT_ID(N'dbo.tblVaiTro') IS NULL
CREATE TABLE dbo.tblVaiTro (
    MaVaiTro   INT IDENTITY(1,1) CONSTRAINT PK__tblVaiTr__C24C41CF239B1CD9 PRIMARY KEY,
    TenVaiTro  NVARCHAR(50)  NOT NULL CONSTRAINT UQ__tblVaiTr__1DA5581435855666 UNIQUE,
    MoTa       NVARCHAR(255) NULL
);

IF OBJECT_ID(N'dbo.tblTaiKhoan') IS NULL
CREATE TABLE dbo.tblTaiKhoan (
    MaTaiKhoan  INT IDENTITY(1,1) CONSTRAINT PK__tblTaiKh__AD7C6529F9DD9CEA PRIMARY KEY,
    MaVaiTro    INT NOT NULL CONSTRAINT FK_TaiKhoan_VaiTro REFERENCES dbo.tblVaiTro(MaVaiTro),
    TenDangNhap VARCHAR(50)   NOT NULL CONSTRAINT UQ__tblTaiKh__55F68FC0BB37E7F8 UNIQUE,
    MatKhau     NVARCHAR(255) NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100)  NULL,
    SDT         VARCHAR(15)   NULL,
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT N'HoatDong'
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_TaiKhoan_Email')
    CREATE UNIQUE INDEX UX_TaiKhoan_Email ON dbo.tblTaiKhoan(Email) WHERE Email IS NOT NULL;

IF OBJECT_ID(N'dbo.tblThuongHieu') IS NULL
CREATE TABLE dbo.tblThuongHieu (
    MaThuongHieu  INT IDENTITY(1,1) CONSTRAINT PK__tblThuon__A3733E2C10734D65 PRIMARY KEY,
    TenThuongHieu NVARCHAR(100) NOT NULL CONSTRAINT UQ__tblThuon__98D6A834F9A6DEE1 UNIQUE,
    MoTa          NVARCHAR(500) NULL,
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT DF_ThuongHieu_TrangThai DEFAULT N'HoatDong',
    MaNhaCungCap  INT NULL   -- nha cung cap cua thuong hieu (NULL = chua gan)
);

IF OBJECT_ID(N'dbo.tblSanPham') IS NULL
CREATE TABLE dbo.tblSanPham (
    MaSanPham    INT IDENTITY(1,1) CONSTRAINT PK__tblSanPh__FAC7442D1905EF48 PRIMARY KEY,
    MaThuongHieu INT NOT NULL CONSTRAINT FK_SanPham_ThuongHieu REFERENCES dbo.tblThuongHieu(MaThuongHieu),
    TenSanPham   NVARCHAR(150)  NOT NULL,
    MoTa         NVARCHAR(1000) NULL,
    HinhAnh      NVARCHAR(500)  NULL,
    TrangThai    NVARCHAR(20)   NOT NULL CONSTRAINT DF_SanPham_TrangThai DEFAULT N'HoatDong'
);

IF OBJECT_ID(N'dbo.tblMauSac') IS NULL
CREATE TABLE dbo.tblMauSac (
    MaMauSac  INT IDENTITY(1,1) CONSTRAINT PK__tblMauSa__B9A9116296515F79 PRIMARY KEY,
    TenMauSac NVARCHAR(50) NOT NULL CONSTRAINT UQ__tblMauSa__23D77400F0C1978D UNIQUE,
    MaMau     VARCHAR(10)  NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_MauSac_TrangThai DEFAULT N'HoatDong'
);

IF OBJECT_ID(N'dbo.tblKichCo') IS NULL
CREATE TABLE dbo.tblKichCo (
    MaKichCo  INT IDENTITY(1,1) CONSTRAINT PK__tblKichC__DE76ED87C66E71AD PRIMARY KEY,
    TenKichCo NVARCHAR(20)  NOT NULL CONSTRAINT UQ__tblKichC__01CD3C21F1C8F102 UNIQUE,
    MoTa      NVARCHAR(255) NULL,
    TrangThai NVARCHAR(20)  NOT NULL CONSTRAINT DF_KichCo_TrangThai DEFAULT N'HoatDong'
);

IF OBJECT_ID(N'dbo.tblBienThe') IS NULL
CREATE TABLE dbo.tblBienThe (
    MaBienThe  INT IDENTITY(1,1) CONSTRAINT PK__tblBienT__3987CEF5AF1A971B PRIMARY KEY,
    MaSanPham  INT NOT NULL CONSTRAINT FK_BienThe_SanPham REFERENCES dbo.tblSanPham(MaSanPham),
    MaMauSac   INT NOT NULL CONSTRAINT FK_BienThe_MauSac  REFERENCES dbo.tblMauSac(MaMauSac),
    MaKichCo   INT NOT NULL CONSTRAINT FK_BienThe_KichCo  REFERENCES dbo.tblKichCo(MaKichCo),
    GiaBan     DECIMAL(18,2) NOT NULL CONSTRAINT CK_BienThe_GiaBan CHECK (GiaBan >= 0),
    GiaNhap    DECIMAL(18,2) NOT NULL CONSTRAINT CK_BienThe_GiaNhap CHECK (GiaNhap >= 0),
    SoLuongTon INT NOT NULL CONSTRAINT DF_BienThe_Ton DEFAULT 0 CONSTRAINT CK_BienThe_Ton CHECK (SoLuongTon >= 0),
    TrangThai  NVARCHAR(20) NOT NULL CONSTRAINT DF_BienThe_TrangThai DEFAULT N'HoatDong',
    CONSTRAINT UQ_BienThe UNIQUE (MaSanPham, MaMauSac, MaKichCo)
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BienThe_SanPham')
    CREATE INDEX IX_BienThe_SanPham ON dbo.tblBienThe(MaSanPham);

IF OBJECT_ID(N'dbo.tblKhachHang') IS NULL
CREATE TABLE dbo.tblKhachHang (
    MaKhachHang  INT IDENTITY(1,1) CONSTRAINT PK__tblKhach__88D2F0E597109C80 PRIMARY KEY,
    TenKhachHang NVARCHAR(100) NOT NULL,
    SDT          VARCHAR(15)   NULL,
    Email        VARCHAR(100)  NULL,
    DiaChi       NVARCHAR(255) NULL,
    TrangThai    NVARCHAR(20)  NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT N'HoatDong'
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_KhachHang_SDT')
    CREATE UNIQUE INDEX UX_KhachHang_SDT ON dbo.tblKhachHang(SDT) WHERE SDT IS NOT NULL;

IF OBJECT_ID(N'dbo.tblNhaCungCap') IS NULL
CREATE TABLE dbo.tblNhaCungCap (
    MaNhaCungCap  INT IDENTITY(1,1) CONSTRAINT PK__tblNhaCu__53DA920521F34F14 PRIMARY KEY,
    TenNhaCungCap NVARCHAR(150) NOT NULL,
    SDT           VARCHAR(15)   NULL,
    DiaChi        NVARCHAR(255) NULL,
    Email         VARCHAR(100)  NULL,
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT DF_NhaCungCap_TrangThai DEFAULT N'HoatDong'
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_NhaCungCap_SDT')
    CREATE UNIQUE INDEX UX_NhaCungCap_SDT ON dbo.tblNhaCungCap(SDT) WHERE SDT IS NOT NULL;

IF OBJECT_ID(N'dbo.tblPhieuNhap') IS NULL
CREATE TABLE dbo.tblPhieuNhap (
    MaPhieuNhap  INT IDENTITY(1,1) CONSTRAINT PK__tblPhieu__1470EF3BC35F5005 PRIMARY KEY,
    MaNhaCungCap INT NOT NULL CONSTRAINT FK_PhieuNhap_NCC      REFERENCES dbo.tblNhaCungCap(MaNhaCungCap),
    MaTaiKhoan   INT NOT NULL CONSTRAINT FK_PhieuNhap_TaiKhoan REFERENCES dbo.tblTaiKhoan(MaTaiKhoan),
    NgayNhap     DATETIME2 NOT NULL CONSTRAINT DF_PhieuNhap_Ngay DEFAULT SYSDATETIME(),
    TrangThai    NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT N'ChoXacNhan',
    GhiChu       NVARCHAR(500) NULL,
    TongTien     DECIMAL(18,2) NOT NULL CONSTRAINT DF_PhieuNhap_TongTien DEFAULT 0
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhieuNhap_NgayNhap')
    CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.tblPhieuNhap(NgayNhap);

IF OBJECT_ID(N'dbo.tblChiTietPhieuNhap') IS NULL
CREATE TABLE dbo.tblChiTietPhieuNhap (
    MaChiTietNhap INT IDENTITY(1,1) CONSTRAINT PK__tblChiTi__D10F254CEB08ECE4 PRIMARY KEY,
    MaPhieuNhap   INT NOT NULL CONSTRAINT FK_CTPN_PhieuNhap REFERENCES dbo.tblPhieuNhap(MaPhieuNhap),
    MaBienThe     INT NOT NULL CONSTRAINT FK_CTPN_BienThe   REFERENCES dbo.tblBienThe(MaBienThe),
    SoLuongNhap   INT NOT NULL CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuongNhap > 0),
    DonGiaNhap    DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTPN_DonGia CHECK (DonGiaNhap >= 0),
    ThanhTien     AS (CONVERT(DECIMAL(18,2), SoLuongNhap * DonGiaNhap)) PERSISTED
);

IF OBJECT_ID(N'dbo.tblHoaDon') IS NULL
CREATE TABLE dbo.tblHoaDon (
    MaHoaDon            INT IDENTITY(1,1) CONSTRAINT PK__tblHoaDo__835ED13BC6AA0064 PRIMARY KEY,
    MaKhachHang         INT NULL CONSTRAINT FK_HoaDon_KhachHang REFERENCES dbo.tblKhachHang(MaKhachHang),
    MaTaiKhoan          INT NOT NULL CONSTRAINT FK_HoaDon_TaiKhoan REFERENCES dbo.tblTaiKhoan(MaTaiKhoan),
    NgayLap             DATETIME2 NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT SYSDATETIME(),
    NgayXacNhan         DATETIME2 NULL,
    LoaiHoaDon          NVARCHAR(20) NOT NULL CONSTRAINT DF_HoaDon_Loai DEFAULT N'BanHang',
    GiamGia             DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0,
    PhuongThucThanhToan NVARCHAR(30) NULL,
    TongTien            DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_TongTien DEFAULT 0,
    TrangThai           NVARCHAR(30) NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'ChoXacNhan',
    DaTruKho            BIT NOT NULL CONSTRAINT DF_HoaDon_DaTruKho DEFAULT 0,
    DaHoanKho           BIT NOT NULL CONSTRAINT DF_HoaDon_DaHoanKho DEFAULT 0,
    GhiChu              NVARCHAR(500) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HoaDon_NgayLap')
    CREATE INDEX IX_HoaDon_NgayLap ON dbo.tblHoaDon(NgayLap);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HoaDon_TrangThai')
    CREATE INDEX IX_HoaDon_TrangThai ON dbo.tblHoaDon(TrangThai);

IF OBJECT_ID(N'dbo.tblChiTietBan') IS NULL
CREATE TABLE dbo.tblChiTietBan (
    MaChiTietBan INT IDENTITY(1,1) CONSTRAINT PK__tblChiTi__CFDA338BB91F755E PRIMARY KEY,
    MaHoaDon     INT NOT NULL CONSTRAINT FK_ChiTietBan_HoaDon  REFERENCES dbo.tblHoaDon(MaHoaDon),
    MaBienThe    INT NOT NULL CONSTRAINT FK_ChiTietBan_BienThe REFERENCES dbo.tblBienThe(MaBienThe),
    SoLuong      INT NOT NULL CONSTRAINT CK_ChiTietBan_SoLuong CHECK (SoLuong > 0),
    DonGiaBan    DECIMAL(18,2) NOT NULL CONSTRAINT CK_ChiTietBan_DonGia CHECK (DonGiaBan >= 0),
    ThanhTien    AS (CONVERT(DECIMAL(18,2), SoLuong * DonGiaBan)) PERSISTED
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ChiTietBan_HoaDon')
    CREATE INDEX IX_ChiTietBan_HoaDon ON dbo.tblChiTietBan(MaHoaDon);

IF OBJECT_ID(N'dbo.tblPhieuDoiTra') IS NULL
CREATE TABLE dbo.tblPhieuDoiTra (
    MaPhieuDoiTra INT IDENTITY(1,1) CONSTRAINT PK__tblPhieu__9E857C1F44A733FE PRIMARY KEY,
    MaHoaDon      INT NOT NULL CONSTRAINT FK_PhieuDoiTra_HoaDon   REFERENCES dbo.tblHoaDon(MaHoaDon),
    MaTaiKhoan    INT NOT NULL CONSTRAINT FK_PhieuDoiTra_TaiKhoan REFERENCES dbo.tblTaiKhoan(MaTaiKhoan),
    NgayDoiTra    DATETIME2 NOT NULL CONSTRAINT DF_PhieuDoiTra_Ngay DEFAULT SYSDATETIME(),
    LoaiDoiTra    NVARCHAR(20)  NOT NULL,
    LyDo          NVARCHAR(500) NULL,
    TongTienHoan  DECIMAL(18,2) NOT NULL CONSTRAINT DF_PhieuDoiTra_TienHoan DEFAULT 0,
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhieuDoiTra_TrangThai DEFAULT N'ChoXacNhan',
    GhiChu        NVARCHAR(500) NULL
);

IF OBJECT_ID(N'dbo.tblChiTietDoiTra') IS NULL
CREATE TABLE dbo.tblChiTietDoiTra (
    MaChiTietDoiTra INT IDENTITY(1,1) CONSTRAINT PK__tblChiTi__3456381A6D57376D PRIMARY KEY,
    MaPhieuDoiTra   INT NOT NULL CONSTRAINT FK_CTDT_PhieuDoiTra REFERENCES dbo.tblPhieuDoiTra(MaPhieuDoiTra),
    MaChiTietBan    INT NOT NULL CONSTRAINT FK_CTDT_ChiTietBan  REFERENCES dbo.tblChiTietBan(MaChiTietBan),
    MaBienTheTra    INT NOT NULL CONSTRAINT FK_CTDT_BienTheTra  REFERENCES dbo.tblBienThe(MaBienThe),
    MaBienTheDoi    INT NULL     CONSTRAINT FK_CTDT_BienTheDoi  REFERENCES dbo.tblBienThe(MaBienThe),
    SoLuongTra      INT NOT NULL,
    SoLuongDoi      INT NOT NULL CONSTRAINT DF_CTDT_SoLuongDoi DEFAULT 0,
    DonGiaHoan      DECIMAL(18,2) NOT NULL,
    DonGiaDoi       DECIMAL(18,2) NOT NULL CONSTRAINT DF_CTDT_DonGiaDoi DEFAULT 0
);

IF OBJECT_ID(N'dbo.tblLichSuKho') IS NULL
CREATE TABLE dbo.tblLichSuKho (
    MaLichSuKho    INT IDENTITY(1,1) CONSTRAINT PK__tblLichS__C5160FEB640107E3 PRIMARY KEY,
    MaBienThe      INT NOT NULL CONSTRAINT FK_LSK_BienThe  REFERENCES dbo.tblBienThe(MaBienThe),
    MaTaiKhoan     INT NOT NULL CONSTRAINT FK_LSK_TaiKhoan REFERENCES dbo.tblTaiKhoan(MaTaiKhoan),
    LoaiGiaoDich   NVARCHAR(30) NOT NULL,
    SoLuongThayDoi INT NOT NULL,
    SoLuongTruoc   INT NOT NULL,
    SoLuongSau     INT NOT NULL,
    MaChungTu      INT NULL,
    NgayGiaoDich   DATETIME2 NOT NULL CONSTRAINT DF_LSK_Ngay DEFAULT SYSDATETIME(),
    GhiChu         NVARCHAR(500) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LichSuKho_BienThe_Ngay')
    CREATE INDEX IX_LichSuKho_BienThe_Ngay ON dbo.tblLichSuKho(MaBienThe, NgayGiaoDich);
GO

IF COL_LENGTH('dbo.tblThuongHieu','MaNhaCungCap') IS NULL ALTER TABLE dbo.tblThuongHieu ADD MaNhaCungCap INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ThuongHieu_NhaCungCap')
    ALTER TABLE dbo.tblThuongHieu ADD CONSTRAINT FK_ThuongHieu_NhaCungCap FOREIGN KEY (MaNhaCungCap) REFERENCES dbo.tblNhaCungCap (MaNhaCungCap);
GO

PRINT N'Da tao cau truc LuminaDB.';
GO
