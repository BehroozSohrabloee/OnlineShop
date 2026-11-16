using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.DeleteProductAttribute;

public sealed record DeleteProductAttributeCommand(
    Guid Id
) : IRequest<Result>;