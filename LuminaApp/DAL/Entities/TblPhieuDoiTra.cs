using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblPhieuDoiTra")]
public partial class TblPhieuDoiTra
{
    [Key]
    public int MaPhieuDoiTra { get; set; }

    public int MaHoaDon { get; set; }

    public int MaTaiKhoan { get; set; }

    public DateTime NgayDoiTra { get; set; }

    [StringLength(20)]
    public string LoaiDoiTra { get; set; } = null!;

    [StringLength(500)]
    public string? LyDo { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTienHoan { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [ForeignKey("MaHoaDon")]
    [InverseProperty("TblPhieuDoiTras")]
    public virtual TblHoaDon MaHoaDonNavigation { get; set; } = null!;

    [ForeignKey("MaTaiKhoan")]
    [InverseProperty("TblPhieuDoiTras")]
    public virtual TblTaiKhoan MaTaiKhoanNavigation { get; set; } = null!;

    [InverseProperty("MaPhieuDoiTraNavigation")]
    public virtual ICollection<TblChiTietDoiTra> TblChiTietDoiTras { get; set; } = new List<TblChiTietDoiTra>();
}
