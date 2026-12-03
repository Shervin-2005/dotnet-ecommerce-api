namespace Domain.Entities;

public class ProductQuestionReaction
{
    public int ProductQuestionReactionId { get; set; }
    public int ProductQuestionId { get; set; }
    public int UserId { get; set; }
    public bool IsLike { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProductQuestion ProductQuestion { get; set; } = null!;
    public User User { get; set; } = null!;
}