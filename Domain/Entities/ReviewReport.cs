using Domain.Enums;

namespace Domain.Entities;

public class ReviewReport
{
    public int ReviewReportId { get; set; }
    public int? ProductReviewId { get; set; }
    public int ReporterUserId { get; set; }
    public ReviewReportReason Reason { get; set; }
    public string? Description { get; set; }
    public ReviewReportStatus Status { get; set; } = ReviewReportStatus.Pending;
    public int? ReportedReviewRating { get; set; }
    public string ReportedReviewComment { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
    
    public Review? ProductReview { get; set; }
    public User ReporterUser { get; set; } = null!;
}