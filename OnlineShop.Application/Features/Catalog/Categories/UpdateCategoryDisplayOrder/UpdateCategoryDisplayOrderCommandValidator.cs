using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Categories.UpdateCategoryDisplayOrder;

public sealed class UpdateCategoryDisplayOrderCommandValidator    : AbstractValidator<UpdateCategoryDisplayOrderCommand>
{
    public UpdateCategoryDisplayOrderCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("CategoryId is required.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("DisplayOrder cannot be negative.");
    }
}