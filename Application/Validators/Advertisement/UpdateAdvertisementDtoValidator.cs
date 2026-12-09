using Application.DTOs.Advertisement;
using FluentValidation;

namespace Application.Validators.Advertisement;

public class UpdateAdvertisementDtoValidator
    : AbstractValidator<UpdateAdvertisementDto>
{
    public UpdateAdvertisementDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Placement)
            .IsInEnum();
        
        RuleFor(x => x.Image)
            .NotNull()
            .WithMessage("Advertisement image is required.");

        RuleFor(x => x.ImageName)
            .NotEmpty()
            .WithMessage("Image name is required.")
            .MaximumLength(255)
            .WithMessage("Image name cannot be longer than 255 characters.");

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .WithMessage("Image content type is required.");

        RuleFor(x => x.TargetUrl)
            .MaximumLength(2000)
            .Must(BeValidTargetUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.TargetUrl))
            .WithMessage("Target URL must be a valid HTTP, HTTPS, or relative URL.");

        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt)
            .When(x => x.StartsAt.HasValue && x.EndsAt.HasValue)
            .WithMessage("End date must be later than start date.");
    }

    private static bool BeValidImageUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && uri.Scheme == Uri.UriSchemeHttps;
    }

    private static bool BeValidTargetUrl(string? url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return uri.Scheme is "http" or "https";

        return url!.StartsWith('/') && !url.StartsWith("//");
    }
}