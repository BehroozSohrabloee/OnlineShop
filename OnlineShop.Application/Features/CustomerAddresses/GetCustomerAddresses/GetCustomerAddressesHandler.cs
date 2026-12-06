using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.CustomerAddresses.Common;

namespace OnlineShop.Application.Features.CustomerAddresses.GetCustomerAddresses;

public class GetCustomerAddressesHandler
    : IRequestHandler<GetCustomerAddressesQuery, List<CustomerAddressDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCustomerAddressesHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<CustomerAddressDto>> Handle(
        GetCustomerAddressesQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        return await _context.CustomerAddresses
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.IsDefault)
            .ThenByDescending(x => x.CreatedAt)
            .Select(x => new CustomerAddressDto
            {
                Id = x.Id,
                Title = x.Title,
                RecipientName = x.RecipientName,
                Mobile = x.Mobile,
                Province = x.Province,
                City = x.City,
                Address = x.Address,
                PostalCode = x.PostalCode,
                IsDefault = x.IsDefault
            })
            .ToListAsync(cancellationToken);
    }
}