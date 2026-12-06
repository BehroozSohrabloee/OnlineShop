using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.CustomerAddresses.Common;

namespace OnlineShop.Application.Features.CustomerAddresses.UpdateCustomerAddress;

public class UpdateCustomerAddressHandler
    : IRequestHandler<UpdateCustomerAddressCommand, CustomerAddressDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateCustomerAddressHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CustomerAddressDto> Handle(
        UpdateCustomerAddressCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        var address = await _context.CustomerAddresses
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId,
                cancellationToken);

        if (address is null)
            throw new KeyNotFoundException("آدرس موردنظر پیدا نشد.");

        if (request.IsDefault)
        {
            var defaults = await _context.CustomerAddresses
                .Where(x => x.UserId == userId && x.IsDefault && x.Id != address.Id)
                .ToListAsync(cancellationToken);

            foreach (var item in defaults)
                item.IsDefault = false;
        }

        address.Title = request.Title.Trim();
        address.RecipientName = request.RecipientName.Trim();
        address.Mobile = request.Mobile.Trim();
        address.Province = request.Province.Trim();
        address.City = request.City.Trim();
        address.Address = request.Address.Trim();
        address.PostalCode = request.PostalCode.Trim();
        address.IsDefault = request.IsDefault;
        address.UpdatedAt = DateTime.UtcNow;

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