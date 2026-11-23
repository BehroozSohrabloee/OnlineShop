
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Carts.DTOs;
using OnlineShop.Application.Features.Carts.Queries.GetCart;

namespace OnlineShop.Application.Features.Carts.Commands.RemoveCartItem;

public class RemoveCartItemCommandHandler : IRequestHandler<RemoveCartItemCommand, CartDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public RemoveCartItemCommandHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<CartDto?> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == request.CartItemId
                     && x.CartId == request.CartId,
                cancellationToken);

        if (item is null)
            return null;

        _context.CartItems.Remove(item);

        var cart = await _context.Carts
            .FirstAsync(
                x => x.Id == request.CartId,
                cancellationToken);

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await _sender.Send(
            new GetCartQuery(request.CartId),
            cancellationToken);
    }
}
