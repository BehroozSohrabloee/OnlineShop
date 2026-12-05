
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnlineShop.Application.Common.Constants;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Authentication;
using OnlineShop.Infrastructure.Identity.Configuration;
using OnlineShop.Infrastructure.Identity.Entities;
using OnlineShop.Infrastructure.Persistence.Context;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace OnlineShop.Infrastructure.Identity.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly OnlineShopDbContext _dbContext;
    private readonly JwtOptions _jwtOptions;
    private readonly SymmetricSecurityKey _signingKey;

    public AuthenticationService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, OnlineShopDbContext dbContext, IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
        _jwtOptions = jwtOptions.Value;
        _signingKey = new SymmetricSecurityKey(Convert.FromBase64String(_jwtOptions.SecretKey));
    }

    public async Task<AuthTokenResponse?> LoginAsync(string identifier, string password, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(identifier);

        if (user is null)
        {
            user = await _userManager.FindByNameAsync(identifier);
        }

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var passwordResult =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                password,
                lockoutOnFailure: true);

        if (!passwordResult.Succeeded)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        var now = DateTime.UtcNow;

        var accessTokenExpiresAt = now.AddMinutes(
            _jwtOptions.AccessTokenExpirationMinutes);

        var refreshTokenExpiresAt = now.AddDays(
            _jwtOptions.RefreshTokenExpirationDays);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var credentials = new SigningCredentials(
            _signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now,
            expires: accessTokenExpiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var refreshTokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(refreshToken)));

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            CreatedAt = now,
            ExpiresAt = refreshTokenExpiresAt,
            CreatedByIp = ipAddress
        };

        _dbContext.RefreshTokens.Add(refreshTokenEntity);

        user.LastLoginAt = now;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Roles = roles
        };
    }

    public async Task<AuthTokenResponse?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var now = DateTime.UtcNow;

        var oldTokenHash = HashToken(refreshToken);

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                cancellationToken);

        var storedToken = await _dbContext.RefreshTokens
            .Include(x => x.User)
            .SingleOrDefaultAsync(
                x => x.TokenHash == oldTokenHash,
                cancellationToken);

        if (storedToken is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        // Reuse detection:
        // استفاده مجدد از Refresh Token قبلاً باطل‌شده
        if (storedToken.IsRevoked)
        {
            await RevokeAllActiveTokensAsync(
                storedToken.UserId,
                now,
                ipAddress,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        if (storedToken.IsExpired || !storedToken.User.IsActive)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        var user = storedToken.User;

        var roles = await _userManager.GetRolesAsync(user);

        var newRefreshToken = GenerateRefreshToken();
        var newRefreshTokenHash = HashToken(newRefreshToken);

        // فقط یک درخواست می‌تواند توکن قبلی را باطل کند.
        var affectedRows = await _dbContext.RefreshTokens
            .Where(x =>
                x.Id == storedToken.Id &&
                x.RevokedAt == null &&
                x.ExpiresAt > now)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.RevokedAt, now)
                    .SetProperty(x => x.RevokedByIp, ipAddress)
                    .SetProperty(
                        x => x.ReplacedByTokenHash,
                        newRefreshTokenHash),
                cancellationToken);

        if (affectedRows == 0)
        {
            // احتمال استفاده همزمان یا مجدد از توکن قبلی
            await RevokeAllActiveTokensAsync(
                user.Id,
                now,
                ipAddress,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var refreshTokenExpiresAt = now.AddDays(
            _jwtOptions.RefreshTokenExpirationDays);

        var accessToken = GenerateAccessToken(
            user,
            roles,
            now);

        var newTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            CreatedAt = now,
            ExpiresAt = refreshTokenExpiresAt,
            CreatedByIp = ipAddress
        };

        _dbContext.RefreshTokens.Add(newTokenEntity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new AuthTokenResponse
        {
            AccessToken = accessToken.Token,
            RefreshToken = newRefreshToken,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Roles = roles
        };
    }

    private (string Token, DateTime ExpiresAt) GenerateAccessToken(ApplicationUser user, IList<string> roles, DateTime now)
    {
        var expiresAt = now.AddMinutes(
            _jwtOptions.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.UserName ?? string.Empty),
        new(ClaimTypes.Email, user.Email ?? string.Empty),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var credentials = new SigningCredentials(
            _signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        return (token, expiresAt);
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(token)));
    }

    private async Task RevokeAllActiveTokensAsync(Guid userId, DateTime revokedAt, string? ipAddress, CancellationToken cancellationToken)
    {
        await _dbContext.RefreshTokens
            .Where(x =>
                x.UserId == userId &&
                x.RevokedAt == null &&
                x.ExpiresAt > revokedAt)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.RevokedAt, revokedAt)
                    .SetProperty(x => x.RevokedByIp, ipAddress),
                cancellationToken);
    }

    public async Task<AuthTokenResponse?> RegisterCustomerAsync(string firstName, string lastName, string phoneNumber, string email, string password, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var normalizedPhoneNumber = phoneNumber.Trim();

        var existingUser = await _userManager.FindByNameAsync(normalizedPhoneNumber);

        if (existingUser is not null)
            return null;

        existingUser = await _userManager.FindByEmailAsync(normalizedPhoneNumber);

        if (existingUser is not null)
            return null;


        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            UserName = normalizedPhoneNumber,
            PhoneNumber = normalizedPhoneNumber,
            Email = string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException($"Customer registration failed: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(user, RoleNames.Customer);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            var errors = string.Join("; ", roleResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException($"Could not assign Customer role: {errors}");
        }

        return await LoginAsync(normalizedPhoneNumber, password, ipAddress, cancellationToken);
    }
}
