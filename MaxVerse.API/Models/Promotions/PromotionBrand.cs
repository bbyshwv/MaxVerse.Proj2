using MaxVerse.API.Models.Products;

namespace MaxVerse.API.Models.Promotions;

public class PromotionBrand
{
    public int PromotionId { get; set; }

    public int BrandId { get; set; }

    //---------------- Navigation ----------------//

    public Promotion Promotion { get; set; } = null!;

    public Brand Brand { get; set; } = null!;
}