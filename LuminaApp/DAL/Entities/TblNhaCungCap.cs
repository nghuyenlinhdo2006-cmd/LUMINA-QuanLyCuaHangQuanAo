using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblNhaCungCap")]
public partial class TblNhaCungCap
{
    [Key]
    public int MaNhaCungCap { get; set; }

    [StringLength(150)]
    public string TenNhaCungCap { get; set; } = null!;

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [StringLength(255)]
    public string? DiaChi { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [InverseProperty("MaNhaCungCapNavigation")]
    public virtual ICollection<TblPhieuNhap> TblPhieuNhaps { get; set; } = new List<TblPhieuNhap>();
}
