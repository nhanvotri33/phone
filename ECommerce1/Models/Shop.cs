using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Models
{
    public class Shop
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        public int ShopTypeId { get; set; }
        [ForeignKey("ShopTypeId")]
        public virtual ShopType ShopType { get; set; }

        public string TaxCode { get; set; }
        public string BusinessLicenseNumber { get; set; }
        public string BusinessLicenseUrl { get; set; }
        public Guid OwnerId { get; set; } 
        public string Address { get; set; }
        public string LogoUrl { get; set; }
        public string BannerImage { get; set; }
        public string CoverImage { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}