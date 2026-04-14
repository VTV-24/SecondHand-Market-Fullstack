using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1Shop.Models;
using T1ShopDTO;

namespace T1Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonHangController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public DonHangController(ShopDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách đơn hàng theo UserId
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var donhangs = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ThanhToans)
                .Where(d => d.UserId == userId)
                .ToListAsync();

            return Ok(donhangs);
        }
        // Lấy tất cả đơn hàng (cho admin)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var donhangs = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ThanhToans)
                .Include(d => d.User) // nếu muốn thông tin người mua
                .ToListAsync();

            return Ok(donhangs);
        }


        // Tạo đơn hàng
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DonHangCreateDto dto)
        {
            if (dto == null || dto.ChiTietDonHangs == null || !dto.ChiTietDonHangs.Any())
                return BadRequest("Dữ liệu đơn hàng không hợp lệ.");

            var donHang = new DonHang
            {
                UserId = dto.UserId,
                NgayDat = dto.NgayDat,
                TrangThai = dto.TrangThai,
                ChiTietDonHangs = dto.ChiTietDonHangs.Select(x => new ChiTietDonHang
                {
                    MaSp = x.MaSp,
                    SoLuong = x.SoLuong,
                    Gia = x.Gia
                }).ToList(),
                ThanhToans = dto.ThanhToans.Select(t => new ThanhToan
                {
                    HoTen = t.HoTen,
                    SoDienThoai = t.SoDienThoai,
                    DiaChi = t.DiaChi,
                    PhuongThuc = t.PhuongThuc,
                    ThoiGian = t.ThoiGian
                }).ToList()
            };

            _context.DonHangs.Add(donHang);
            await _context.SaveChangesAsync();
            return Ok(donHang);
        }

        // Sửa đơn hàng
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DonHangUpdateDto dto)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ThanhToans)
                .FirstOrDefaultAsync(d => d.MaDh == id);

            if (donHang == null)
                return NotFound();

            donHang.NgayDat = dto.NgayDat;
            donHang.TrangThai = dto.TrangThai;

            // Cập nhật chi tiết đơn hàng
            _context.ChiTietDonHangs.RemoveRange(donHang.ChiTietDonHangs);
            _context.ThanhToans.RemoveRange(donHang.ThanhToans);

            donHang.ChiTietDonHangs = dto.ChiTietDonHangs.Select(x => new ChiTietDonHang
            {
                MaSp = x.MaSp,
                SoLuong = x.SoLuong,
                Gia = x.Gia
            }).ToList();

            donHang.ThanhToans = dto.ThanhToans.Select(t => new ThanhToan
            {
                HoTen = t.HoTen,
                SoDienThoai = t.SoDienThoai,
                DiaChi = t.DiaChi,
                PhuongThuc = t.PhuongThuc,
                ThoiGian = t.ThoiGian
            }).ToList();

            await _context.SaveChangesAsync();
            return Ok(donHang);
        }

        // Xóa đơn hàng
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ThanhToans)
                .FirstOrDefaultAsync(d => d.MaDh == id);

            if (donHang == null)
                return NotFound();

            _context.ChiTietDonHangs.RemoveRange(donHang.ChiTietDonHangs);
            _context.ThanhToans.RemoveRange(donHang.ThanhToans);
            _context.DonHangs.Remove(donHang);

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa đơn hàng thành công." });
        }
    }
}
