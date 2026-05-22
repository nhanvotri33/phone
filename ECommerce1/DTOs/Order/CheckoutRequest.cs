namespace ECommerce1.DTOs.Order
{
    public class CheckoutRequest
    {
        public int? ShippingInfoId { get; set; } // Nếu đã có địa chỉ từ trước
        
        // Nếu tạo địa chỉ mới
        public string RecipientName { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine { get; set; }
        public string Ward { get; set; }
        public string Province { get; set; }

        public string PromotionCode { get; set; } // Mã giảm giá (nếu có)
    }
}
