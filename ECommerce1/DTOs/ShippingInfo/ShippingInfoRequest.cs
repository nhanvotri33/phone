namespace ECommerce1.DTOs.ShippingInfo
{
    public class ShippingInfoRequest
    {
        public string RecipientName { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine { get; set; }
        public string Ward { get; set; }
        public string Province { get; set; }
        public bool IsDefault { get; set; }
    }
}
