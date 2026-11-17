using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed class GetProductVariantByIdQueryHandler : IRequestHandler<GetProductVariantByIdQuery, Result<ProductVDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductVDto>> Handle(GetProductVariantByIdQuery request, CancellationToken cancellationToken)
    {
        var variant = await _context.ProductVariants
            .AsNoTracking()
            .Where(x =>
                x.Id == request.ProductVariantId &&
                x.ProductId == request.ProductId)
            .Select(x => new ProductVDto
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
                    .Select(a => new ProductVariantAttValueDto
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
            .FirstOrDefaultAsync(cancellationToken);

        if (variant is null)
        {
            return Result<ProductVDto>.Failure(
                Error.NotFound(
                    "ProductVariant.NotFound",
                    "Product variant was not found."));
        }

        return Result<ProductVDto>.Success(variant);
    }
}