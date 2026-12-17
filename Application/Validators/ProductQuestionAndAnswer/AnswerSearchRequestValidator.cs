using Application.DTOs.ProductQuestionAndAnswer;
using FluentValidation;

namespace Application.Validators.ProductQuestionAndAnswer;

public class AnswerSearchRequestValidator : AbstractValidator<AnswerSearchRequest>
{
    public AnswerSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Search)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue);

        RuleFor(x => x.QuestionId)
            .GreaterThan(0)
            .When(x => x.QuestionId.HasValue);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
    }
}