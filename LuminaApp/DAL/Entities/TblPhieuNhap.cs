using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblPhieuNhap")]
[Index("NgayNhap", Name = "IX_PhieuNhap_NgayNhap")]
public partial class TblPhieuNhap
{
    [Key]
    public int MaPhieuNhap { get; set; }

    public int MaNhaCungCap { get; set; }

    public int MaTaiKhoan { get; set; }

    public DateTime NgayNhap { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTien { get; set; }

    [ForeignKey("MaNhaCungCap")]
    [InverseProperty("TblPhieuNhaps")]
    public virtual TblNhaCungCap MaNhaCungCapNavigation { get; set; } = null!;

    [ForeignKey("MaTaiKhoan")]
    [InverseProperty("TblPhieuNhaps")]
    public virtual TblTaiKhoan MaTaiKhoanNavigation { get; set; } = null!;

    [InverseProperty("MaPhieuNhapNavigation")]
    public virtual ICollection<TblChiTietPhieuNhap> TblChiTietPhieuNhaps { get; set; } = new List<TblChiTietPhieuNhap>();
}
