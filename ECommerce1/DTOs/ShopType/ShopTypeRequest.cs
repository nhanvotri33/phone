namespace ECommerce1.DTOs.ShopType
{
    public class ShopTypeRequest
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
