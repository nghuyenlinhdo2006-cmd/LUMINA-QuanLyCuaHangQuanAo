using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblHoaDon")]
[Index("NgayLap", Name = "IX_HoaDon_NgayLap")]
[Index("TrangThai", Name = "IX_HoaDon_TrangThai")]
public partial class TblHoaDon
{
    [Key]
    public int MaHoaDon { get; set; }

    public int? MaKhachHang { get; set; }

    public int MaTaiKhoan { get; set; }

    public DateTime NgayLap { get; set; }

    public DateTime? NgayXacNhan { get; set; }

    [StringLength(20)]
    public string LoaiHoaDon { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiamGia { get; set; }

    [StringLength(30)]
    public string? PhuongThucThanhToan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTien { get; set; }

    [StringLength(30)]
    public string TrangThai { get; set; } = null!;

    public bool DaTruKho { get; set; }

    public bool DaHoanKho { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [ForeignKey("MaKhachHang")]
    [InverseProperty("TblHoaDons")]
    public virtual TblKhachHang? MaKhachHangNavigation { get; set; }

    [ForeignKey("MaTaiKhoan")]
    [InverseProperty("TblHoaDons")]
    public virtual TblTaiKhoan MaTaiKhoanNavigation { get; set; } = null!;

    [InverseProperty("MaHoaDonNavigation")]
    public virtual ICollection<TblChiTietBan> TblChiTietBans { get; set; } = new List<TblChiTietBan>();

    [InverseProperty("MaHoaDonNavigation")]
    public virtual ICollection<TblPhieuDoiTra> TblPhieuDoiTras { get; set; } = new List<TblPhieuDoiTra>();
}
