using MediatR;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.Refresh;

public class RefreshCommand : IRequest<AuthTokenResponse?>
{
    public string RefreshToken { get; set; } = null!;

    public string? IpAddress { get; set; }
}