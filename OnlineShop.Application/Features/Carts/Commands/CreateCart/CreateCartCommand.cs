
using MediatR;

namespace OnlineShop.Application.Features.Carts.Commands.CreateCart;

public record CreateCartCommand : IRequest<Guid>;
