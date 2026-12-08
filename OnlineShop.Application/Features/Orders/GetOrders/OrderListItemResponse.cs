
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.GetOrders;

public class OrderListItemResponse
{
    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public DateTime? PaymentExpiresAt { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal PayableAmount { get; set; }

    public OrderStatus Status { get; set; }

    public int ItemCount { get; set; }

    public DateTime CreatedAt { get; set; }
}
