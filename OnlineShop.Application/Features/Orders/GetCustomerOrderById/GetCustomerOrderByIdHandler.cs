using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Orders.GetOrderById;

namespace OnlineShop.Application.Features.CustomerOrders.GetCustomerOrderById;

public class GetCustomerOrderByIdHandler : IRequestHandler<GetCustomerOrderByIdQuery, OrderDetailsResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCustomerOrderByIdHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<OrderDetailsResponse> Handle(GetCustomerOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedAccessException(
                "کاربر احراز هویت نشده است.");

        var order = await _context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId,
                cancellationToken);

        if (order is null)
        {
            throw new NotFoundException(
                $"Order with ID '{request.Id}' was not found.");
        }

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
            PaymentExpiresAt = order.PaymentExpiresAt,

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