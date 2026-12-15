
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;
using OnlineShop.Application.Features.Carts.Queries.GetCart;

namespace OnlineShop.Application.Features.Carts.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler
    : IRequestHandler<UpdateCartItemCommand, CartDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ISender _sender;

    public UpdateCartItemCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ISender sender)
    {
        _context = context;
        _currentUser = currentUser;
        _sender = sender;
    }

    public async Task<CartDto?> Handle(
        UpdateCartItemCommand request,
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

        var item = await _context.CartItems
            .Include(x => x.ProductVariant)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(
                x => x.Id == request.CartItemId &&
                     x.CartId == request.CartId,
                cancellationToken);

        if (item is null)
            return null;

        var currentQuantity = item.Quantity;
        var requestedQuantity = request.Quantity;

        var isAvailable =
            item.ProductVariant.IsActive &&
            item.ProductVariant.Product.IsActive &&
            item.ProductVariant.StockQuantity > 0;

        // اگر تعداد درخواستی بیشتر از تعداد فعلی باشد،
        // افزایش تعداد محسوب می‌شود.
        if (requestedQuantity > currentQuantity)
        {
            if (!isAvailable)
            {
                throw new InvalidOperationException(
                    "Product variant is not available.");
            }

            if (requestedQuantity > item.ProductVariant.StockQuantity)
            {
                throw new InvalidOperationException(
                    "Requested quantity exceeds available stock.");
            }
        }

        // کاهش تعداد حتی برای کالای ناموجود مجاز است.
        item.Quantity = requestedQuantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await _sender.Send(
            new GetCartQuery(request.CartId),
            cancellationToken);
    }
}
