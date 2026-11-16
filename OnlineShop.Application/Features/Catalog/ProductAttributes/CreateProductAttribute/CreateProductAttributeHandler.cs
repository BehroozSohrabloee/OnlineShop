using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.CreateProductAttribute;

public sealed class CreateProductAttributeHandler    : IRequestHandler<CreateProductAttributeCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductAttributeHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(        CreateProductAttributeCommand request,        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var code = request.Code.Trim().ToUpperInvariant();

        var exists = await _context.ProductAttributes
            .AnyAsync(
                x => x.Name.ToLower() == name.ToLower(),
                cancellationToken);

        if (exists)
        {
            return Result<Guid>.Failure(                new Error(                    "ProductAttribute.DuplicateName",                    "An attribute with this name already exists."));
        }

        var attribute = new ProductAttribute
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code=code,
            IsVariantAttribute = request.IsVariantAttribute,
        };

        _context.ProductAttributes.Add(attribute);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(attribute.Id);
    }
}