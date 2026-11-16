using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.UpdateProductImage;

public sealed record UpdateProductImageCommand(
    Guid ProductId,
    Guid ImageId,
    string ImageUrl,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder
) : IRequest<Result<Guid>>;