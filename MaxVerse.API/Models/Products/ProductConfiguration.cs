namespace MaxVerse.API.Models.Products;

public class ProductConfiguration
{
    public int ProductItemId { get; set; }

    public int VariationOptionId { get; set; }

    public ProductItem ProductItem { get; set; } = null!;

    public VariationOption VariationOption { get; set; } = null!;
}