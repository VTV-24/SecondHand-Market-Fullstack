using System;
using System.Collections.Generic;

namespace T1Shop.Models;

public partial class SanPham
{
    public int MaSp { get; set; }

    public string TenSp { get; set; } = null!;

    public string? MoTa { get; set; }

    public decimal GiaMoi { get; set; }

    public decimal? GiaCu { get; set; }

    public string? TinhTrang { get; set; }

    public DateTime? NgayMua { get; set; }

    public string? TrangThai { get; set; }

    public string? HinhAnh { get; set; }

    public DateTime? NgayDang { get; set; }

    public int NguoiDang { get; set; }

    public int MaLoai { get; set; }

    public decimal? PhiDichVu { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<DoanhThuDichVu> DoanhThuDichVus { get; set; } = new List<DoanhThuDichVu>();

    public virtual ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();

    public virtual Loai? MaLoaiNavigation { get; set; }

    public virtual User? NguoiDangNavigation { get; set; }
}
