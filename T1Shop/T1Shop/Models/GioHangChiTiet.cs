using System;
using System.Collections.Generic;

namespace T1Shop.Models;

public partial class GioHangChiTiet
{
    public int MaCt { get; set; }

    public int MaGioHang { get; set; }

    public int MaSp { get; set; }

    public int SoLuong { get; set; }

    public virtual GioHang? MaGioHangNavigation { get; set; }

    public virtual SanPham? MaSpNavigation { get; set; }
}
