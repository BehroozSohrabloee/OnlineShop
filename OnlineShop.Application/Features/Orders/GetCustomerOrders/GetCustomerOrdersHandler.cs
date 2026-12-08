using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Orders.GetOrders;

namespace OnlineShop.Application.Features.CustomerOrders.GetCustomerOrders;

public class GetCustomerOrdersHandler : IRequestHandler<GetCustomerOrdersQuery, GetOrdersResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCustomerOrdersHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<GetOrdersResponse> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedAccessException(
                "کاربر احراز هویت نشده است.");

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Orders
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        var totalCount = await query.CountAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)pageSize);

        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new OrderListItemResponse
            {
                Id = x.Id,
                OrderNumber = x.OrderNumber,
                CustomerName = x.CustomerName,
                Mobile = x.Mobile,
                TotalAmount = x.TotalAmount,
                DiscountAmount = x.DiscountAmount,
                ShippingCost = x.ShippingCost,
                PayableAmount = x.PayableAmount,
                Status = x.Status,
                ItemCount = x.Items.Count(),
                CreatedAt = x.CreatedAt,
                PaymentExpiresAt = x.PaymentExpiresAt
            })
            .ToListAsync(cancellationToken);

        return new GetOrdersResponse
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Items = orders
        };
    }
}