using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.UpdateProductVariantAttributeValue;

public sealed record UpdateProductVariantAttributeValueCommand(
    Guid ProductId,
    Guid ProductVariantId,
    Guid ProductVariantAttributeValueId,
    Guid? ProductAttributeOptionId,
    string? CustomValue
) : IRequest<Result>;