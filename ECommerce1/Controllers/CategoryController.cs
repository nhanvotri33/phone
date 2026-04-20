using ECommerce.Models;
using ECommerce1.DTOs.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= READ: Ai cũng xem được (Hoặc User) =================
        // GET: api/Category
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    ShopTypeId = c.ShopTypeId,
                    Description = c.Description,
                    IconUrl = c.IconUrl,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound("Không tìm thấy danh mục.");

            return Ok(new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                ShopTypeId = category.ShopTypeId,
                Description = category.Description,
                IconUrl = category.IconUrl,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            });
        }

        // ================= CREATE: Chỉ Admin =================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CategoryRequest request)
        {
            // Kiểm tra ShopTypeId có tồn tại không
            if (!await _context.ShopTypes.AnyAsync(st => st.Id == request.ShopTypeId))
                return BadRequest("ShopType không tồn tại.");

            var newCategory = new Category
            {
                Name = request.Name,
                Slug = request.Slug,
                ShopTypeId = request.ShopTypeId,
                Description = request.Description,
                IconUrl = request.IconUrl,
                MetaTitle = request.MetaTitle,
                MetaDescription = request.MetaDescription,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();

            return Ok("Tạo danh mục thành công.");
        }

        // ================= UPDATE: Chỉ Admin =================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryRequest request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound("Không tìm thấy danh mục.");

            if (!await _context.ShopTypes.AnyAsync(st => st.Id == request.ShopTypeId))
                return BadRequest("ShopType không tồn tại.");

            category.Name = request.Name;
            category.Slug = request.Slug;
            category.ShopTypeId = request.ShopTypeId;
            category.Description = request.Description;
            category.IconUrl = request.IconUrl;
            category.MetaTitle = request.MetaTitle;
            category.MetaDescription = request.MetaDescription;
            category.IsActive = request.IsActive;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật danh mục thành công.");
        }

        // ================= DELETE: Chỉ Admin =================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products) // Kiểm tra xem có Product nào đang dùng không
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Không tìm thấy danh mục.");

            if (category.Products != null && category.Products.Any())
                return BadRequest("Không thể xóa vì danh mục này đang chứa sản phẩm.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok("Xóa danh mục thành công.");
        }
    }
}