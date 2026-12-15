using Application.DTOs.Brand;
using FluentValidation;

namespace Application.Validators.Brand;

public class BrandSearchRequestValidator : AbstractValidator<BrandSearchRequest>
{
    public BrandSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.BrandGroupId)
            .GreaterThan(0)
            .When(x => x.BrandGroupId.HasValue);
    }
}