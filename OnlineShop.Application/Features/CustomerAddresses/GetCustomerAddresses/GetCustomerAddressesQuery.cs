using MediatR;
using OnlineShop.Application.Features.CustomerAddresses.Common;

namespace OnlineShop.Application.Features.CustomerAddresses.GetCustomerAddresses;

public class GetCustomerAddressesQuery : IRequest<List<CustomerAddressDto>>
{
}