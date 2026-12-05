using MediatR;
using OnlineShop.Application.Common.Models.Authentication;

namespace OnlineShop.Application.Features.Authentication.RegisterCustomer;

public class RegisterCustomerCommand : IRequest<AuthTokenResponse?>
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string ConfirmPassword { get; set; } = null!;

    public string? IpAddress { get; set; }

    public string? Email { get; set; }
}