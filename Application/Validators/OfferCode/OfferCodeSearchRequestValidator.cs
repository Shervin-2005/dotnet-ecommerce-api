using Application.DTOs.OfferCode;
using FluentValidation;

namespace Application.Validators.OfferCode;

public class OfferCodeSearchRequestValidator
    : AbstractValidator<OfferCodeSearchRequest>
{
    public OfferCodeSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);

        RuleFor(x => x.MinDiscountPercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.MinDiscountPercentage.HasValue);

        RuleFor(x => x.MaxDiscountPercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.MaxDiscountPercentage.HasValue);

        RuleFor(x => x.MaxDiscountPercentage)
            .GreaterThanOrEqualTo(x => x.MinDiscountPercentage!.Value)
            .When(x =>
                x.MinDiscountPercentage.HasValue &&
                x.MaxDiscountPercentage.HasValue);
    }
}