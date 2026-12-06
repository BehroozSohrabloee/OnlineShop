using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Infrastructure.Identity.Configuration;
using OnlineShop.Infrastructure.Identity.Entities;
using OnlineShop.Infrastructure.Identity.Services;
using OnlineShop.Infrastructure.Identity.Validators;
using OnlineShop.Infrastructure.Payments;
using OnlineShop.Infrastructure.Payments.Configuration;
using OnlineShop.Infrastructure.Persistence.Context;
using OnlineShop.Infrastructure.Services;
using OnlineShop.Infrastructure.Storage;
using System.Security.Claims;
using ApplicationAuthenticationService = OnlineShop.Application.Common.Interfaces.IAuthenticationService;

namespace OnlineShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DefaultConnection is not configured.");
        }

        // Database
        services.AddDbContext<OnlineShopDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(
                    typeof(OnlineShopDbContext).Assembly.FullName);
            });
        });

        services.AddScoped<IApplicationDbContext>(
            serviceProvider =>
                serviceProvider.GetRequiredService<OnlineShopDbContext>());

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                // Password
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // User
                options.User.RequireUniqueEmail = true;

                // Lockout
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                options.Lockout.MaxFailedAccessAttempts = 5;

                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<OnlineShopDbContext>()
            .AddDefaultTokenProviders();
        services.RemoveAll<IUserValidator<ApplicationUser>>();

        services.AddScoped<IUserValidator<ApplicationUser>, OptionalEmailUserValidator>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<ApplicationAuthenticationService, Identity.Services.AuthenticationService>();

        services.AddScoped<IImageStorageService, LocalImageStorageService>();

        // JWT Authentication
        var jwtOptions = configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>();

        if (jwtOptions is null)
        {
            throw new InvalidOperationException(
                "JWT configuration is missing.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
            string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
            string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
        {
            throw new InvalidOperationException(
                "JWT configuration contains empty values.");
        }

        byte[] secretKey;

        try
        {
            secretKey = Convert.FromBase64String(jwtOptions.SecretKey);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "JWT SecretKey must be a valid Base64 string.");
        }

        if (secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT SecretKey must contain at least 32 bytes.");
        }

        var signingKey = new SymmetricSecurityKey(secretKey);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = signingKey,

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ClockSkew = TimeSpan.FromSeconds(30),

                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };
            });

        services.AddAuthorization();

        ///CurrentUserService
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();


        // Payment Gateway
        var paymentGatewayProvider =
            configuration[$"{PaymentGatewayOptions.SectionName}:Provider"];

        if (string.IsNullOrWhiteSpace(paymentGatewayProvider))
        {
            throw new InvalidOperationException(
                "Payment gateway provider is not configured.");
        }

        switch (paymentGatewayProvider.Trim().ToLowerInvariant())
        {
            case "mock":
                services.AddScoped<MockPaymentGateway>();

                services.AddScoped<IPaymentGateway>(
                    provider => provider.GetRequiredService<MockPaymentGateway>()
                );

                break;

            default:
                throw new InvalidOperationException(
                    $"Payment gateway provider '{paymentGatewayProvider}' is not supported.");
        }

        return services;
    }
}