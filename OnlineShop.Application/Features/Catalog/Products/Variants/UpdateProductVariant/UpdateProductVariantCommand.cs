using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.UpdateProductVariant;

public sealed record UpdateProductVariantCommand(
    Guid ProductId,
    Guid VariantId,
    string SKU,
    string? Name,
    decimal Price,
    decimal? DiscountPrice,
    int StockQuantity,
    bool IsActive
) : IRequest<Result<Guid>>;