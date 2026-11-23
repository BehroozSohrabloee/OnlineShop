
using MediatR;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Commands.UpdateCartItem;

public record UpdateCartItemCommand(
    Guid CartId,
    Guid CartItemId,
    int Quantity
) : IRequest<CartDto?>;
