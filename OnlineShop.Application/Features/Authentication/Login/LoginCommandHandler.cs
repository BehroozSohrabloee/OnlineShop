using MediatR;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthTokenResponse?>
{
    private readonly IAuthenticationService _authenticationService;

    public LoginCommandHandler(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public async Task<AuthTokenResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await _authenticationService.LoginAsync(request.Identifier, request.Password, request.IpAddress, cancellationToken);
    }
}