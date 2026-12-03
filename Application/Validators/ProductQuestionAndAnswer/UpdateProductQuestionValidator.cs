using Application.DTOs.ProductQuestionAndAnswer;
using FluentValidation;

namespace Application.Validators.ProductQuestionAndAnswer;

public class UpdateProductQuestionValidator : AbstractValidator<UpdateProductQuestionDto>
{
    public UpdateProductQuestionValidator()
    {
        RuleFor(x => x.Question)
            .NotEmpty()
            .WithMessage("Question is required.")
            .MaximumLength(1000)
            .WithMessage("Question cannot exceed 1000 characters.");
    }
}