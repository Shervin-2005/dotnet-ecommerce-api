using Application.DTOs.FAQ;
using FluentValidation;

namespace Application.Validators.FAQ;

public class UpdateFaqCategoryValidator : AbstractValidator<UpdateFaqCategoryDto>
{
    public UpdateFaqCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}