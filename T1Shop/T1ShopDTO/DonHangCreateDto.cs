using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1ShopDTO
{
    public class DonHangCreateDto
    {
        public int UserId { get; set; }
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public List<ChiTietDonHangCreateDto> ChiTietDonHangs { get; set; }
        public List<ThanhToanCreateDto> ThanhToans { get; set; }
    }

    public class ChiTietDonHangCreateDto
    {
        public int MaSp { get; set; }
        public int SoLuong { get; set; }
        public decimal Gia { get; set; }
    }

    public class ThanhToanCreateDto
    {
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string PhuongThuc { get; set; }
        public DateTime ThoiGian { get; set; }
    }
}

