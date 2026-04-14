using System;
using System.Collections.Generic;

namespace T1Shop.Models;

public partial class GioHang
{
    public int MaGioHang { get; set; }

    public int UserId { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();

    public virtual User User { get; set; } = null!;
}
