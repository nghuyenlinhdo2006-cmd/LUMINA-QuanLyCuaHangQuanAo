using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblBienThe")]
[Index("MaSanPham", Name = "IX_BienThe_SanPham")]
[Index("MaSanPham", "MaMauSac", "MaKichCo", Name = "UQ_BienThe", IsUnique = true)]
public partial class TblBienThe
{
    [Key]
    public int MaBienThe { get; set; }

    public int MaSanPham { get; set; }

    public int MaMauSac { get; set; }

    public int MaKichCo { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaBan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaNhap { get; set; }

    public int SoLuongTon { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaKichCo")]
    [InverseProperty("TblBienThes")]
    public virtual TblKichCo MaKichCoNavigation { get; set; } = null!;

    [ForeignKey("MaMauSac")]
    [InverseProperty("TblBienThes")]
    public virtual TblMauSac MaMauSacNavigation { get; set; } = null!;

    [ForeignKey("MaSanPham")]
    [InverseProperty("TblBienThes")]
    public virtual TblSanPham MaSanPhamNavigation { get; set; } = null!;

    [InverseProperty("MaBienTheNavigation")]
    public virtual ICollection<TblChiTietBan> TblChiTietBans { get; set; } = new List<TblChiTietBan>();

    [InverseProperty("MaBienTheDoiNavigation")]
    public virtual ICollection<TblChiTietDoiTra> TblChiTietDoiTraMaBienTheDoiNavigations { get; set; } = new List<TblChiTietDoiTra>();

    [InverseProperty("MaBienTheTraNavigation")]
    public virtual ICollection<TblChiTietDoiTra> TblChiTietDoiTraMaBienTheTraNavigations { get; set; } = new List<TblChiTietDoiTra>();

    [InverseProperty("MaBienTheNavigation")]
    public virtual ICollection<TblChiTietPhieuNhap> TblChiTietPhieuNhaps { get; set; } = new List<TblChiTietPhieuNhap>();

    [InverseProperty("MaBienTheNavigation")]
    public virtual ICollection<TblLichSuKho> TblLichSuKhos { get; set; } = new List<TblLichSuKho>();
}
