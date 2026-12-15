
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCartQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CartDto?> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var isAuthenticated = _currentUser.IsAuthenticated;
        var userId = _currentUser.UserId;

        if (isAuthenticated && !userId.HasValue)
            return null;

        var cart = await _context.Carts
            .AsNoTracking()
            .Where(x =>
                x.Id == request.CartId &&
                (isAuthenticated
                    ? x.UserId == userId
                    : x.UserId == null))
            .Select(x => new CartDto
            {
                Id = x.Id,

                Items = x.Items
                    //.Where(item =>
                    //    item.ProductVariant.IsActive &&
                    //    item.ProductVariant.Product.IsActive &&
                    //    item.ProductVariant.StockQuantity > 0)
                    .Select(item => new CartItemDto
                    {
                        Id = item.Id,
                        ProductVariantId = item.ProductVariantId,
                        ProductId = item.ProductVariant.ProductId,
                        ProductName = item.ProductVariant.Product.Name,
                        VariantName = item.ProductVariant.Name,

                        ImageUrl = item.ProductVariant.Images
                            .Where(image => image.IsPrimary)
                            .Select(image => image.ImageUrl)
                            .FirstOrDefault(),

                        Quantity = item.Quantity,

                        StockQuantity = item.ProductVariant.StockQuantity,

                        IsAvailable =
                               item.ProductVariant.IsActive &&
                               item.ProductVariant.Product.IsActive &&
                               item.ProductVariant.StockQuantity > 0,
                   
                        OriginalPrice = item.ProductVariant.Price,

                        UnitPrice = item.ProductVariant.DiscountPrice
                            ?? item.ProductVariant.Price
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return cart;
    }
}
