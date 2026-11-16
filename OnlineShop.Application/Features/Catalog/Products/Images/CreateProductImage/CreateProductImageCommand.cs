using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.CreateProductImage;

public sealed record CreateProductImageCommand(
    Guid ProductId,
    Guid? ProductVariantId,
    string ImageUrl,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder
) : IRequest<Result<Guid>>;