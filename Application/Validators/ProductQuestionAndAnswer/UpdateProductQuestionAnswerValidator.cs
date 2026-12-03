using Application.DTOs.ProductQuestionAndAnswer;
using FluentValidation;

namespace Application.Validators.ProductQuestionAndAnswer;

public class UpdateProductQuestionAnswerValidator : AbstractValidator<UpdateProductQuestionAnswerDto>
{
    public UpdateProductQuestionAnswerValidator()
    {
        RuleFor(x => x.Answer)
            .NotEmpty()
            .WithMessage("Answer is required.")
            .MaximumLength(2000)
            .WithMessage("Answer cannot exceed 2000 characters.");
    }
}