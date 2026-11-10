using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Categories.UpdateCategory;

public sealed class UpdateCategoryValidator
    : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(180)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$");

        RuleFor(x => x.Description)
            .MaximumLength(1000);

        RuleFor(x => x.ParentCategoryId)
            .Must(id => id == null || id != Guid.Empty)
            .WithMessage("Parent category ID is invalid.");
    }
}