using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblChiTietBan")]
[Index("MaHoaDon", Name = "IX_ChiTietBan_HoaDon")]
public partial class TblChiTietBan
{
    [Key]
    public int MaChiTietBan { get; set; }

    public int MaHoaDon { get; set; }

    public int MaBienThe { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGiaBan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ThanhTien { get; set; }

    [ForeignKey("MaBienThe")]
    [InverseProperty("TblChiTietBans")]
    public virtual TblBienThe MaBienTheNavigation { get; set; } = null!;

    [ForeignKey("MaHoaDon")]
    [InverseProperty("TblChiTietBans")]
    public virtual TblHoaDon MaHoaDonNavigation { get; set; } = null!;

    [InverseProperty("MaChiTietBanNavigation")]
    public virtual ICollection<TblChiTietDoiTra> TblChiTietDoiTras { get; set; } = new List<TblChiTietDoiTra>();
}
