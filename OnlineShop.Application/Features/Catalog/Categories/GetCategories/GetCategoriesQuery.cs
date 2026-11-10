namespace OnlineShop.Application.Features.Catalog.Categories.GetCategories;

public sealed record GetCategoriesQuery(
    bool? IsActive = null,
    Guid? ParentCategoryId = null,
    bool IncludeRootCategories = false);