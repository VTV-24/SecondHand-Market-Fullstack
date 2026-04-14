using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1Shop.Models;

namespace T1Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ThanhToanController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public ThanhToanController(ShopDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ThanhToan tt)
        {
            _context.ThanhToans.Add(tt);
            await _context.SaveChangesAsync();
            return Ok(tt);
        }

        [HttpGet("{maDH}")]
        public async Task<IActionResult> GetByDonHang(int maDH)
        {
            var tt = await _context.ThanhToans.FirstOrDefaultAsync(t => t.MaDh == maDH);
            if (tt == null) return NotFound();
            return Ok(tt);
        }
    }
}