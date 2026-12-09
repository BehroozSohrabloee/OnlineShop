using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

namespace OnlineShop.Application.Features.Catalog.Categories.GetProductsByCategory;

public sealed class CategoryProductDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? ShortDescription { get; set; }

    public bool IsActive { get; set; }

    public bool IsFeatured { get; set; }
    
    public string? PrimaryImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<ProductVarDto> Variants { get; set; } = [];
}