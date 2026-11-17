using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;

public sealed record GetProductVariantAttributeValuesQuery(
    Guid ProductId,
    Guid ProductVariantId
) : IRequest<Result<List<ProductVariantAttributeValueDto>>>;