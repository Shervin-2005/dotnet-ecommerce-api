namespace Domain.Entities;

public class ProductQuestionAnswerReaction
{
    public int ProductQuestionAnswerReactionId { get; set; }
    public int ProductQuestionAnswerId { get; set; }
    public int UserId { get; set; }
    public bool IsLike { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProductQuestionAnswer ProductQuestionAnswer { get; set; } = null!;
    public User User { get; set; } = null!;
}