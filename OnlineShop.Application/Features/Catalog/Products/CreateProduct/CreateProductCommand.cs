
using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Slug,
    string? Description,
    string? ShortDescription,
    Guid CategoryId,
    bool IsActive,
    bool IsFeatured,
    IReadOnlyCollection<CreateProductVariantDto> Variants
) : IRequest<Result<Guid>>;

public sealed record CreateProductVariantDto(
    string SKU,
    string? Name,
    decimal Price,
    decimal? DiscountPrice,
    int StockQuantity,
    bool IsDefault,
    bool IsActive
);
