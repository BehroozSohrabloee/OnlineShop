using Microsoft.AspNetCore.Identity;
using OnlineShop.Application.Common.Constants;

namespace OnlineShop.Infrastructure.Identity.Seeding;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles =
        [
            RoleNames.SuperAdmin,
            RoleNames.ProductManager,
            RoleNames.OrderManager,
            RoleNames.Customer
        ];

        foreach (var roleName in roles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var role = new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            };

            var result = await roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(x => x.Description));

                throw new InvalidOperationException($"Could not create role '{roleName}': {errors}");
            }
        }
    }
}