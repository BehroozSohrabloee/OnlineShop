
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.CreateOrder;

public class CreateOrderResponse
{
    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public OrderStatus Status { get; set; }

    // Financial Information (Toman)
    public decimal TotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal PayableAmount { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string Mobile { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public string? PostalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    // Order Items
    public List<CreateOrderItemResponse> Items { get; set; } = new();
}


