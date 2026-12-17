using Application.DTOs.Product;
using FluentValidation;

namespace Application.Validators.Product;

public class ProductTagSearchRequestValidator
    : AbstractValidator<ProductTagSearchRequest>
{
    public ProductTagSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}