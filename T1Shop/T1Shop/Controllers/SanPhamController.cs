using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1Shop.Models;

namespace T1Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SanPhamController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public SanPhamController(ShopDbContext context)
        {
            _context = context;
        }

        // GET: api/SanPham
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.SanPham
                .Include(sp => sp.MaLoaiNavigation)
                .Include(sp => sp.NguoiDangNavigation)
                .ToListAsync();
            return Ok(list);
        }

        // GET: api/SanPham/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sp = await _context.SanPham
                .Include(s => s.MaLoaiNavigation)
                .Include(s => s.NguoiDangNavigation)
                .FirstOrDefaultAsync(s => s.MaSp == id);

            if (sp == null) return NotFound();
            return Ok(sp);
        }

        // POST: api/SanPham
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SanPham sp)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Xoá navigation để tránh lỗi ánh xạ khi post
            sp.MaLoaiNavigation = null;
            sp.NguoiDangNavigation = null;

            try
            {
                _context.SanPham.Add(sp);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = sp.MaSp }, sp);
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new { message = "Lỗi khi thêm sản phẩm. Kiểm tra MaLoai và NguoiDang có tồn tại không.", detail = ex.Message });
            }
        }

        // PUT: api/SanPham/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SanPham sp)
        {
            if (id != sp.MaSp)
                return BadRequest("Mã sản phẩm không khớp.");

            sp.MaLoaiNavigation = null;
            sp.NguoiDangNavigation = null;

            _context.Entry(sp).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SanPham.Any(e => e.MaSp == id))
                    return NotFound();
                throw;
            }
        }

        // DELETE: api/SanPham/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sp = await _context.SanPham.FindAsync(id);
            if (sp == null)
                return NotFound();

            _context.SanPham.Remove(sp);
            await _context.SaveChangesAsync();
            return NoContent();

        }
      
        // GET: api/SanPham/Loai/5
        [HttpGet("Loai/{id}")]
        public async Task<IActionResult> GetByLoai(int id)
        {
            var list = await _context.SanPham
                .Include(sp => sp.MaLoaiNavigation)
                .Include(sp => sp.NguoiDangNavigation)
                .Where(sp => sp.MaLoai == id)
                .ToListAsync();

            return Ok(list);
        }


    }

}
