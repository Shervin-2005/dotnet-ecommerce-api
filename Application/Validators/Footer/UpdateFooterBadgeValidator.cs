using Application.DTOs.Footer;
using FluentValidation;

namespace Application.Validators.Footer;

public class UpdateFooterBadgeValidator : AbstractValidator<UpdateFooterBadgeDto>
{
    public UpdateFooterBadgeValidator()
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

        RuleFor(x => x.ImageName)
            .NotEmpty()
            .MaximumLength(255)
            .When(x => x.Image != null);

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .When(x => x.Image != null);
    }
}