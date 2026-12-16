using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblChiTietPhieuNhap")]
public partial class TblChiTietPhieuNhap
{
    [Key]
    public int MaChiTietNhap { get; set; }

    public int MaPhieuNhap { get; set; }

    public int MaBienThe { get; set; }

    public int SoLuongNhap { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGiaNhap { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ThanhTien { get; set; }

    [ForeignKey("MaBienThe")]
    [InverseProperty("TblChiTietPhieuNhaps")]
    public virtual TblBienThe MaBienTheNavigation { get; set; } = null!;

    [ForeignKey("MaPhieuNhap")]
    [InverseProperty("TblChiTietPhieuNhaps")]
    public virtual TblPhieuNhap MaPhieuNhapNavigation { get; set; } = null!;
}
