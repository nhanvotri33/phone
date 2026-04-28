namespace ECommerce1.DTOs.ProductVariant
{
    public class ProductVariantRequest
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int TotalStock { get; set; }
        public int ProductId { get; set; }
        public string ImageId { get; set; }
    }
}
