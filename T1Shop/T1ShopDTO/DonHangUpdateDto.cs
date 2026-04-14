using System;
using System.Collections.Generic;

namespace T1ShopDTO
{
    public class DonHangUpdateDto
    {
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public List<ChiTietDonHangCreateDto> ChiTietDonHangs { get; set; }
        public List<ThanhToanCreateDto> ThanhToans { get; set; }
    }
}
