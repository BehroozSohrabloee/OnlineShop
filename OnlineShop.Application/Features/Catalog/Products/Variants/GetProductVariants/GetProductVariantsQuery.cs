using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

public sealed record GetProductVariantsQuery(
    Guid ProductId
) : IRequest<Result<List<ProductVariantDto>>>;