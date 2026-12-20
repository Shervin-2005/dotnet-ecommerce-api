using Application.DTOs.UserAndAuth;
using FluentValidation;

namespace Application.Validators.UserAndAuth;

public class RequestEmailVerificationDtoValidator : AbstractValidator<RequestEmailVerificationDto>
{
    public RequestEmailVerificationDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(254);
    }
}