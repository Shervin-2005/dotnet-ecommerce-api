using Domain.Enums;

namespace Application.DTOs.Review;

public class ReviewSearchRequest
{
    public string? Search { get; set; }
    public int? ProductId { get; set; }
    public int? UserId { get; set; }
    public int? Rating { get; set; }
    public ReviewStatus? Status { get; set; }
    public bool? HasReports { get; set; }
    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}