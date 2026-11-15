using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? ShortDescription,
    Guid CategoryId,
    bool IsActive,
    bool IsFeatured
) : IRequest<Result<Guid>>;