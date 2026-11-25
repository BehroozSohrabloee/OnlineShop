using MediatR;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.Login;

public class LoginCommand : IRequest<AuthTokenResponse?>
{
    public string Identifier { get; set; } = null!;

    public string Password { get; set; } = null!;
    
    public string? IpAddress { get; set; }
}