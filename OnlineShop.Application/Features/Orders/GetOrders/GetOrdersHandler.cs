
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.Orders.GetOrders;

public class GetOrdersHandler    : IRequestHandler<GetOrdersQuery, GetOrdersResponse>
{
    private readonly IApplicationDbContext _context;

    public GetOrdersHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetOrdersResponse> Handle(        GetOrdersQuery request,        CancellationToken cancellationToken)
    {
        // 1. Normalize pagination parameters
        var pageNumber = Math.Max(1, request.PageNumber);

        var pageSize = Math.Clamp(
            request.PageSize,
            1,
            100);

        // 2. Create base query
        var query = _context.Orders
            .AsNoTracking();

        // 3. Get total number of orders
        var totalCount = await query.CountAsync(
            cancellationToken);

        // 4. Calculate total pages
        var totalPages = (int)Math.Ceiling(
            totalCount / (double)pageSize);

        // 5. Get paginated orders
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

                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // 6. Return response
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
