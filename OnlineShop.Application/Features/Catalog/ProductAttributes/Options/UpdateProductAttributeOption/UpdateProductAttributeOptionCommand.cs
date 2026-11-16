using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.UpdateProductAttributeOption;

public sealed record UpdateProductAttributeOptionCommand(
    Guid Id,
    string Value,
    string? DisplayName,
    int DisplayOrder,
    bool IsActive
) : IRequest<Result>;