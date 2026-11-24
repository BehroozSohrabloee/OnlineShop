using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Infrastructure.Persistence.Context;
using OnlineShop.Infrastructure.Payments;
using OnlineShop.Infrastructure.Payments.Configuration;

namespace OnlineShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection is not configured.");
        }

        services.AddDbContext<OnlineShopDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(OnlineShopDbContext).Assembly.FullName);
            });
        });

        services.AddScoped<IApplicationDbContext>(serviceProvider => serviceProvider.GetRequiredService<OnlineShopDbContext>());

        // Payment Gateway
        // services.AddScoped<IPaymentGateway, MockPaymentGateway>();

        var paymentGatewayProvider =    configuration[$"{PaymentGatewayOptions.SectionName}:Provider"];

        if (string.IsNullOrWhiteSpace(paymentGatewayProvider))
        {
            throw new InvalidOperationException(
                "Payment gateway provider is not configured.");
        }

        switch (paymentGatewayProvider.Trim().ToLowerInvariant())
        {
            case "mock":
                services.AddScoped<IPaymentGateway, MockPaymentGateway>();
                break;

            default:
                throw new InvalidOperationException(
                    $"Payment gateway provider '{paymentGatewayProvider}' is not supported.");
        }


        return services;
    }
}