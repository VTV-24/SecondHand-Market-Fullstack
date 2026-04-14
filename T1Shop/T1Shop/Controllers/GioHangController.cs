using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using T1Shop.Models;

namespace T1Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Yêu cầu JWT
    public class GioHangController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public GioHangController(ShopDbContext context)
        {
            _context = context;
        }

        // ✅ Lấy giỏ hàng của người dùng đang đăng nhập
        [HttpGet("my-cart")]
        public async Task<IActionResult> GetMyCart()
        {
            var userId = GetUserIdFromToken();
            if (userId == null)
                return Unauthorized("Không xác định được người dùng.");

            var gioHang = await _context.GioHangs
                .Include(g => g.GioHangChiTiets)
                    .ThenInclude(ct => ct.MaSpNavigation)
                .FirstOrDefaultAsync(g => g.UserId == userId.Value);

            if (gioHang == null)
            {
                return Ok(new
                {
                    GioHangChiTiets = new List<GioHangChiTiet>()
                });
            }

            return Ok(gioHang);
        }

        // ✅ Thêm sản phẩm vào giỏ hàng
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            var userId = GetUserIdFromToken();
            if (userId == null)
                return Unauthorized("Không xác định được người dùng.");

            var gioHang = await _context.GioHangs
                .FirstOrDefaultAsync(g => g.UserId == userId.Value);

            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    UserId = userId.Value,
                    NgayTao = DateTime.Now
                };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync();
            }

            var existingItem = await _context.GioHangChiTiets
                .FirstOrDefaultAsync(i => i.MaGioHang == gioHang.MaGioHang && i.MaSp == request.MaSp);

            if (existingItem != null)
            {
                existingItem.SoLuong += request.SoLuong;
            }
            else
            {
                _context.GioHangChiTiets.Add(new GioHangChiTiet
                {
                    MaGioHang = gioHang.MaGioHang,
                    MaSp = request.MaSp,
                    SoLuong = request.SoLuong
                });
            }

            await _context.SaveChangesAsync();
            return Ok("Thêm vào giỏ hàng thành công.");
        }

        // ✅ Xoá sản phẩm khỏi giỏ hàng
        [HttpDelete("{chiTietId}")]
        public async Task<IActionResult> RemoveItem(int chiTietId)
        {
            var item = await _context.GioHangChiTiets.FindAsync(chiTietId);
            if (item == null)
                return NotFound("Không tìm thấy sản phẩm trong giỏ hàng.");

            _context.GioHangChiTiets.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ Helper: lấy UserId từ JWT token
        private int? GetUserIdFromToken()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated) return null;

            var claim = identity.FindFirst("UserId") ?? identity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null && int.TryParse(claim.Value, out int userId))
                return userId;

            return null;
        }

        // ✅ Model để nhận dữ liệu thêm vào giỏ
        public class AddToCartRequest
        {
            public int MaSp { get; set; }
            public int SoLuong { get; set; }
        }
    }
}
