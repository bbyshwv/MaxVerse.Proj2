using MaxVerse.API.Models.Base;
using MaxVerse.API.Models.Orders;
using System.ComponentModel.DataAnnotations;

namespace MaxVerse.API.Models.Promotions;

public class Promotion : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Priority { get; set; }

    public bool IsActive { get; set; } = true;

    //---------------- Navigation ----------------//

    public ICollection<PromotionCategory> PromotionCategories
        = new List<PromotionCategory>();

    public ICollection<PromotionBrand> PromotionBrands
        = new List<PromotionBrand>();

    public ICollection<PromotionProduct> PromotionProducts
        = new List<PromotionProduct>();
}