using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.GetProductById;

public sealed class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Result<ProductDetailsDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductDetailsDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return Result<ProductDetailsDto>.Failure(
                new Error(
                    "Product.InvalidId",
                    "Product ID is invalid."));
        }

        var product = await _context.Products
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new ProductDetailsDto(
                x.Id,
                x.Name,
                x.Slug,
                x.Description,
                x.ShortDescription,
                x.CategoryId,
                x.Category.Name,
                x.IsActive,
                x.IsFeatured,
                x.CreatedAt,
                x.UpdatedAt,

                x.Variants
                    .OrderByDescending(v => v.IsDefault)
                    .ThenBy(v => v.CreatedAt)
                    .Select(v => new ProductVariantDetailsDto(
                        v.Id,
                        v.SKU,
                        v.Name,
                        v.Price,
                        v.DiscountPrice,
                        v.StockQuantity,
                        v.IsDefault,
                        v.IsActive,

                        v.AttributeValues
                            .Select(av => new ProductVariantAttributeDto(
                                av.Id,
                                av.ProductAttributeId,
                                av.ProductAttribute.Name,
                                av.ProductAttributeOptionId,
                                av.CustomValue,
                                av.ProductAttributeOption != null
                                    ? av.ProductAttributeOption.DisplayName
                                    : null
                            ))
                            .ToList(),

                        v.Images
                            .OrderBy(i => i.DisplayOrder)
                            .Select(i => new ProductImageDto(
                                i.Id,
                                i.ImageUrl,
                                i.AltText,
                                i.IsPrimary,
                                i.DisplayOrder
                            ))
                            .ToList()
                    ))
                    .ToList(),

                x.Images
                    .Where(i => i.ProductVariantId == null)
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new ProductImageDto(
                        i.Id,
                        i.ImageUrl,
                        i.AltText,
                        i.IsPrimary,
                        i.DisplayOrder
                    ))
                    .ToList(),

                x.AttributeValues
                    .Select(av => new ProductAttributeDto(
                         av.Id,
                        av.ProductAttributeId,
                        av.ProductAttribute.Name,
                        av.ProductAttributeOptionId,
                        av.CustomValue,
                        av.ProductAttributeOption != null
                            ? av.ProductAttributeOption.DisplayName
                            : null
                    ))
                    .ToList()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            return Result<ProductDetailsDto>.Failure(
                new Error(
                    "Product.NotFound",
                    "Product was not found."));
        }

        return Result<ProductDetailsDto>.Success(product);
    }
}