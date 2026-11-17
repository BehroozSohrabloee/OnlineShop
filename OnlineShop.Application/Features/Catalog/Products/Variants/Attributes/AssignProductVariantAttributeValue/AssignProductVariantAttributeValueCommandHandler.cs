using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.AssignProductVariantAttributeValue;

public sealed class AssignProductVariantAttributeValueCommandHandler    : IRequestHandler<AssignProductVariantAttributeValueCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public AssignProductVariantAttributeValueCommandHandler(        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(        AssignProductVariantAttributeValueCommand request,        CancellationToken cancellationToken)
    {
        // Check product
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<Guid>.Failure(
                Error.NotFound(
                    "Product.NotFound",
                    "Product was not found."));
        }

        // Check variant belongs to the product
        var variantExists = await _context.ProductVariants
            .AnyAsync(
                x => x.Id == request.ProductVariantId
                  && x.ProductId == request.ProductId,
                cancellationToken);

        if (!variantExists)
        {
            return Result<Guid>.Failure(
                Error.NotFound(
                    "ProductVariant.NotFound",
                    "Product variant was not found."));
        }

        // Check attribute
        var attribute = await _context.ProductAttributes
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductAttributeId,
                cancellationToken);

        if (attribute is null)
        {
            return Result<Guid>.Failure(
                Error.NotFound(
                    "ProductAttribute.NotFound",
                    "Product attribute was not found."));
        }

        if (!attribute.IsActive)
        {
            return Result<Guid>.Failure(
                Error.Conflict(
                    "ProductAttribute.Inactive",
                    "This product attribute is inactive."));
        }

        if (!attribute.IsVariantAttribute)
        {
            return Result<Guid>.Failure(
                Error.Conflict(
                    "ProductAttribute.NotVariantAttribute",
                    "This attribute must be assigned to the product, not its variant."));
        }

        // Check duplicate assignment
        var alreadyAssigned = await _context.ProductVariantAttributeValues
            .AnyAsync(
                x => x.ProductVariantId == request.ProductVariantId
                  && x.ProductAttributeId == request.ProductAttributeId,
                cancellationToken);

        if (alreadyAssigned)
        {
            return Result<Guid>.Failure(
                Error.Conflict(
                    "ProductVariantAttributeValue.AlreadyAssigned",
                    "This attribute has already been assigned to the product variant."));
        }

        // Validate selected option
        if (request.ProductAttributeOptionId.HasValue)
        {
            var optionExists = await _context.ProductAttributeOptions
                .AnyAsync(
                    x => x.Id == request.ProductAttributeOptionId.Value
                      && x.ProductAttributeId == request.ProductAttributeId
                      && x.IsActive,
                    cancellationToken);

            if (!optionExists)
            {
                return Result<Guid>.Failure(
                    Error.NotFound(
                        "ProductAttributeOption.NotFound",
                        "The selected option was not found or is inactive."));
            }
        }

        var attributeValue = new ProductVariantAttributeValue
        {
            Id = Guid.NewGuid(),
            ProductVariantId = request.ProductVariantId,
            ProductAttributeId = request.ProductAttributeId,
            ProductAttributeOptionId = request.ProductAttributeOptionId,
            CustomValue = request.CustomValue?.Trim()
        };

        _context.ProductVariantAttributeValues.Add(attributeValue);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(attributeValue.Id);
    }
}