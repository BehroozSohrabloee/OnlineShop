
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Carts.Commands.CreateCart;

public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateCartCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(
        CreateCartCommand request,
        CancellationToken cancellationToken)
    {
        var isAuthenticated = _currentUser.IsAuthenticated;
        var userId = _currentUser.UserId;

        if (isAuthenticated && !userId.HasValue)
            throw new InvalidOperationException(
                "Authenticated user ID could not be determined.");

        if (userId.HasValue)
        {
            var existingCartId = await _context.Carts
                .Where(x => x.UserId == userId.Value)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingCartId.HasValue)
                return existingCartId.Value;
        }

        var cart = new Cart
        {
            UserId = isAuthenticated ? userId : null
        };

        await _context.Carts.AddAsync(cart, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return cart.Id;
    }
}
