using MaxVerse.API.Models.Base;
using System.ComponentModel.DataAnnotations;
using MaxVerse.API.Models.Promotions;

namespace MaxVerse.API.Models.Products;

public class Brand : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string BrandName { get; set; } = string.Empty;

    public string? LogoUrl { get; set; }

    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
    public ICollection<PromotionBrand> PromotionBrands { get; set; }
    = new List<PromotionBrand>();
}