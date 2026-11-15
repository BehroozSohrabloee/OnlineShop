using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.AdjustProductVariantStock;

public sealed record AdjustProductVariantStockCommand(
    Guid ProductId,
    Guid VariantId,
    int Quantity,
    string Operation
) : IRequest<Result<int>>;