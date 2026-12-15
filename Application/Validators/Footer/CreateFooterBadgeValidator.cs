using Application.DTOs.Footer;
using FluentValidation;

namespace Application.Validators.Footer;

public class CreateFooterBadgeValidator : AbstractValidator<CreateFooterBadgeDto>
{
    public CreateFooterBadgeValidator()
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

        RuleFor(x => x.Image)
            .NotNull();

        RuleFor(x => x.ImageName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.ContentType)
            .NotEmpty();
    }
}