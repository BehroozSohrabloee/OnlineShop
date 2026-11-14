using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.GetProducts;

public sealed record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    Guid? CategoryId = null,
    bool? IsActive = null,
    string SortBy = "CreatedAt",
    bool SortDescending = true
) : IRequest<Result<PagedResult<ProductListItemDto>>>;