
using MediatR;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Commands.AddToCart;

public record AddToCartCommand(
    Guid CartId,
    Guid ProductVariantId,
    int Quantity
) : IRequest<CartDto?>;
