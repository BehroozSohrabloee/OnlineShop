using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

using OnlineShop.Infrastructure.Identity.Entities;

namespace OnlineShop.Infrastructure.Identity.Validators;

public class OptionalEmailUserValidator : IUserValidator<ApplicationUser>
{
    public async Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user)
    {
        var errors = new List<IdentityError>();

        // Username validation
        var userName = await manager.GetUserNameAsync(user);

        if (string.IsNullOrWhiteSpace(userName))
        {
            errors.Add(
                manager.ErrorDescriber.InvalidUserName(userName));
        }
        else
        {
            var allowedCharacters =
                manager.Options.User.AllowedUserNameCharacters;

            if (allowedCharacters is not null &&
                userName.Any(c => !allowedCharacters.Contains(c)))
            {
                errors.Add(
                    manager.ErrorDescriber.InvalidUserName(userName));
            }

            var existingUser =
                await manager.FindByNameAsync(userName);

            if (existingUser is not null &&
                existingUser.Id != user.Id)
            {
                errors.Add(manager.ErrorDescriber.DuplicateUserName(userName));
            }
        }

        // Email validation (optional)
        var email = await manager.GetEmailAsync(user);

        if (!string.IsNullOrWhiteSpace(email))
        {
            if (!new EmailAddressAttribute().IsValid(email))
            {
                errors.Add(manager.ErrorDescriber.InvalidEmail(email));
            }
            else if (manager.Options.User.RequireUniqueEmail)
            {
                var existingUser = await manager.FindByEmailAsync(email);

                if (existingUser is not null &&
                    existingUser.Id != user.Id)
                {
                    errors.Add(
                        manager.ErrorDescriber.DuplicateEmail(email));
                }
            }
        }

        return errors.Count == 0
            ? IdentityResult.Success
            : IdentityResult.Failed(errors.ToArray());
    }
}