using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.AssignProductAttributeValue;

public sealed class AssignProductAttributeValueCommandHandler : IRequestHandler<AssignProductAttributeValueCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public AssignProductAttributeValueCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(AssignProductAttributeValueCommand request, CancellationToken cancellationToken)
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

        // Check attribute
        var attribute = await _context.ProductAttributes
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductAttributeId,
                cancellationToken);

        if (attribute is null)
        {
            return Result<Guid>.Failure(Error.NotFound("ProductAttribute.NotFound", "Product attribute was not found."));
        }

        if (!attribute.IsActive)
        {
            return Result<Guid>.Failure(Error.Conflict("ProductAttribute.Inactive", "This product attribute is inactive."));
        }

        if (attribute.IsVariantAttribute)
        {
            return Result<Guid>.Failure(Error.Conflict("ProductAttribute.IsVariantAttribute", "This attribute must be assigned to a product variant."));
        }

        // Check duplicate assignment
        var alreadyAssigned = await _context.ProductAttributeValues
            .AnyAsync(
                x => x.ProductId == request.ProductId
                  && x.ProductAttributeId == request.ProductAttributeId,
                cancellationToken);

        if (alreadyAssigned)
        {
            return Result<Guid>.Failure(
                Error.Conflict("ProductAttributeValue.AlreadyAssigned", "This attribute has already been assigned to the product."));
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
                    Error.NotFound("ProductAttributeOption.NotFound", "The selected option was not found or is inactive."));
            }
        }

        var attributeValue = new ProductAttributeValue
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            ProductAttributeId = request.ProductAttributeId,
            ProductAttributeOptionId = request.ProductAttributeOptionId,
            CustomValue = request.CustomValue?.Trim()
        };

        _context.ProductAttributeValues.Add(attributeValue);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(attributeValue.Id);
    }
}