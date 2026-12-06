using MediatR;
using OnlineShop.Application.Features.CustomerAddresses.Common;

namespace OnlineShop.Application.Features.CustomerAddresses.UpdateCustomerAddress;

public class UpdateCustomerAddressCommand : IRequest<CustomerAddressDto>
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string RecipientName { get; set; } = null!;
    public string Mobile { get; set; } = null!;
    public string Province { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public bool IsDefault { get; set; }
}