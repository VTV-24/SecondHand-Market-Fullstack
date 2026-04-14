using System;
using System.Collections.Generic;

namespace T1Shop.Models;

public partial class ThanhToan
{
    public int MaTt { get; set; }

    public int MaDh { get; set; }

    public string? HoTen { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public string? PhuongThuc { get; set; }

    public DateTime? ThoiGian { get; set; }

    public virtual DonHang MaDhNavigation { get; set; } = null!;
}
