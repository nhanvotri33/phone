using ECommerce.Models;
using ECommerce1.DTOs.ProductVariant;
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
    public class ProductVariantController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductVariantController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= READ: Lấy danh sách =================
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? productId)
        {
            var query = _context.ProductVariants.AsQueryable();

            // Cho phép lọc Variant theo ID Sản phẩm gốc (Ví dụ: Lấy tất cả màu của iPhone 15)
            if (productId.HasValue)
            {
                query = query.Where(pv => pv.ProductId == productId.Value);
            }

            var variants = await query
                .Select(pv => new ProductVariantResponse
                {
                    Id = pv.Id,
                    Name = pv.Name,
                    Price = pv.Price,
                    TotalStock = pv.TotalStock,
                    ReservedStock = pv.ReservedStock,
                    AvailableStock = pv.AvailableStock,
                    CreatedAt = pv.CreatedAt,
                    UpdatedAt = pv.UpdatedAt,
                    ProductId = pv.ProductId,
                    ImageId = pv.ImageId
                })
                .ToListAsync();

            return Ok(variants);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pv = await _context.ProductVariants.FindAsync(id);

            if (pv == null)
                return NotFound("Không tìm thấy biến thể (Variant) này.");

            return Ok(new ProductVariantResponse
            {
                Id = pv.Id,
                Name = pv.Name,
                Price = pv.Price,
                TotalStock = pv.TotalStock,
                ReservedStock = pv.ReservedStock,
                AvailableStock = pv.AvailableStock,
                CreatedAt = pv.CreatedAt,
                UpdatedAt = pv.UpdatedAt,
                ProductId = pv.ProductId,
                ImageId = pv.ImageId
            });
        }

        // ================= CREATE: Cần đăng nhập =================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ProductVariantRequest request)
        {
            // Kiểm tra Product gốc có tồn tại không
            if (!await _context.Products.AnyAsync(p => p.Id == request.ProductId))
                return BadRequest("Sản phẩm gốc (ProductId) không tồn tại.");

            var newVariant = new ProductVariant
            {
                Name = request.Name,
                Price = request.Price,
                TotalStock = request.TotalStock,
                ReservedStock = 0, // Mới tạo thì chưa có ai mua
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ProductId = request.ProductId,
                ImageId = request.ImageId
            };

            _context.ProductVariants.Add(newVariant);
            await _context.SaveChangesAsync();

            return Ok("Tạo biến thể sản phẩm thành công.");
        }

        // ================= UPDATE: Cần đăng nhập =================
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] ProductVariantRequest request)
        {
            var variant = await _context.ProductVariants.FindAsync(id);
            if (variant == null)
                return NotFound("Không tìm thấy biến thể sản phẩm.");

            if (variant.ProductId != request.ProductId)
            {
                if (!await _context.Products.AnyAsync(p => p.Id == request.ProductId))
                    return BadRequest("Sản phẩm gốc (ProductId) không tồn tại.");
            }

            variant.Name = request.Name;
            variant.Price = request.Price;
            
            // Tương tự, nếu quản lý kho phức tạp thì Update Stock nên dùng API riêng
            variant.TotalStock = request.TotalStock;
            
            variant.ProductId = request.ProductId;
            variant.ImageId = request.ImageId;
            variant.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật biến thể sản phẩm thành công.");
        }

        // ================= DELETE: Cần đăng nhập =================
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var variant = await _context.ProductVariants
                .Include(pv => pv.OrderItems) // Kiểm tra xem Variant này đã có người mua chưa
                .FirstOrDefaultAsync(pv => pv.Id == id);

            if (variant == null)
                return NotFound("Không tìm thấy biến thể sản phẩm.");

            if (variant.OrderItems != null && variant.OrderItems.Any())
                return BadRequest("Không thể xóa biến thể này vì đã nằm trong lịch sử đơn hàng của khách.");

            _context.ProductVariants.Remove(variant);
            await _context.SaveChangesAsync();

            return Ok("Xóa biến thể sản phẩm thành công.");
        }
    }
}
