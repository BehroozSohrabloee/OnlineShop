using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Features.Catalog.Categories.CreateCategory;

namespace OnlineShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<CreateCategoryHandler>();

        return services;
    }
}