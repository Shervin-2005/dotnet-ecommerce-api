using Application.DTOs.ReturnRequest;
using FluentValidation;

namespace Application.Validators.ReturnRequest;

public class ReturnRequestSearchRequestValidator
    : AbstractValidator<ReturnRequestSearchRequest>
{
    public ReturnRequestSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Search)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.ReturnNumber)
            .MaximumLength(30)
            .When(x => !string.IsNullOrWhiteSpace(x.ReturnNumber));

        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .When(x => x.OrderId.HasValue);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
    }
}