using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblMauSac")]
[Index("TenMauSac", Name = "UQ__tblMauSa__23D77400F0C1978D", IsUnique = true)]
public partial class TblMauSac
{
    [Key]
    public int MaMauSac { get; set; }

    [StringLength(50)]
    public string TenMauSac { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? MaMau { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = "HoatDong";

    [InverseProperty("MaMauSacNavigation")]
    public virtual ICollection<TblBienThe> TblBienThes { get; set; } = new List<TblBienThe>();
}
