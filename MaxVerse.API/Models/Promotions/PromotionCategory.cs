using MaxVerse.API.Models.Products;

namespace MaxVerse.API.Models.Promotions;

public class PromotionCategory
{
    public int PromotionId { get; set; }

    public int CategoryId { get; set; }

    //---------------- Navigation ----------------//

    public Promotion Promotion { get; set; } = null!;

    public ProductCategory Category { get; set; } = null!;
}