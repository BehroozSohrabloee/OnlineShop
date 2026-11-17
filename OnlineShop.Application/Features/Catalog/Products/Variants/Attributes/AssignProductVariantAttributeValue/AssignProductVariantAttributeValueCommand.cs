using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.AssignProductVariantAttributeValue;

public sealed record AssignProductVariantAttributeValueCommand(
    Guid ProductId,
    Guid ProductVariantId,
    Guid ProductAttributeId,
    Guid? ProductAttributeOptionId,
    string? CustomValue
) : IRequest<Result<Guid>>;