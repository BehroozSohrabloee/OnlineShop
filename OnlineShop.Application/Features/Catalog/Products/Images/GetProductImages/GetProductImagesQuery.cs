using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.GetProductImages;

public sealed record GetProductImagesQuery(
    Guid ProductId,
    Guid? ProductVariantId
) : IRequest<Result<IReadOnlyCollection<ProductImageDto>>>;