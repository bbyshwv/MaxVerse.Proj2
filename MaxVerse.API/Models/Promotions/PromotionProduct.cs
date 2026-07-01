using MaxVerse.API.Models.Products;

namespace MaxVerse.API.Models.Promotions;

public class PromotionProduct
{
    public int PromotionId { get; set; }

    public int ProductId { get; set; }

    //---------------- Navigation ----------------//

    public Promotion Promotion { get; set; } = null!;

    public Product Product { get; set; } = null!;
}