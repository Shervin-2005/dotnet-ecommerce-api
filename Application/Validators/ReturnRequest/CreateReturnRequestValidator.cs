using Application.DTOs.ReturnRequest;
using Application.DTOs.ReturnRequest;
using FluentValidation;

namespace Application.Validators.ReturnRequest;

public class CreateReturnRequestValidator
    : AbstractValidator<CreateReturnRequestDto>
{
    public CreateReturnRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0);

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one return item is required.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateReturnRequestItemValidator());

        RuleFor(x => x.Items)
            .Must(items => items
                .Select(x => x.OrderItemId)
                .Distinct()
                .Count() == items.Count)
            .WithMessage("Duplicate order items are not allowed.");
    }
}