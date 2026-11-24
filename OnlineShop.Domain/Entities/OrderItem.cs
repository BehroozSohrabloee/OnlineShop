namespace OnlineShop.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductVariantId { get; set; }

    // Product Snapshot
    public string ProductName { get; set; } = null!;

    public string VariantName { get; set; } = null!;

    public string SKU { get; set; } = null!;

    // Price Snapshot (Toman)
    public decimal UnitPrice { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    // Navigation Properties
    public Order Order { get; set; } = null!;

    public ProductVariant ProductVariant { get; set; } = null!;
}