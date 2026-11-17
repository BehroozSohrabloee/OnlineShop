using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.AssignProductAttributeValue;

public sealed record AssignProductAttributeValueCommand(
    Guid ProductId,
    Guid ProductAttributeId,
    Guid? ProductAttributeOptionId,
    string? CustomValue
) : IRequest<Result<Guid>>;