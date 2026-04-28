using ECommerce.Models;
using ECommerce1.DTOs.Shop;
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
    public class ShopController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= READ: Ai cũng xem được =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shops = await _context.Shops
                .Select(s => new ShopResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Slug = s.Slug,
                    IsApproved = s.IsApproved,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    ShopTypeId = s.ShopTypeId,
                    TaxCode = s.TaxCode,
                    BusinessLicenseNumber = s.BusinessLicenseNumber,
                    BusinessLicenseUrl = s.BusinessLicenseUrl,
                    OwnerId = s.OwnerId,
                    Address = s.Address,
                    LogoUrl = s.LogoUrl,
                    BannerImage = s.BannerImage,
                    CoverImage = s.CoverImage
                })
                .ToListAsync();

            return Ok(shops);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var shop = await _context.Shops.FindAsync(id);

            if (shop == null)
                return NotFound("Không tìm thấy cửa hàng.");

            return Ok(new ShopResponse
            {
                Id = shop.Id,
                Name = shop.Name,
                Slug = shop.Slug,
                IsApproved = shop.IsApproved,
                CreatedAt = shop.CreatedAt,
                UpdatedAt = shop.UpdatedAt,
                ShopTypeId = shop.ShopTypeId,
                TaxCode = shop.TaxCode,
                BusinessLicenseNumber = shop.BusinessLicenseNumber,
                BusinessLicenseUrl = shop.BusinessLicenseUrl,
                OwnerId = shop.OwnerId,
                Address = shop.Address,
                LogoUrl = shop.LogoUrl,
                BannerImage = shop.BannerImage,
                CoverImage = shop.CoverImage
            });
        }

        // ================= CREATE: Cần đăng nhập =================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ShopRequest request)
        {
            // Kiểm tra ShopTypeId có tồn tại không
            if (!await _context.ShopTypes.AnyAsync(st => st.Id == request.ShopTypeId))
                return BadRequest("ShopType không tồn tại.");

            var newShop = new Shop
            {
                Name = request.Name,
                Slug = request.Slug,
                ShopTypeId = request.ShopTypeId,
                TaxCode = request.TaxCode,
                BusinessLicenseNumber = request.BusinessLicenseNumber,
                BusinessLicenseUrl = request.BusinessLicenseUrl,
                OwnerId = request.OwnerId,
                Address = request.Address,
                LogoUrl = request.LogoUrl,
                BannerImage = request.BannerImage,
                CoverImage = request.CoverImage,
                IsApproved = request.IsApproved, // Thường cái này sẽ do Admin duyệt sau
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Shops.Add(newShop);
            await _context.SaveChangesAsync();

            return Ok("Tạo cửa hàng thành công.");
        }

        // ================= UPDATE: Cần đăng nhập =================
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] ShopRequest request)
        {
            var shop = await _context.Shops.FindAsync(id);
            if (shop == null)
                return NotFound("Không tìm thấy cửa hàng.");

            if (!await _context.ShopTypes.AnyAsync(st => st.Id == request.ShopTypeId))
                return BadRequest("ShopType không tồn tại.");

            shop.Name = request.Name;
            shop.Slug = request.Slug;
            shop.ShopTypeId = request.ShopTypeId;
            shop.TaxCode = request.TaxCode;
            shop.BusinessLicenseNumber = request.BusinessLicenseNumber;
            shop.BusinessLicenseUrl = request.BusinessLicenseUrl;
            shop.OwnerId = request.OwnerId;
            shop.Address = request.Address;
            shop.LogoUrl = request.LogoUrl;
            shop.BannerImage = request.BannerImage;
            shop.CoverImage = request.CoverImage;
            
            // Nếu là Admin thì mới được phép đổi trạng thái IsApproved
            if (User.IsInRole("Admin"))
            {
                shop.IsApproved = request.IsApproved;
            }

            shop.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật cửa hàng thành công.");
        }

        // ================= DELETE: Cần đăng nhập =================
        [HttpDelete("{id}")]
        [Authorize] // Hoặc [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var shop = await _context.Shops
                .Include(s => s.Products) // Kiểm tra xem có Product nào đang dùng không
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shop == null)
                return NotFound("Không tìm thấy cửa hàng.");

            if (shop.Products != null && shop.Products.Any())
                return BadRequest("Không thể xóa vì cửa hàng này đang có sản phẩm.");

            _context.Shops.Remove(shop);
            await _context.SaveChangesAsync();

            return Ok("Xóa cửa hàng thành công.");
        }
    }
}
