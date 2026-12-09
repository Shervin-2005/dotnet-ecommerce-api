using FluentValidation;
using dotnet_ecommerce_api.Models;

namespace dotnet_ecommerce_api.Validators;

public class AdvertisementFormBaseValidator
    : AbstractValidator<AdvertisementFormBase>
{
    public AdvertisementFormBaseValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Placement)
            .IsInEnum();

        RuleFor(x => x.TargetUrl)
            .MaximumLength(2000)
            .Must(BeValidTargetUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.TargetUrl))
            .WithMessage("Invalid target URL.");

        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt)
            .When(x => x.StartsAt.HasValue && x.EndsAt.HasValue)
            .WithMessage("End date must be later than start date.");
    }

    private static bool BeValidTargetUrl(string? url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return uri.Scheme is "http" or "https";

        return url!.StartsWith('/') && !url.StartsWith("//");
    }
}