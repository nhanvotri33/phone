using System;
using System.Collections.Generic;

namespace ECommerce1.DTOs.Order
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid UserId { get; set; }
        public int ShippingInfoId { get; set; }
        public string ShippingAddress { get; set; }
        public string PromotionCode { get; set; }
        public decimal DiscountApplied { get; set; } // Số tiền được giảm giá
        public List<OrderItemResponse> Items { get; set; } = new List<OrderItemResponse>();
    }
}
