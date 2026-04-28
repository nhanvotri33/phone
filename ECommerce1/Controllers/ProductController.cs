using ECommerce.Models;
using ECommerce1.DTOs.Product;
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
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= READ: Ai cũng xem được =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    TotalStock = p.TotalStock,
                    ReservedStock = p.ReservedStock,
                    AvailableStock = p.AvailableStock,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    ShopId = p.ShopId,
                    CategoryId = p.CategoryId,
                    ThumbnailImage = p.ThumbnailImage,
                    MainImage = p.MainImage,
                    Images = p.Images
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Không tìm thấy sản phẩm.");

            return Ok(new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                Description = product.Description,
                BasePrice = product.BasePrice,
                TotalStock = product.TotalStock,
                ReservedStock = product.ReservedStock,
                AvailableStock = product.AvailableStock,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                ShopId = product.ShopId,
                CategoryId = product.CategoryId,
                ThumbnailImage = product.ThumbnailImage,
                MainImage = product.MainImage,
                Images = product.Images
            });
        }

        // ================= CREATE: Cần đăng nhập =================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ProductRequest request)
        {
            // Kiểm tra Shop có tồn tại không
            if (!await _context.Shops.AnyAsync(s => s.Id == request.ShopId))
                return BadRequest("Shop không tồn tại.");

            // Kiểm tra Category có tồn tại không
            if (!await _context.Categories.AnyAsync(c => c.Id == request.CategoryId))
                return BadRequest("Category không tồn tại.");

            var newProduct = new Product
            {
                Name = request.Name,
                Slug = request.Slug,
                Description = request.Description,
                BasePrice = request.BasePrice,
                TotalStock = request.TotalStock,
                ReservedStock = 0, // Mới tạo chưa có ai đặt hàng
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ShopId = request.ShopId,
                CategoryId = request.CategoryId,
                ThumbnailImage = request.ThumbnailImage,
                MainImage = request.MainImage,
                Images = request.Images
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return Ok("Tạo sản phẩm thành công.");
        }

        // ================= UPDATE: Cần đăng nhập =================
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] ProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound("Không tìm thấy sản phẩm.");

            if (!await _context.Shops.AnyAsync(s => s.Id == request.ShopId))
                return BadRequest("Shop không tồn tại.");

            if (!await _context.Categories.AnyAsync(c => c.Id == request.CategoryId))
                return BadRequest("Category không tồn tại.");

            product.Name = request.Name;
            product.Slug = request.Slug;
            product.Description = request.Description;
            product.BasePrice = request.BasePrice;
            
            // Cập nhật tồn kho (Trong thực tế nên dùng 1 API riêng cho Quản lý Tồn kho + Ghi Log)
            product.TotalStock = request.TotalStock;

            product.IsActive = request.IsActive;
            product.ShopId = request.ShopId;
            product.CategoryId = request.CategoryId;
            product.ThumbnailImage = request.ThumbnailImage;
            product.MainImage = request.MainImage;
            product.Images = request.Images;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật sản phẩm thành công.");
        }

        // ================= DELETE: Cần đăng nhập =================
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Không tìm thấy sản phẩm.");

            // Đối với E-Commerce, KHÔNG NÊN xóa cứng Product vì nó liên quan đến Lịch sử Đơn hàng, Variant, Tồn kho.
            // Xóa cứng sẽ làm hỏng dữ liệu báo cáo.
            // Giải pháp tốt nhất là Xóa Mềm (Soft Delete) -> Đổi IsActive = false

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            
            // Tạm thời comment code xóa cứng lại để bảo toàn dữ liệu
            // _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return Ok("Xóa sản phẩm thành công (Sản phẩm đã được ẩn / Xóa mềm).");
        }
    }
}
