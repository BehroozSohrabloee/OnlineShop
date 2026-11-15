using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.CreateProductVariant;

public sealed record CreateProductVariantCommand(
    Guid ProductId,
    string SKU,
    string? Name,
    decimal Price,
    decimal? DiscountPrice,
    int StockQuantity,
    bool IsDefault,
    bool IsActive
) : IRequest<Result<Guid>>;