using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblLichSuKho")]
[Index("MaBienThe", "NgayGiaoDich", Name = "IX_LichSuKho_BienThe_Ngay")]
public partial class TblLichSuKho
{
    [Key]
    public long MaLichSuKho { get; set; }

    public int MaBienThe { get; set; }

    public int MaTaiKhoan { get; set; }

    [StringLength(30)]
    public string LoaiGiaoDich { get; set; } = null!;

    public int SoLuongThayDoi { get; set; }

    public int SoLuongTruoc { get; set; }

    public int SoLuongSau { get; set; }

    public int? MaChungTu { get; set; }

    public DateTime NgayGiaoDich { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [ForeignKey("MaBienThe")]
    [InverseProperty("TblLichSuKhos")]
    public virtual TblBienThe MaBienTheNavigation { get; set; } = null!;

    [ForeignKey("MaTaiKhoan")]
    [InverseProperty("TblLichSuKhos")]
    public virtual TblTaiKhoan MaTaiKhoanNavigation { get; set; } = null!;
}
