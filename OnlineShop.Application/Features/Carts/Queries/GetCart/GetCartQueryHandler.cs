
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCartQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartDto?> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Where(x => x.Id == request.CartId)
            .Select(x => new CartDto
            {
                Id = x.Id,

                Items = x.Items.Select(item => new CartItemDto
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

                    OriginalPrice = item.ProductVariant.Price,

                    UnitPrice = item.ProductVariant.DiscountPrice
                        ?? item.ProductVariant.Price
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return cart;
    }
}
