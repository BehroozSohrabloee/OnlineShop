using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.GetProducts;

public sealed class GetProductsValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.SearchTerm)
            .MaximumLength(200);

        RuleFor(x => x.SortBy)
            .Must(x => new[]
            {
                "CreatedAt",
                "Name",
                "Price"
            }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sort field.");
    }
}