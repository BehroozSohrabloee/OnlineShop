using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDetailsDto>>;