using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Categories.CreateCategory;

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MaximumLength(150);

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Category slug is required.")
            .MaximumLength(180)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug format is invalid.");

        RuleFor(x => x.Description)
            .MaximumLength(1000);

        RuleFor(x => x.ParentCategoryId)
            .Must(id => id == null || id != Guid.Empty)
            .WithMessage("Parent category ID is invalid.");
    }
}