
using MediatR;

namespace OnlineShop.Application.Features.Orders.CreateOrder;

public class CreateOrderCommand : IRequest<CreateOrderResponse>
{
    public Guid CartId { get; set; }

    // Customer Information
    public string CustomerName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    // Shipping Information
    public string ShippingAddress { get; set; } = null!;

    public string? PostalCode { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;
}
