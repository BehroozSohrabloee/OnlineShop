namespace OnlineShop.Application.Features.Catalog.Categories.GetProductsByCategory;

public sealed class ProductVarDto
{
    public Guid Id { get; set; }

    public string SKU { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public bool IsDefault { get; set; }
}