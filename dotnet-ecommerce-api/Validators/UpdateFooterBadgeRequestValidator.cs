using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class UpdateFooterBadgeRequestValidator
    : AbstractValidator<UpdateFooterBadgeRequest>
{
    public UpdateFooterBadgeRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.AltText)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.TargetUrl)
            .MaximumLength(1000);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);

        When(x => x.File is not null, () =>
        {
            RuleFor(x => x.File)
                .Must(ImageFileValidator.IsValid)
                .WithMessage(
                    "Invalid image. Upload a valid JPEG, PNG, WebP, or GIF image no larger than 5 MB.");
        });
    }
}