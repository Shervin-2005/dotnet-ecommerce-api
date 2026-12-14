using Application.DTOs.ReturnRequest;
using FluentValidation;

namespace Application.Validators.ReturnRequest;

public class CreateReturnRequestItemValidator
    : AbstractValidator<CreateReturnRequestItemDto>
{
    public CreateReturnRequestItemValidator()
    {
        RuleFor(x => x.OrderItemId)
            .GreaterThan(0)
            .WithMessage("Order item ID must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Return quantity must be greater than zero.");

        RuleFor(x => x.Reason)
            .IsInEnum()
            .WithMessage("Invalid return reason.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.Images)
            .NotNull()
            .WithMessage("Images cannot be null.")
            .Must(images => images.Count <= 5)
            .WithMessage("You can upload a maximum of 5 images per return item.");

        RuleForEach(x => x.Images)
            .SetValidator(new ReturnRequestImageUploadValidator());
    }
}