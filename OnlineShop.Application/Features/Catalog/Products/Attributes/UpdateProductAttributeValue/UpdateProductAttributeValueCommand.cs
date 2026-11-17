using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.UpdateProductAttributeValue;

public sealed record UpdateProductAttributeValueCommand(
    Guid ProductId,
    Guid ProductAttributeValueId,
    Guid? ProductAttributeOptionId,
    string? CustomValue
) : IRequest<Result>;