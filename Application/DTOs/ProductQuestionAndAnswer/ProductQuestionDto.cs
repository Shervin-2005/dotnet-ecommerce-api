namespace Application.DTOs.ProductQuestionAndAnswer;

public class ProductQuestionDto
{
    public int ProductQuestionId { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Question { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public bool? CurrentUserReaction { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int AnswerCount { get; set; }
}