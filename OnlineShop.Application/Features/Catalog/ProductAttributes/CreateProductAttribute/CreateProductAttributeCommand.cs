using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.CreateProductAttribute;

public sealed record CreateProductAttributeCommand(
    string Name,
        string Code,
    bool IsVariantAttribute
) : IRequest<Result<Guid>>;