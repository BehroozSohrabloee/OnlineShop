
using MediatR;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Commands.RemoveCartItem;

public record RemoveCartItemCommand(
    Guid CartId,
    Guid CartItemId
) : IRequest<CartDto?>;
