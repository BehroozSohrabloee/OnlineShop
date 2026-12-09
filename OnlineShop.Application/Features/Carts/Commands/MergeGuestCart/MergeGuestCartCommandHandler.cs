
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Carts.Commands.MergeGuestCart;

public class MergeGuestCartCommandHandler
    : IRequestHandler<MergeGuestCartCommand, MergeGuestCartResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public MergeGuestCartCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<MergeGuestCartResponse> Handle(
        MergeGuestCartCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated ||
            !_currentUserService.UserId.HasValue)
        {
            throw new UnauthorizedAccessException(
                "User must be authenticated.");
        }

        if (request.GuestCartId == Guid.Empty)
            throw new ArgumentException("Guest cart ID is invalid.");

        var userId = _currentUserService.UserId.Value;

        var guestCart = await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.ProductVariant)
            .FirstOrDefaultAsync(
                c => c.Id == request.GuestCartId &&
                     c.UserId == null,
                cancellationToken);

        if (guestCart == null)
            throw new InvalidOperationException(
                "Guest cart not found or already merged.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var userCart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(
                    c => c.UserId == userId,
                    cancellationToken);

            if (userCart == null)
            {
                userCart = new Cart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Carts.Add(userCart);
            }

            int mergedCount = 0;
            int skippedCount = 0;

            foreach (var guestItem in guestCart.Items)
            {
                var variant = guestItem.ProductVariant;

                if (!variant.IsActive || variant.StockQuantity <= 0)
                {
                    skippedCount++;
                    continue;
                }

                var existingItem = userCart.Items
                    .FirstOrDefault(
                        x => x.ProductVariantId == guestItem.ProductVariantId);

                var currentQuantity = existingItem?.Quantity ?? 0;

                var finalQuantity = Math.Min(
                    currentQuantity + guestItem.Quantity,
                    variant.StockQuantity);

                if (finalQuantity <= currentQuantity)
                {
                    skippedCount++;
                    continue;
                }

                if (existingItem != null)
                {
                    existingItem.Quantity = finalQuantity;
                }
                else
                {
                    userCart.Items.Add(new CartItem
                    {
                        Id = Guid.NewGuid(),
                        CartId = userCart.Id,
                        ProductVariantId = guestItem.ProductVariantId,
                        Quantity = finalQuantity,
                        AddedAt = DateTime.UtcNow
                    });
                }

                mergedCount++;
            }

            userCart.UpdatedAt = DateTime.UtcNow;

            _context.Carts.Remove(guestCart);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new MergeGuestCartResponse(
                userCart.Id,
                mergedCount,
                skippedCount);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
