namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed class ProductVariantImageDto
{
    public Guid Id { get; set; }

    public string ImageUrl { get; set; } = null!;

    public string? AltText { get; set; }

    public bool IsPrimary { get; set; }

    public int DisplayOrder { get; set; }
}