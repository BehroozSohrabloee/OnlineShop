using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.DeleteProduct;

public sealed record DeleteProductCommand(
    Guid Id
) : IRequest<Result<Guid>>;