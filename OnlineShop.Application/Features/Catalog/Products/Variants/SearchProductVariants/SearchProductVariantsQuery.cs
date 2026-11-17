using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.SearchProductVariants;

public sealed record SearchProductVariantsQuery(
    Guid ProductId,
    string? SearchTerm,
    bool? IsActive,
    bool? InStock,
    decimal? MinPrice,
    decimal? MaxPrice,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResultWithMore<ProductVariantDto>>>;