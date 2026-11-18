using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.GetProductsByCategory;

public sealed record GetProductsByCategoryQuery(
    Guid CategoryId,
    bool IncludeSubcategories = false,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResultWithMore<CategoryProductDto>>>;