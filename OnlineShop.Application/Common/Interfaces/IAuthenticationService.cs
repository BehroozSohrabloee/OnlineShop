using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Common.Interfaces;

public interface IAuthenticationService
{
    Task<AuthTokenResponse?> LoginAsync(string identifier, string password, string? ipAddress, CancellationToken cancellationToken = default);

    Task<AuthTokenResponse?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken = default);

    Task<AuthTokenResponse?> RegisterCustomerAsync(string firstName, string lastName, string phoneNumber, string? email, string password, string? ipAddress, CancellationToken cancellationToken = default);
}