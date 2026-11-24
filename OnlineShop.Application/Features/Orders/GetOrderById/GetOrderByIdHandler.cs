
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.Orders.GetOrderById;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDetailsResponse>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDetailsResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Get order with its items
        var order = await _context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        // 2. Check whether order exists
        if (order == null)
        {
            throw new NotFoundException(
                $"Order with ID '{request.Id}' was not found.");
        }

        // 3. Map order to response
        return new OrderDetailsResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,

            CustomerName = order.CustomerName,
            Mobile = order.Mobile,

            ShippingAddress = order.ShippingAddress,
            PostalCode = order.PostalCode,

            TotalAmount = order.TotalAmount,
            DiscountAmount = order.DiscountAmount,
            ShippingCost = order.ShippingCost,
            PayableAmount = order.PayableAmount,

            Status = order.Status,

            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,

            Items = order.Items.Select(item =>
                new OrderItemDetailsResponse
                {
                    ProductVariantId = item.ProductVariantId,

                    ProductName = item.ProductName,
                    VariantName = item.VariantName,
                    SKU = item.SKU,

                    UnitPrice = item.UnitPrice,
                    DiscountPrice = item.DiscountPrice,

                    FinalUnitPrice =
                        item.DiscountPrice ?? item.UnitPrice,

                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice
                })
                .ToList()
        };
    }
}
