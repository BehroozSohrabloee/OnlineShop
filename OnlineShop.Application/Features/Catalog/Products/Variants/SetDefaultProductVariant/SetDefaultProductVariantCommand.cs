using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.SetDefaultProductVariant;

public sealed record SetDefaultProductVariantCommand(
    Guid ProductId,
    Guid VariantId
) : IRequest<Result<Guid>>;