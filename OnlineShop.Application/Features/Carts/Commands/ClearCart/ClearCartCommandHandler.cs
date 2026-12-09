
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;
using OnlineShop.Application.Features.Carts.Queries.GetCart;

namespace OnlineShop.Application.Features.Carts.Commands.ClearCart;

public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, CartDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ISender _sender;

    public ClearCartCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ISender sender)
    {
        _context = context;
        _currentUser = currentUser;
        _sender = sender;
    }

    public async Task<CartDto?> Handle(
        ClearCartCommand request,
        CancellationToken cancellationToken)
    {
        var isAuthenticated = _currentUser.IsAuthenticated;
        var userId = _currentUser.UserId;

        if (isAuthenticated && !userId.HasValue)
            return null;

        var cart = await _context.Carts
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == request.CartId &&
                     (isAuthenticated
                         ? x.UserId == userId
                         : x.UserId == null),
                cancellationToken);

        if (cart is null)
            return null;

        _context.CartItems.RemoveRange(cart.Items);

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await _sender.Send(
            new GetCartQuery(request.CartId),
            cancellationToken);
    }
}
