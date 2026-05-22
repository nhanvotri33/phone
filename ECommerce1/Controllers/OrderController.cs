using ECommerce.Models;
using ECommerce1.DTOs.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ECommerce1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= XEM DANH SÁCH ĐƠN HÀNG CỦA TÔI =================
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Include(o => o.ShippingInfo)
                .Include(o => o.Promotion)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderResponse
                {
                    Id = o.Id,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice,
                    CreatedAt = o.CreatedAt,
                    UserId = o.UserId,
                    ShippingInfoId = o.ShippingInfoId,
                    ShippingAddress = o.ShippingInfo != null ? $"{o.ShippingInfo.AddressLine}, {o.ShippingInfo.Ward}, {o.ShippingInfo.Province}" : "",
                    PromotionCode = o.Promotion != null ? o.Promotion.Code : null,
                    Items = o.OrderItems.Select(oi => new OrderItemResponse
                    {
                        Id = oi.Id,
                        VariantId = oi.VariantId,
                        ProductName = oi.ProductVariant.Product.Name,
                        VariantName = oi.ProductVariant.Name,
                        Quantity = oi.Quantity,
                        PriceAtPurchase = oi.PriceAtPurchase
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }

        // ================= ĐẶT HÀNG (CHECKOUT) TỪ GIỎ HÀNG =================
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            // 1. Lấy giỏ hàng
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.ProductVariant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
                return BadRequest("Giỏ hàng của bạn đang trống.");

            // 2. Kiểm tra tồn kho trước khi đặt
            foreach (var item in cart.CartItems)
            {
                if (item.ProductVariant.AvailableStock < item.Quantity)
                    return BadRequest($"Sản phẩm '{item.ProductVariant.Name}' không đủ tồn kho. Vui lòng giảm số lượng.");
            }

            // 3. Tính tổng tiền
            decimal subTotal = cart.CartItems.Sum(ci => ci.Quantity * ci.ProductVariant.Price);
            decimal discountValue = 0;
            Promotion appliedPromotion = null;

            // 4. Áp dụng mã giảm giá (Nếu có)
            if (!string.IsNullOrEmpty(request.PromotionCode))
            {
                appliedPromotion = await _context.Promotions
                    .FirstOrDefaultAsync(p => p.Code == request.PromotionCode && p.IsActive);

                if (appliedPromotion == null)
                    return BadRequest("Mã giảm giá không tồn tại hoặc đã bị khóa.");

                if (DateTime.UtcNow < appliedPromotion.StartDate || DateTime.UtcNow > appliedPromotion.EndDate)
                    return BadRequest("Mã giảm giá đã hết hạn hoặc chưa tới thời gian sử dụng.");

                // Kiểm tra User đã dùng mã này bao giờ chưa 
                // (Tạm thời COMMENT LẠI để bạn có thể test ép mã nhiều lần bằng 1 tài khoản)
                bool hasUsed = await _context.PromotionUsages.AnyAsync(pu => pu.PromotionId == appliedPromotion.Id && pu.UserId == userId);
                if (hasUsed)
                    return BadRequest("Bạn đã sử dụng mã giảm giá này rồi.");

                // Kiểm tra giới hạn số lượng mã đã phát hành
                if (appliedPromotion.UsageLimit > 0 && appliedPromotion.UsedCount >= appliedPromotion.UsageLimit)
                    return BadRequest("Mã giảm giá này đã hết lượt sử dụng.");

                // Tính toán tiền giảm
                if (appliedPromotion.DiscountType.ToUpper() == "PERCENTAGE")
                {
                    discountValue = subTotal * (appliedPromotion.DiscountValue / 100);
                }
                else if (appliedPromotion.DiscountType.ToUpper() == "FIXED_AMOUNT")
                {
                    discountValue = appliedPromotion.DiscountValue;
                }

                // Đảm bảo không giảm quá tổng tiền
                if (discountValue > subTotal) discountValue = subTotal;
            }

            decimal finalPrice = subTotal - discountValue;

            // 5. Xử lý địa chỉ giao hàng (ShippingInfo)
            int shippingInfoId = 0;
            if (request.ShippingInfoId.HasValue && request.ShippingInfoId.Value > 0)
            {
                shippingInfoId = request.ShippingInfoId.Value;
            }
            else
            {
                if (string.IsNullOrEmpty(request.RecipientName) || string.IsNullOrEmpty(request.PhoneNumber) || string.IsNullOrEmpty(request.AddressLine))
                    return BadRequest("Vui lòng cung cấp đầy đủ thông tin giao hàng.");

                var newShipping = new ShippingInfo
                {
                    UserId = userId,
                    RecipientName = request.RecipientName,
                    PhoneNumber = request.PhoneNumber,
                    AddressLine = request.AddressLine,
                    Ward = request.Ward,
                    Province = request.Province,
                    IsDefault = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.ShippingInfos.Add(newShipping);
                await _context.SaveChangesAsync();
                shippingInfoId = newShipping.Id;
            }

            // 6. Tạo đơn hàng (Order)
            var newOrder = new Order
            {
                UserId = userId,
                ShippingInfoId = shippingInfoId,
                PromotionId = appliedPromotion?.Id,
                TotalPrice = finalPrice,
                Status = "Pending", // Đang chờ xác nhận
                CreatedAt = DateTime.UtcNow
            };
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync(); // Lưu để lấy Order.Id

            // 7. Tạo OrderItems và trừ Tồn kho giữ chỗ (ReservedStock)
            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = newOrder.Id,
                    VariantId = item.VariantId,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.ProductVariant.Price
                };
                _context.OrderItems.Add(orderItem);

                // Quan trọng: Tăng ReservedStock lên để giữ hàng cho khách này
                item.ProductVariant.ReservedStock += item.Quantity;
            }

            // 8. Lưu lịch sử dùng mã giảm giá
            if (appliedPromotion != null)
            {
                var usage = new PromotionUsage
                {
                    PromotionId = appliedPromotion.Id,
                    UserId = userId,
                    UsedAt = DateTime.UtcNow
                };
                _context.PromotionUsages.Add(usage);
                
                // Tăng số lượng đã sử dụng của mã giảm giá
                appliedPromotion.UsedCount += 1;
            }

            // 9. Xóa giỏ hàng
            _context.CartItems.RemoveRange(cart.CartItems);

            // 10. Lưu tất cả thay đổi
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đặt hàng thành công!", OrderId = newOrder.Id, TotalPaid = finalPrice });
        }
    }
}
