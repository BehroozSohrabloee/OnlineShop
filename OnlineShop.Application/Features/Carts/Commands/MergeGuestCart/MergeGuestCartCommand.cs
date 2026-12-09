
using MediatR;

namespace OnlineShop.Application.Features.Carts.Commands.MergeGuestCart;

public record MergeGuestCartCommand(Guid GuestCartId)
    : IRequest<MergeGuestCartResponse>;

public record MergeGuestCartResponse(
    Guid CartId,
    int MergedItemsCount,
    int SkippedItemsCount);
