using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.CustomerAddresses.SetDefaultCustomerAddress;

public class SetDefaultCustomerAddressHandler : IRequestHandler<SetDefaultCustomerAddressCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public SetDefaultCustomerAddressHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task Handle(SetDefaultCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        var address = await _context.CustomerAddresses
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId,
                cancellationToken);

        if (address is null)
            throw new KeyNotFoundException("آدرس موردنظر پیدا نشد.");

        var addresses = await _context.CustomerAddresses
            .Where(x => x.UserId == userId && x.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var item in addresses)
            item.IsDefault = false;

        address.IsDefault = true;
        address.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }
}