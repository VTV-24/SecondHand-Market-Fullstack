using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1Shop.Models;

namespace T1Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoaiController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public LoaiController(ShopDbContext context)
        {
            _context = context;
        }

        // GET: api/Loai
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Loais.ToListAsync();
            return Ok(list);
        }

        // GET: api/Loai/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loai = await _context.Loais.FindAsync(id);
            if (loai == null) return NotFound();

            return Ok(loai);
        }

        // POST: api/Loai
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Loai loai)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Loais.Add(loai);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = loai.MaLoai }, loai);
        }

        // DELETE: api/Loai/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loai = await _context.Loais.FindAsync(id);
            if (loai == null) return NotFound();

            _context.Loais.Remove(loai);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
