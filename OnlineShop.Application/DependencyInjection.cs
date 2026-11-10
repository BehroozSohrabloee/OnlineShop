using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Features.Catalog.Categories.CreateCategory;
using OnlineShop.Application.Features.Catalog.Categories.DeleteCategory;
using OnlineShop.Application.Features.Catalog.Categories.GetCategories;
using OnlineShop.Application.Features.Catalog.Categories.GetCategoryById;
using OnlineShop.Application.Features.Catalog.Categories.UpdateCategory;

namespace OnlineShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<GetCategoriesHandler>();
        services.AddScoped<GetCategoryByIdHandler>();
        services.AddScoped<UpdateCategoryHandler>();
        services.AddScoped<DeleteCategoryHandler>();
        return services;
    }
}