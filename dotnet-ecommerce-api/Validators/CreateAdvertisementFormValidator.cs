using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class CreateAdvertisementFormValidator
    : AbstractValidator<CreateAdvertisementRequest>
{
    public CreateAdvertisementFormValidator()
    {
        Include(new AdvertisementFormBaseValidator());

        RuleFor(x => x.Image)
            .NotNull()
            .WithMessage("An image is required.")
            .Must(ImageFileValidator.IsValid)
            .WithMessage(
                "Invalid image. Upload a valid JPEG, PNG, WebP, or GIF image no larger than 5 MB.");
    }
}