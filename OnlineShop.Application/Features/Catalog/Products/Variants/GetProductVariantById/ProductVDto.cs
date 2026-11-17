using OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed class ProductVDto
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string SKU { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<ProductVariantAttValueDto> Attributes { get; set; } = [];

    public List<ProductVariantImageDto> Images { get; set; } = [];
}