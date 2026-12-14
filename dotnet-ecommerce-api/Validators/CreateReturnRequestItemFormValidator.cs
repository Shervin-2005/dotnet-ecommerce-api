using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class CreateReturnRequestItemFormValidator
    : AbstractValidator<CreateReturnRequestItemForm>
{
    public CreateReturnRequestItemFormValidator()
    {
        RuleFor(x => x.OrderItemId)
            .GreaterThan(0)
            .WithMessage("Order item ID must be greater than 0.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.Reason)
            .IsInEnum()
            .WithMessage("Invalid return reason.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.Images)
            .Must(images => images == null || images.Count <= 5)
            .WithMessage("You can upload a maximum of 5 images per return item.");

        RuleForEach(x => x.Images)
            .Must(ImageFileValidator.IsValid)
            .WithMessage(
                "Invalid image. Upload a valid JPEG, PNG, WebP, or GIF image no larger than 5 MB.");
    }
}