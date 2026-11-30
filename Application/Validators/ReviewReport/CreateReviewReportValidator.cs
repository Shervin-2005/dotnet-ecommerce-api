using Application.DTOs.ReviewReport;
using Domain.Enums;
using FluentValidation;

namespace Application.Validators.ReviewReport;

public class CreateReviewReportValidator : AbstractValidator<CreateReviewReportDto>
{
    public CreateReviewReportValidator()
    {
        RuleFor(x => x.Reason)
            .IsInEnum()
            .Must(reason => reason != ReviewReportReason.None)
            .WithMessage("Please select a valid report reason.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}