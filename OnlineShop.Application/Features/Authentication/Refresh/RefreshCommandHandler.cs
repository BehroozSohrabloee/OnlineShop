using MediatR;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.Refresh;

public class RefreshCommandHandler : IRequestHandler<RefreshCommand, AuthTokenResponse?>
{
    private readonly IAuthenticationService _authenticationService;

    public RefreshCommandHandler(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public async Task<AuthTokenResponse?> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        return await _authenticationService.RefreshAsync(
            request.RefreshToken,
            request.IpAddress,
            cancellationToken);
    }
}