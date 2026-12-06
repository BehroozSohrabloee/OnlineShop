using FluentValidation;

namespace OnlineShop.Application.Features.CustomerAddresses.UpdateCustomerAddress;

public class UpdateCustomerAddressValidator
    : AbstractValidator<UpdateCustomerAddressCommand>
{
    public UpdateCustomerAddressValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.RecipientName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Mobile)
            .NotEmpty()
            .Matches(@"^09\d{9}$")
            .WithMessage("شماره موبایل معتبر نیست.");

        RuleFor(x => x.Province)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .Matches(@"^\d{10}$")
            .WithMessage("کد پستی باید ۱۰ رقم باشد.");
    }
}