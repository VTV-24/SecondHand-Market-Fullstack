using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1Shop.Models;

namespace T1Shop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoanhThuDichVuController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public DoanhThuDichVuController(ShopDbContext context)
        {
            _context = context;
        }

        // GET: api/DoanhThuDichVu
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoanhThuDichVu>>> GetDoanhThu()
        {
            return await _context.DoanhThuDichVus
                .Include(d => d.MaSPNavigation)
                .ToListAsync();
        }

        // GET: api/DoanhThuDichVu/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DoanhThuDichVu>> GetDoanhThuById(int id)
        {
            var doanhThu = await _context.DoanhThuDichVus
                .Include(d => d.MaSPNavigation)
                .FirstOrDefaultAsync(d => d.MaDT == id);

            if (doanhThu == null)
                return NotFound();

            return doanhThu;
        }

        // POST: api/DoanhThuDichVu
        [HttpPost]
        public async Task<ActionResult<DoanhThuDichVu>> PostDoanhThu(DoanhThuDichVu dt)
        {
            dt.NgayThu ??= DateTime.Now;
            _context.DoanhThuDichVus.Add(dt);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDoanhThuById), new { id = dt.MaDT }, dt);
        }

        // DELETE: api/DoanhThuDichVu/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoanhThu(int id)
        {
            var doanhThu = await _context.DoanhThuDichVus.FindAsync(id);
            if (doanhThu == null)
                return NotFound();

            _context.DoanhThuDichVus.Remove(doanhThu);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
