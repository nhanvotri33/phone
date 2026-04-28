namespace ECommerce1.DTOs.Product
{
    public class ProductRequest
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public int TotalStock { get; set; }
        public bool IsActive { get; set; } = true;
        public int ShopId { get; set; }
        public int CategoryId { get; set; }
        public string ThumbnailImage { get; set; }
        public string MainImage { get; set; }
        public string Images { get; set; }
    }
}
