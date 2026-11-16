using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.CreateProductAttributeOption;

public sealed class CreateProductAttributeOptionCommandHandler : IRequestHandler<CreateProductAttributeOptionCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductAttributeOptionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductAttributeOptionCommand request, CancellationToken cancellationToken)
    {
        // Check parent attribute
        var attributeExists = await _context.ProductAttributes
            .AnyAsync(
                x => x.Id == request.ProductAttributeId,
                cancellationToken);

        if (!attributeExists)
        {
            return Result<Guid>.Failure(Error.NotFound("ProductAttribute.NotFound", "Product attribute was not found."));
        }

        var value = request.Value.Trim();

        var normalizedValue = value.ToUpperInvariant();

        // Check duplicate option within the same attribute
        var optionExists = await _context.ProductAttributeOptions
            .AnyAsync(
                x => x.ProductAttributeId == request.ProductAttributeId &&
                     x.Value.ToUpper() == normalizedValue,
                cancellationToken);

        if (optionExists)
        {
            return Result<Guid>.Failure(Error.Conflict("ProductAttributeOption.Duplicate", "This option already exists for the selected attribute."));
        }

        var option = new ProductAttributeOption
        {
            Id = Guid.NewGuid(),
            ProductAttributeId = request.ProductAttributeId,
            Value = value,
            DisplayName = string.IsNullOrWhiteSpace(request.DisplayName)
                ? null
                : request.DisplayName.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        _context.ProductAttributeOptions.Add(option);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(option.Id);
    }
}