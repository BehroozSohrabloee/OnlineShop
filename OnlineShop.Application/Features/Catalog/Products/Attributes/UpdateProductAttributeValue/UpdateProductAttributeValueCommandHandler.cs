using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.UpdateProductAttributeValue;

public sealed class UpdateProductAttributeValueCommandHandler : IRequestHandler<UpdateProductAttributeValueCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductAttributeValueCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateProductAttributeValueCommand request, CancellationToken cancellationToken)
    {
        // Find existing product attribute value
        var attributeValue = await _context.ProductAttributeValues
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductAttributeValueId
                  && x.ProductId == request.ProductId,
                cancellationToken);

        if (attributeValue is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "ProductAttributeValue.NotFound",
                    "Product attribute value was not found."));
        }

        // Validate selected option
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

        // Update value
        attributeValue.ProductAttributeOptionId =
            request.ProductAttributeOptionId;

        attributeValue.CustomValue =
            request.CustomValue?.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}