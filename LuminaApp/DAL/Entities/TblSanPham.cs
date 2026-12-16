using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblSanPham")]
public partial class TblSanPham
{
    [Key]
    public int MaSanPham { get; set; }

    public int MaThuongHieu { get; set; }

    [StringLength(150)]
    public string TenSanPham { get; set; } = null!;

    [StringLength(1000)]
    public string? MoTa { get; set; }

    [StringLength(500)]
    public string? HinhAnh { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaThuongHieu")]
    [InverseProperty("TblSanPhams")]
    public virtual TblThuongHieu MaThuongHieuNavigation { get; set; } = null!;

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<TblBienThe> TblBienThes { get; set; } = new List<TblBienThe>();
}
