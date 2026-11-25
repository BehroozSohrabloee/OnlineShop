
using MediatR;
using Microsoft.AspNetCore.Http;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.UploadProductImage;

public sealed record UploadProductImageCommand(
    Guid ProductId,
    Guid? ProductVariantId,
    IFormFile File,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder
) : IRequest<Result<UploadProductImageResponse>>;
