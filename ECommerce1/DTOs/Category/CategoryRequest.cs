namespace ECommerce1.DTOs.Category
{
    public class CategoryRequest
    {
        public string Name { get; set; }
        public string Slug { get; set; } 
        public int ShopTypeId { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public bool IsActive { get; set; } = true;
    }
}