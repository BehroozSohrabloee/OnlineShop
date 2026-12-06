using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    // Customer Information
    public string CustomerName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    // Shipping Information
    public string ShippingAddress { get; set; } = null!;

    public string? PostalCode { get; set; }

    // Financial Information (Toman)
    public decimal TotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal PayableAmount { get; set; }

    // Idempotency
    public string? IdempotencyKey { get; set; }

    public DateTime? PaymentExpiresAt { get; set; }

    public Guid? UserId { get; set; }

    // Order Status
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public byte[] RowVersion { get; set; } = null!;
}