
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;
using OnlineShop.Application.Features.Carts.Queries.GetCart;

namespace OnlineShop.Application.Features.Carts.Commands.AddToCart;

public class AddToCartCommandHandler
    : IRequestHandler<AddToCartCommand, CartDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ISender _sender;

    public AddToCartCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ISender sender)
    {
        _context = context;
        _currentUser = currentUser;
        _sender = sender;
    }

    public async Task<CartDto?> Handle(
        AddToCartCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        var isAuthenticated = _currentUser.IsAuthenticated;
        var userId = _currentUser.UserId;

        if (isAuthenticated && !userId.HasValue)
            return null;

        var cart = await _context.Carts
            .FirstOrDefaultAsync(
                x => x.Id == request.CartId &&
                     (isAuthenticated
                         ? x.UserId == userId
                         : x.UserId == null),
                cancellationToken);

        if (cart is null)
            return null;

        var variant = await _context.ProductVariants
            .Include(x => x.Product)
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductVariantId &&
                     x.IsActive &&
                     x.Product.IsActive,
                cancellationToken);

        if (variant is null)
            throw new InvalidOperationException(
                "Product variant is not available.");

        if (variant.StockQuantity <= 0)
            throw new InvalidOperationException(
                "Product is out of stock.");

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(
                x => x.CartId == request.CartId &&
                     x.ProductVariantId == request.ProductVariantId,
                cancellationToken);

        var currentQuantity = existingItem?.Quantity ?? 0;

        var newQuantity = currentQuantity + request.Quantity;

        if (newQuantity > variant.StockQuantity)
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        if (existingItem is not null)
        {
            existingItem.Quantity = newQuantity;
        }
        else
        {
            await _context.CartItems.AddAsync(
                new Domain.Entities.CartItem
                {
                    CartId = request.CartId,
                    ProductVariantId = request.ProductVariantId,
                    Quantity = request.Quantity
                },
                cancellationToken);
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await _sender.Send(
            new GetCartQuery(request.CartId),
            cancellationToken);
    }
}
