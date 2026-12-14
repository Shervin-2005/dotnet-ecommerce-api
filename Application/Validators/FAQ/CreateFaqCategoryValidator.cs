using Application.DTOs.FAQ;
using FluentValidation;

namespace Application.Validators.FAQ;

public class CreateFaqCategoryValidator : AbstractValidator<CreateFaqCategoryDto>
{
    public CreateFaqCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}