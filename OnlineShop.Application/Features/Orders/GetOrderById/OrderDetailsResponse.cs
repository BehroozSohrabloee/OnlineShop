
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.GetOrderById;

public class OrderDetailsResponse
{
    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    // Customer Information
    public string CustomerName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    // Shipping Information
    public string ShippingAddress { get; set; } = null!;

    public string? PostalCode { get; set; }

    // Financial Information
    public decimal TotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal PayableAmount { get; set; }

    public DateTime? PaymentExpiresAt { get; set; }

    // Order Status
    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Order Items
    public List<OrderItemDetailsResponse> Items { get; set; } = new();
}
