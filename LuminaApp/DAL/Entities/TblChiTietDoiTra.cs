using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblChiTietDoiTra")]
public partial class TblChiTietDoiTra
{
    [Key]
    public int MaChiTietDoiTra { get; set; }

    public int MaPhieuDoiTra { get; set; }

    public int MaChiTietBan { get; set; }

    public int MaBienTheTra { get; set; }

    public int? MaBienTheDoi { get; set; }

    public int SoLuongTra { get; set; }

    public int SoLuongDoi { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGiaHoan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGiaDoi { get; set; }

    [ForeignKey("MaBienTheDoi")]
    [InverseProperty("TblChiTietDoiTraMaBienTheDoiNavigations")]
    public virtual TblBienThe? MaBienTheDoiNavigation { get; set; }

    [ForeignKey("MaBienTheTra")]
    [InverseProperty("TblChiTietDoiTraMaBienTheTraNavigations")]
    public virtual TblBienThe MaBienTheTraNavigation { get; set; } = null!;

    [ForeignKey("MaChiTietBan")]
    [InverseProperty("TblChiTietDoiTras")]
    public virtual TblChiTietBan MaChiTietBanNavigation { get; set; } = null!;

    [ForeignKey("MaPhieuDoiTra")]
    [InverseProperty("TblChiTietDoiTras")]
    public virtual TblPhieuDoiTra MaPhieuDoiTraNavigation { get; set; } = null!;
}
