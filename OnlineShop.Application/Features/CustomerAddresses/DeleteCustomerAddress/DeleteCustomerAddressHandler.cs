using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.CustomerAddresses.DeleteCustomerAddress;

public class DeleteCustomerAddressHandler : IRequestHandler<DeleteCustomerAddressCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteCustomerAddressHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        var address = await _context.CustomerAddresses
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId,
                cancellationToken);

        if (address is null)
            throw new KeyNotFoundException("آدرس موردنظر پیدا نشد.");

        var wasDefault = address.IsDefault;

        _context.CustomerAddresses.Remove(address);

        if (wasDefault)
        {
            var nextAddress = await _context.CustomerAddresses
                .Where(x => x.UserId == userId && x.Id != address.Id)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (nextAddress is not null)
            {
                nextAddress.IsDefault = true;
                nextAddress.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}