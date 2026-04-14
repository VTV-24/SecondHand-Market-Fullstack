using System;
using System.Collections.Generic;

namespace T1Shop.Models;

public partial class DonHang
{
    public int MaDh { get; set; }

    public int UserId { get; set; }

    public DateTime? NgayDat { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();

    public virtual User User { get; set; } = null!;
}
