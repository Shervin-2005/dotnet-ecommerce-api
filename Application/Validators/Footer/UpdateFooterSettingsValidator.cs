using Application.DTOs.Footer;
using FluentValidation;

namespace Application.Validators.Footer;

public class UpdateFooterSettingsValidator : AbstractValidator<UpdateFooterSettingsDto>
{
    public UpdateFooterSettingsValidator()
    {
        RuleFor(x => x.BrandName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .Matches(@"^(?:\+98|0098|98|0)?9\d{9}$")
            .WithMessage("Please enter a valid phone number.");

        RuleFor(x => x.LandlinePhoneNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(254);
    }
}