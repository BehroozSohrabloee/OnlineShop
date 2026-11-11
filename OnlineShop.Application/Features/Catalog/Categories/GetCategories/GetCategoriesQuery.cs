using MediatR;
using OnlineShop.Application.Features.Catalog.Categories.Common;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategories;

public sealed record GetCategoriesQuery(
    bool? IsActive = null,
    Guid? ParentCategoryId = null,
    bool IncludeRootCategories = false
) : IRequest<IReadOnlyList<CategoryDto>>;