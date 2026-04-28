using ECommerce.Models;
using ECommerce1.DTOs.ShopType;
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
    public class ShopTypeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShopTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= READ: Ai cũng xem được =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shopTypes = await _context.ShopTypes
                .Select(st => new ShopTypeResponse
                {
                    Id = st.Id,
                    Name = st.Name,
                    Slug = st.Slug,
                    ImageUrl = st.ImageUrl,
                    IsActive = st.IsActive,
                    CreatedAt = st.CreatedAt,
                    UpdatedAt = st.UpdatedAt
                })
                .ToListAsync();

            return Ok(shopTypes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var shopType = await _context.ShopTypes.FindAsync(id);

            if (shopType == null)
                return NotFound("Không tìm thấy loại cửa hàng (ShopType).");

            return Ok(new ShopTypeResponse
            {
                Id = shopType.Id,
                Name = shopType.Name,
                Slug = shopType.Slug,
                ImageUrl = shopType.ImageUrl,
                IsActive = shopType.IsActive,
                CreatedAt = shopType.CreatedAt,
                UpdatedAt = shopType.UpdatedAt
            });
        }

        // ================= CREATE: Chỉ Admin =================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ShopTypeRequest request)
        {
            var newShopType = new ShopType
            {
                Name = request.Name,
                Slug = request.Slug,
                ImageUrl = request.ImageUrl,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ShopTypes.Add(newShopType);
            await _context.SaveChangesAsync();

            return Ok("Tạo loại cửa hàng thành công.");
        }

        // ================= UPDATE: Chỉ Admin =================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ShopTypeRequest request)
        {
            var shopType = await _context.ShopTypes.FindAsync(id);
            if (shopType == null)
                return NotFound("Không tìm thấy loại cửa hàng (ShopType).");

            shopType.Name = request.Name;
            shopType.Slug = request.Slug;
            shopType.ImageUrl = request.ImageUrl;
            shopType.IsActive = request.IsActive;
            shopType.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật loại cửa hàng thành công.");
        }

        // ================= DELETE: Chỉ Admin =================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var shopType = await _context.ShopTypes
                .Include(st => st.Categories) // Kiểm tra Category
                .Include(st => st.Shops)      // Kiểm tra Shop
                .FirstOrDefaultAsync(st => st.Id == id);

            if (shopType == null)
                return NotFound("Không tìm thấy loại cửa hàng (ShopType).");

            if ((shopType.Categories != null && shopType.Categories.Any()) || 
                (shopType.Shops != null && shopType.Shops.Any()))
            {
                return BadRequest("Không thể xóa vì loại cửa hàng này đang chứa danh mục hoặc cửa hàng.");
            }

            _context.ShopTypes.Remove(shopType);
            await _context.SaveChangesAsync();

            return Ok("Xóa loại cửa hàng thành công.");
        }
    }
}
