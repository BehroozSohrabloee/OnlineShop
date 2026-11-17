using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;

public sealed class GetProductVariantAttributeValuesQueryHandler : IRequestHandler<GetProductVariantAttributeValuesQuery, Result<List<ProductVariantAttributeValueDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantAttributeValuesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductVariantAttributeValueDto>>> Handle(GetProductVariantAttributeValuesQuery request, CancellationToken cancellationToken)
    {
        var variantExists = await _context.ProductVariants
            .AnyAsync(
                x => x.Id == request.ProductVariantId
                  && x.ProductId == request.ProductId,
                cancellationToken);

        if (!variantExists)
        {
            return Result<List<ProductVariantAttributeValueDto>>.Failure(
                Error.NotFound(
                    "ProductVariant.NotFound",
                    "Product variant was not found."));
        }

        var values = await _context.ProductVariantAttributeValues
            .AsNoTracking()
            .Where(x =>
                x.ProductVariantId == request.ProductVariantId &&
                x.ProductVariant.ProductId == request.ProductId)
            .OrderBy(x => x.ProductAttribute.Name)
            .Select(x => new ProductVariantAttributeValueDto
            {
                Id = x.Id,
                ProductVariantId = x.ProductVariantId,
                ProductAttributeId = x.ProductAttributeId,
                AttributeName = x.ProductAttribute.Name,
                ProductAttributeOptionId = x.ProductAttributeOptionId,
                OptionValue = x.ProductAttributeOption != null
                    ? x.ProductAttributeOption.Value
                    : null,
                OptionDisplayName = x.ProductAttributeOption != null
                    ? x.ProductAttributeOption.DisplayName
                    : null,
                CustomValue = x.CustomValue
            })
            .ToListAsync(cancellationToken);

        return Result<List<ProductVariantAttributeValueDto>>.Success(values);
    }
}