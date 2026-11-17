using MediatR;
using OnlineShop.Application.Common.Results;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed record GetProductVariantByIdQuery(
    Guid ProductId,
    Guid ProductVariantId
) : IRequest<Result<ProductVDto>>;