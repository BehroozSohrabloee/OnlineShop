using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.CustomerAddresses.Common;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.CustomerAddresses.CreateCustomerAddress;

public class CreateCustomerAddressHandler : IRequestHandler<CreateCustomerAddressCommand, CustomerAddressDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateCustomerAddressHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CustomerAddressDto> Handle(CreateCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        var hasDefault = await _context.CustomerAddresses.AnyAsync(x => x.UserId == userId && x.IsDefault, cancellationToken);

        var makeDefault = request.IsDefault || !hasDefault;

        if (makeDefault)
        {
            var currentDefaults = await _context.CustomerAddresses
                .Where(x => x.UserId == userId && x.IsDefault)
                .ToListAsync(cancellationToken);

            foreach (var item in currentDefaults)
                item.IsDefault = false;
        }

        var address = new CustomerAddress
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title.Trim(),
            RecipientName = request.RecipientName.Trim(),
            Mobile = request.Mobile.Trim(),
            Province = request.Province.Trim(),
            City = request.City.Trim(),
            Address = request.Address.Trim(),
            PostalCode = request.PostalCode.Trim(),
            IsDefault = makeDefault,
            CreatedAt = DateTime.UtcNow
        };

        _context.CustomerAddresses.Add(address);

        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerAddressDto
        {
            Id = address.Id,
            Title = address.Title,
            RecipientName = address.RecipientName,
            Mobile = address.Mobile,
            Province = address.Province,
            City = address.City,
            Address = address.Address,
            PostalCode = address.PostalCode,
            IsDefault = address.IsDefault
        };
    }
}