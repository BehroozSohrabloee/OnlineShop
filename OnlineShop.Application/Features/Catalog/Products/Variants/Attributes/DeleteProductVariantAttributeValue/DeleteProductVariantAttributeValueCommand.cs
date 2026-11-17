using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.DeleteProductVariantAttributeValue;

public sealed record DeleteProductVariantAttributeValueCommand(
    Guid ProductId,
    Guid ProductVariantId,
    Guid ProductVariantAttributeValueId
) : IRequest<Result>;