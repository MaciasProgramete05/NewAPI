using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeStoreApi.Data;
using ShoeStoreApi.Models;

namespace ShoeStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/products
        // Supports filtering by brand, size, minPrice, maxPrice, inStock, category and search (name contains)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll([FromQuery] string? brand, [FromQuery] int? size,
            [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool? inStock,
            [FromQuery] int? categoryId, [FromQuery] string? search, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(brand)) query = query.Where(p => p.Brand != null && p.Brand.ToLower() == brand.ToLower());
            if (size.HasValue) query = query.Where(p => p.Size == size.Value);
            if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice.Value);
            if (inStock.HasValue && inStock.Value) query = query.Where(p => p.Stock > 0);
            if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.Name != null && p.Name.ToLower().Contains(search.ToLower()));

            // simple paging
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 200);
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return items;
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product updated)
        {
            if (id != updated.Id) return BadRequest();

            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();

            // update fields
            existing.Name = updated.Name;
            existing.Brand = updated.Brand;
            existing.Size = updated.Size;
            existing.Price = updated.Price;
            existing.Stock = updated.Stock;
            existing.CategoryId = updated.CategoryId;
            existing.ImageUrl = updated.ImageUrl;
            existing.Description = updated.Description;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();

            _db.Products.Remove(existing);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/products/5/adjust-stock
        [HttpPatch("{id}/adjust-stock")]
        public async Task<IActionResult> AdjustStock(int id, [FromBody] int delta)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Stock += delta;
            if (existing.Stock < 0) existing.Stock = 0;

            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
