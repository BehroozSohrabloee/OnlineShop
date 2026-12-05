using MediatR;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.RegisterCustomer;

public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand, AuthTokenResponse?>
{
    private readonly IAuthenticationService _authenticationService;

    public RegisterCustomerCommandHandler(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public async Task<AuthTokenResponse?> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        return await _authenticationService.RegisterCustomerAsync(
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.Email,
            request.Password,
            request.IpAddress,
            cancellationToken);
    }
}