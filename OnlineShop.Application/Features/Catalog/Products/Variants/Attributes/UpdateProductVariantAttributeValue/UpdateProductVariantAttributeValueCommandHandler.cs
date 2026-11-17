using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.UpdateProductVariantAttributeValue;

public sealed class UpdateProductVariantAttributeValueCommandHandler    : IRequestHandler<UpdateProductVariantAttributeValueCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductVariantAttributeValueCommandHandler(        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(        UpdateProductVariantAttributeValueCommand request,        CancellationToken cancellationToken)
    {
        var attributeValue = await _context.ProductVariantAttributeValues
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductVariantAttributeValueId
                  && x.ProductVariantId == request.ProductVariantId
                  && x.ProductVariant.ProductId == request.ProductId,
                cancellationToken);

        if (attributeValue is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "ProductVariantAttributeValue.NotFound",
                    "Product variant attribute value was not found."));
        }

        if (request.ProductAttributeOptionId.HasValue)
        {
            var optionExists = await _context.ProductAttributeOptions
                .AnyAsync(
                    x => x.Id == request.ProductAttributeOptionId.Value
                      && x.ProductAttributeId == attributeValue.ProductAttributeId
                      && x.IsActive,
                    cancellationToken);

            if (!optionExists)
            {
                return Result.Failure(
                    Error.NotFound(
                        "ProductAttributeOption.NotFound",
                        "The selected option was not found or is inactive."));
            }
        }

        attributeValue.ProductAttributeOptionId =
            request.ProductAttributeOptionId;

        attributeValue.CustomValue =
            request.CustomValue?.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}