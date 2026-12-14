using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class CreateReturnRequestFormValidator
    : AbstractValidator<CreateReturnRequestForm>
{
    public CreateReturnRequestFormValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than 0.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one return item is required.");

        RuleFor(x => x.Items)
            .Must(items => items == null ||
                           items.Select(x => x.OrderItemId).Distinct().Count() == items.Count)
            .WithMessage("Duplicate order items are not allowed.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateReturnRequestItemFormValidator());
    }
}