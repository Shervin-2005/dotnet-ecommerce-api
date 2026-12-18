using Application.DTOs.Review;
using FluentValidation;

namespace Application.Validators.Review;

public class UpdateReviewDtoValidator : AbstractValidator<UpdateReviewDto>
{
    public UpdateReviewDtoValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .When(x => x.Rating.HasValue);

        RuleFor(x => x.Comment)
            .NotEmpty()
            .MaximumLength(2000);
    }
}