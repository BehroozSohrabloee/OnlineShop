
using MediatR;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Commands.ClearCart;

public record ClearCartCommand(Guid CartId) : IRequest<CartDto?>;
