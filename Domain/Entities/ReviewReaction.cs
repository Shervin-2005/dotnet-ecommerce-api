namespace Domain.Entities;

public class ReviewReaction
{
    public int ReviewReactionId { get; set; }
    public int ProductReviewId { get; set; }
    public int UserId { get; set; }
    public bool IsLike { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProductReview ProductReview { get; set; } = null!;
    public User User { get; set; } = null!;
}