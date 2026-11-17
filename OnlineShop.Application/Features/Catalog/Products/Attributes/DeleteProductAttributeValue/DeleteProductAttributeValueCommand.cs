using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.DeleteProductAttributeValue;

public sealed record DeleteProductAttributeValueCommand(
    Guid ProductId,
    Guid ProductAttributeValueId
) : IRequest<Result>;