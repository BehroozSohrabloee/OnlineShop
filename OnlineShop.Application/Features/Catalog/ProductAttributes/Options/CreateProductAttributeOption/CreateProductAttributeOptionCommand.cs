using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.CreateProductAttributeOption;

public sealed record CreateProductAttributeOptionCommand(
    Guid ProductAttributeId,
    string Value,
    string? DisplayName,
    int DisplayOrder
) : IRequest<Result<Guid>>;