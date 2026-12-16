using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblTaiKhoan")]
[Index("TenDangNhap", Name = "UQ__tblTaiKh__55F68FC0BB37E7F8", IsUnique = true)]
public partial class TblTaiKhoan
{
    [Key]
    public int MaTaiKhoan { get; set; }

    public int MaVaiTro { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TenDangNhap { get; set; } = null!;

    [StringLength(255)]
    public string MatKhau { get; set; } = null!;

    [StringLength(100)]
    public string HoTen { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaVaiTro")]
    [InverseProperty("TblTaiKhoans")]
    public virtual TblVaiTro MaVaiTroNavigation { get; set; } = null!;

    [InverseProperty("MaTaiKhoanNavigation")]
    public virtual ICollection<TblHoaDon> TblHoaDons { get; set; } = new List<TblHoaDon>();

    [InverseProperty("MaTaiKhoanNavigation")]
    public virtual ICollection<TblLichSuKho> TblLichSuKhos { get; set; } = new List<TblLichSuKho>();

    [InverseProperty("MaTaiKhoanNavigation")]
    public virtual ICollection<TblPhieuDoiTra> TblPhieuDoiTras { get; set; } = new List<TblPhieuDoiTra>();

    [InverseProperty("MaTaiKhoanNavigation")]
    public virtual ICollection<TblPhieuNhap> TblPhieuNhaps { get; set; } = new List<TblPhieuNhap>();
}
