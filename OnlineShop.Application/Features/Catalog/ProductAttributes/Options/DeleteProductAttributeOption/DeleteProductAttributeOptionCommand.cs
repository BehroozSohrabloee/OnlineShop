using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.DeleteProductAttributeOption;

public sealed record DeleteProductAttributeOptionCommand(
    Guid Id
) : IRequest<Result>;