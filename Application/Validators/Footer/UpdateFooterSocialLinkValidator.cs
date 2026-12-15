using Application.DTOs.Footer;
using FluentValidation;

namespace Application.Validators.Footer;

public class UpdateFooterSocialLinkValidator
    : AbstractValidator<UpdateFooterSocialLinkDto>
{
    public UpdateFooterSocialLinkValidator()
    {
        RuleFor(x => x.Platform)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Url)
            .NotEmpty()
            .MaximumLength(1000)
            .Must(BeValidUrl)
            .WithMessage("Please provide a valid HTTP or HTTPS URL.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }

    private static bool BeValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp
                   || uri.Scheme == Uri.UriSchemeHttps);
    }
}