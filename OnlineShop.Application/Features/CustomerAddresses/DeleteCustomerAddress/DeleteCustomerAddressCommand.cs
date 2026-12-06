using MediatR;

namespace OnlineShop.Application.Features.CustomerAddresses.DeleteCustomerAddress;

public class DeleteCustomerAddressCommand : IRequest
{
    public Guid Id { get; set; }
}