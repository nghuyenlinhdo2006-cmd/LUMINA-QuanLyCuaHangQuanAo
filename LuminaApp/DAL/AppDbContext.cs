using System;
using System.Collections.Generic;
using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblBienThe> TblBienThes { get; set; }

    public virtual DbSet<TblChiTietBan> TblChiTietBans { get; set; }

    public virtual DbSet<TblChiTietDoiTra> TblChiTietDoiTras { get; set; }

    public virtual DbSet<TblChiTietPhieuNhap> TblChiTietPhieuNhaps { get; set; }

    public virtual DbSet<TblHoaDon> TblHoaDons { get; set; }

    public virtual DbSet<TblKhachHang> TblKhachHangs { get; set; }

    public virtual DbSet<TblKichCo> TblKichCos { get; set; }

    public virtual DbSet<TblLichSuKho> TblLichSuKhos { get; set; }

    public virtual DbSet<TblMauSac> TblMauSacs { get; set; }

    public virtual DbSet<TblNhaCungCap> TblNhaCungCaps { get; set; }

    public virtual DbSet<TblPhieuDoiTra> TblPhieuDoiTras { get; set; }

    public virtual DbSet<TblPhieuNhap> TblPhieuNhaps { get; set; }

    public virtual DbSet<TblSanPham> TblSanPhams { get; set; }

    public virtual DbSet<TblTaiKhoan> TblTaiKhoans { get; set; }

    public virtual DbSet<TblThuongHieu> TblThuongHieus { get; set; }

    public virtual DbSet<TblVaiTro> TblVaiTros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblBienThe>(entity =>
        {
            entity.HasKey(e => e.MaBienThe).HasName("PK__tblBienT__3987CEF5AF1A971B");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");

            entity.HasOne(d => d.MaKichCoNavigation).WithMany(p => p.TblBienThes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BienThe_KichCo");

            entity.HasOne(d => d.MaMauSacNavigation).WithMany(p => p.TblBienThes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BienThe_MauSac");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.TblBienThes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BienThe_SanPham");
        });

        modelBuilder.Entity<TblChiTietBan>(entity =>
        {
            entity.HasKey(e => e.MaChiTietBan).HasName("PK__tblChiTi__CFDA338BB91F755E");

            entity.Property(e => e.ThanhTien).HasComputedColumnSql("(CONVERT([decimal](18,2),[SoLuong]*[DonGiaBan]))", true);

            entity.HasOne(d => d.MaBienTheNavigation).WithMany(p => p.TblChiTietBans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietBan_BienThe");

            entity.HasOne(d => d.MaHoaDonNavigation).WithMany(p => p.TblChiTietBans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietBan_HoaDon");
        });

        modelBuilder.Entity<TblChiTietDoiTra>(entity =>
        {
            entity.HasKey(e => e.MaChiTietDoiTra).HasName("PK__tblChiTi__3456381A6D57376D");

            entity.HasOne(d => d.MaBienTheDoiNavigation).WithMany(p => p.TblChiTietDoiTraMaBienTheDoiNavigations).HasConstraintName("FK_CTDT_BienTheDoi");

            entity.HasOne(d => d.MaBienTheTraNavigation).WithMany(p => p.TblChiTietDoiTraMaBienTheTraNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDT_BienTheTra");

            entity.HasOne(d => d.MaChiTietBanNavigation).WithMany(p => p.TblChiTietDoiTras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDT_ChiTietBan");

            entity.HasOne(d => d.MaPhieuDoiTraNavigation).WithMany(p => p.TblChiTietDoiTras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDT_PhieuDoiTra");
        });

        modelBuilder.Entity<TblChiTietPhieuNhap>(entity =>
        {
            entity.HasKey(e => e.MaChiTietNhap).HasName("PK__tblChiTi__D10F254CEB08ECE4");

            entity.Property(e => e.ThanhTien).HasComputedColumnSql("(CONVERT([decimal](18,2),[SoLuongNhap]*[DonGiaNhap]))", true);

            entity.HasOne(d => d.MaBienTheNavigation).WithMany(p => p.TblChiTietPhieuNhaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPN_BienThe");

            entity.HasOne(d => d.MaPhieuNhapNavigation).WithMany(p => p.TblChiTietPhieuNhaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPN_PhieuNhap");
        });

        modelBuilder.Entity<TblHoaDon>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon).HasName("PK__tblHoaDo__835ED13BC6AA0064");

            entity.Property(e => e.LoaiHoaDon).HasDefaultValue("BanHang");
            entity.Property(e => e.NgayLap).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TrangThai).HasDefaultValue("ChoXacNhan");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.TblHoaDons).HasConstraintName("FK_HoaDon_KhachHang");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.TblHoaDons)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HoaDon_TaiKhoan");
        });

        modelBuilder.Entity<TblKhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang).HasName("PK__tblKhach__88D2F0E597109C80");

            entity.HasIndex(e => e.Sdt, "UX_KhachHang_SDT")
                .IsUnique()
                .HasFilter("([SDT] IS NOT NULL)");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");
        });

        modelBuilder.Entity<TblKichCo>(entity =>
        {
            entity.HasKey(e => e.MaKichCo).HasName("PK__tblKichC__DE76ED87C66E71AD");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");
        });

        modelBuilder.Entity<TblLichSuKho>(entity =>
        {
            entity.HasKey(e => e.MaLichSuKho).HasName("PK__tblLichS__C5160FEB640107E3");

            entity.Property(e => e.NgayGiaoDich).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.MaBienTheNavigation).WithMany(p => p.TblLichSuKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSK_BienThe");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.TblLichSuKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSK_TaiKhoan");
        });

        modelBuilder.Entity<TblMauSac>(entity =>
        {
            entity.HasKey(e => e.MaMauSac).HasName("PK__tblMauSa__B9A9116296515F79");
        });

        modelBuilder.Entity<TblNhaCungCap>(entity =>
        {
            entity.HasKey(e => e.MaNhaCungCap).HasName("PK__tblNhaCu__53DA920521F34F14");

            entity.HasIndex(e => e.Sdt, "UX_NhaCungCap_SDT")
                .IsUnique()
                .HasFilter("([SDT] IS NOT NULL)");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");
        });

        modelBuilder.Entity<TblPhieuDoiTra>(entity =>
        {
            entity.HasKey(e => e.MaPhieuDoiTra).HasName("PK__tblPhieu__9E857C1F44A733FE");

            entity.Property(e => e.NgayDoiTra).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TrangThai).HasDefaultValue("ChoXacNhan");

            entity.HasOne(d => d.MaHoaDonNavigation).WithMany(p => p.TblPhieuDoiTras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuDoiTra_HoaDon");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.TblPhieuDoiTras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuDoiTra_TaiKhoan");
        });

        modelBuilder.Entity<TblPhieuNhap>(entity =>
        {
            entity.HasKey(e => e.MaPhieuNhap).HasName("PK__tblPhieu__1470EF3BC35F5005");

            entity.Property(e => e.NgayNhap).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TrangThai).HasDefaultValue("ChoXacNhan");

            entity.HasOne(d => d.MaNhaCungCapNavigation).WithMany(p => p.TblPhieuNhaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuNhap_NCC");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.TblPhieuNhaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuNhap_TaiKhoan");
        });

        modelBuilder.Entity<TblSanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__tblSanPh__FAC7442D1905EF48");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");

            entity.HasOne(d => d.MaThuongHieuNavigation).WithMany(p => p.TblSanPhams)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_ThuongHieu");
        });

        modelBuilder.Entity<TblTaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTaiKhoan).HasName("PK__tblTaiKh__AD7C6529F9DD9CEA");

            entity.HasIndex(e => e.Email, "UX_TaiKhoan_Email")
                .IsUnique()
                .HasFilter("([Email] IS NOT NULL)");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.TblTaiKhoans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaiKhoan_VaiTro");
        });

        modelBuilder.Entity<TblThuongHieu>(entity =>
        {
            entity.HasKey(e => e.MaThuongHieu).HasName("PK__tblThuon__A3733E2C10734D65");

            entity.HasOne(d => d.MaNhaCungCapNavigation).WithMany().HasForeignKey(d => d.MaNhaCungCap)
                .OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ThuongHieu_NhaCungCap");

            entity.Property(e => e.TrangThai).HasDefaultValue("HoatDong");
        });

        modelBuilder.Entity<TblVaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro).HasName("PK__tblVaiTr__C24C41CF239B1CD9");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
