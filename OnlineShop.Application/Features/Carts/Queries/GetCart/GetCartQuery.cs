
using MediatR;
using OnlineShop.Application.Features.Carts.DTOs;

namespace OnlineShop.Application.Features.Carts.Queries.GetCart;

public record GetCartQuery(Guid CartId) : IRequest<CartDto?>;
