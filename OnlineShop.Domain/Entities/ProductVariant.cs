
namespace OnlineShop.Domain.Entities;

public class ProductVariant
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string SKU { get; set; } = null!;

    public string? Name { get; set; }

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Navigation Properties

    public Product Product { get; set; } = null!;

    public ICollection<ProductVariantAttributeValue> AttributeValues
    { get; set; } = new List<ProductVariantAttributeValue>();

    public ICollection<ProductImage> Images
    { get; set; } = new List<ProductImage>();
}
