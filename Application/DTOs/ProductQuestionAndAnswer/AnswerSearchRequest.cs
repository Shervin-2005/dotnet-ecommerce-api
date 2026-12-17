using Domain.Enums;

namespace Application.DTOs.ProductQuestionAndAnswer;

public class AnswerSearchRequest
{
    public string? Search { get; set; }
    public int? ProductId { get; set; }
    public int? QuestionId { get; set; }
    public int? UserId { get; set; }
    public ProductQuestionAndAnswerStatus? Status { get; set; }
    public bool? IsOfficial { get; set; }
    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;  
    public int PageSize { get; set; } = 20;
}