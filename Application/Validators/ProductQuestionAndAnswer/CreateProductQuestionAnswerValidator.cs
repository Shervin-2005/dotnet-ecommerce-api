using Application.DTOs.ProductQuestionAndAnswer;
using FluentValidation;

namespace Application.Validators.ProductQuestionAndAnswer;

public class CreateProductQuestionAnswerValidator : AbstractValidator<CreateProductQuestionAnswerDto>
{
    public CreateProductQuestionAnswerValidator()
    {
        RuleFor(x => x.Answer)
            .NotEmpty()
            .WithMessage("Answer is required.")
            .MaximumLength(2000)
            .WithMessage("Answer cannot exceed 2000 characters.");
    }
}