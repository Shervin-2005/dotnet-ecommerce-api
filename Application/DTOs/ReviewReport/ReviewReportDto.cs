using Domain.Enums;

namespace Application.DTOs.ReviewReport;

public class ReviewReportDto
{
    public int ReviewReportId { get; set; }
    public int? ProductReviewId { get; set; }
    public int ReporterUserId { get; set; }
    public string ReporterName { get; set; } = null!;
    public ReviewReportReason Reason { get; set; }
    public string? Description { get; set; }
    public ReviewReportStatus Status { get; set; }
    public int ReportedReviewRating { get; set; }
    public string? ReportedReviewComment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}