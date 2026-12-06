using MediatR;

namespace OnlineShop.Application.Features.CustomerAddresses.SetDefaultCustomerAddress;

public class SetDefaultCustomerAddressCommand : IRequest
{
    public Guid Id { get; set; }
}