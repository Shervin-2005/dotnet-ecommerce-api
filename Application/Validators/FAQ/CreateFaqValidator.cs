using Application.DTOs.FAQ;
using FluentValidation;

namespace Application.Validators.FAQ;

public class CreateFaqValidator : AbstractValidator<CreateFaqDto>
{
    public CreateFaqValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Answer)
            .NotEmpty()
            .MaximumLength(5000);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}