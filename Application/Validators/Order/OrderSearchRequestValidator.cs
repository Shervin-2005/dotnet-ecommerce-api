using Application.DTOs.Order;
using FluentValidation;

namespace Application.Validators.Order;

public class OrderSearchRequestValidator : AbstractValidator<OrderSearchRequest>
{
    public OrderSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Search)
            .MaximumLength(100);

        RuleFor(x => x.OrderNumber)
            .MaximumLength(30);
        
        RuleFor(x => x.PostalCode)
            .MaximumLength(20);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("FromDate must be earlier than or equal to ToDate.");

        RuleFor(x => x.MinTotalAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinTotalAmount.HasValue);

        RuleFor(x => x.MaxTotalAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxTotalAmount.HasValue);

        RuleFor(x => x.MinTotalAmount)
            .LessThanOrEqualTo(x => x.MaxTotalAmount!.Value)
            .When(x => x.MinTotalAmount.HasValue && x.MaxTotalAmount.HasValue)
            .WithMessage("MinTotalAmount must be less than or equal to MaxTotalAmount.");
    }
}