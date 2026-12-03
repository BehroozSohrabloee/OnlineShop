using Microsoft.AspNetCore.Identity;
using OnlineShop.Application.Common.Constants;
using OnlineShop.Infrastructure.Identity.Entities;

namespace OnlineShop.Infrastructure.Identity.Seeding;

public static class SuperAdminSeeder
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager,
        string email="sohrabloee.b@gmail.com",
        string userName= "sohrabloee.b@gmail.com",
        string password="Be101921",
        string firstName="Behrooz",
        string lastName="Sohrabloee")
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "SuperAdmin bootstrap configuration is incomplete.");
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user is not null)
        {
            if (!await userManager.IsInRoleAsync(user, RoleNames.SuperAdmin))
            {
                throw new InvalidOperationException("The configured SuperAdmin email already belongs to another user.");
            }

            return;
        }

        user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException($"Could not create SuperAdmin: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(user, RoleNames.SuperAdmin);

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);

            var errors = string.Join("; ", roleResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException($"Could not assign SuperAdmin role: {errors}");
        }
    }
}