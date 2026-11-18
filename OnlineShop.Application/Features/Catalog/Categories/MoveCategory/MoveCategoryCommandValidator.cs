using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Categories.MoveCategory;

public sealed class MoveCategoryCommandValidator
    : AbstractValidator<MoveCategoryCommand>
{
    public MoveCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.NewParentCategoryId)
            .Must(x => !x.HasValue || x.Value != Guid.Empty)
            .WithMessage("NewParentCategoryId cannot be empty.");
    }
}