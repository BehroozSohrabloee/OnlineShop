using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

public sealed class GetProductVariantsQueryHandler    : IRequestHandler<GetProductVariantsQuery, Result<List<ProductVariantDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductVariantDto>>> Handle(        GetProductVariantsQuery request,        CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<List<ProductVariantDto>>.Failure(
                Error.NotFound(
                    "Product.NotFound",
                    "Product was not found."));
        }

        var variants = await _context.ProductVariants
            .AsNoTracking()
            .Where(x => x.ProductId == request.ProductId)
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.CreatedAt)
            .Select(x => new ProductVariantDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                SKU = x.SKU,
                Name = x.Name,
                Price = x.Price,
                DiscountPrice = x.DiscountPrice,
                StockQuantity = x.StockQuantity,
                IsDefault = x.IsDefault,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,

                Attributes = x.AttributeValues
                    .OrderBy(a => a.ProductAttribute.Name)
                    .Select(a => new ProductVariantAValueDto
                    {
                        Id = a.Id,
                        ProductAttributeId = a.ProductAttributeId,
                        AttributeName = a.ProductAttribute.Name,
                        ProductAttributeOptionId = a.ProductAttributeOptionId,
                        OptionValue = a.ProductAttributeOption != null
                            ? a.ProductAttributeOption.Value
                            : null,
                        OptionDisplayName = a.ProductAttributeOption != null
                            ? a.ProductAttributeOption.DisplayName
                            : null,
                        CustomValue = a.CustomValue
                    })
                    .ToList(),

                Images = x.Images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.DisplayOrder)
                    .Select(i => new ProductVariantImageDto
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl,
                        AltText = i.AltText,
                        IsPrimary = i.IsPrimary,
                        DisplayOrder = i.DisplayOrder
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return Result<List<ProductVariantDto>>.Success(variants);
    }
}