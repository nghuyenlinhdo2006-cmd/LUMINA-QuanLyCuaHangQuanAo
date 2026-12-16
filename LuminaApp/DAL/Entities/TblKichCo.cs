using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblKichCo")]
[Index("TenKichCo", Name = "UQ__tblKichC__01CD3C21F1C8F102", IsUnique = true)]
public partial class TblKichCo
{
    [Key]
    public int MaKichCo { get; set; }

    [StringLength(20)]
    public string TenKichCo { get; set; } = null!;

    [StringLength(255)]
    public string? MoTa { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [InverseProperty("MaKichCoNavigation")]
    public virtual ICollection<TblBienThe> TblBienThes { get; set; } = new List<TblBienThe>();
}
