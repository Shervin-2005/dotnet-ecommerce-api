namespace Application.DTOs.ProductQuestionAndAnswer;

public class ProductQuestionAnswerDto
{
    public int ProductQuestionAnswerId { get; set; }
    public int ProductQuestionId { get; set; }
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Answer { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool IsOfficial { get; set; }
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public bool? CurrentUserReaction { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}