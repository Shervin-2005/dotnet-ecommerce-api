using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class UpdateAdvertisementFormValidator
    : AbstractValidator<UpdateAdvertisementRequest>
{
    public UpdateAdvertisementFormValidator()
    {
        Include(new AdvertisementFormBaseValidator());

        RuleFor(x => x.Image)
            .Must(ImageFileValidator.IsValid)
            .When(x => x.Image is not null)
            .WithMessage(
                "Invalid image. Upload a valid JPEG, PNG, WebP, or GIF image no larger than 5 MB.");
    }
}