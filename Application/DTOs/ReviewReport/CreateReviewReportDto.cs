using Domain.Enums;

namespace Application.DTOs.ReviewReport;

public class CreateReviewReportDto
{
    public ReviewReportReason Reason { get; set; }
    public string? Description { get; set; }
}