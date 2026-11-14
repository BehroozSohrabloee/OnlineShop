
using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.CreateProduct;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(220);

        RuleFor(x => x.Description)
            .MaximumLength(4000);

        RuleFor(x => x.ShortDescription)
            .MaximumLength(500);

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Variants)
            .NotNull()
            .NotEmpty()
            .WithMessage("A product must have at least one variant.");

        RuleFor(x => x.Variants)
            .Must(variants =>
                variants != null &&
                variants.Count(x => x.IsDefault) == 1)
            .WithMessage(
                "Exactly one variant must be selected as the default variant.");

        RuleFor(x => x.Variants)
            .Must(variants =>
                variants != null &&
                variants.Select(x => (x.SKU ?? string.Empty).Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == variants.Count)
            .WithMessage("Variant SKUs must be unique.");

        RuleForEach(x => x.Variants).SetValidator(new CreateProductVariantValidator());
    }
}
