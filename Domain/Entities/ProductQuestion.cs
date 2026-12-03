using Domain.Enums;

namespace Domain.Entities;

public class ProductQuestion
{
    public int ProductQuestionId { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string Question { get; set; } = null!;
    public ProductQuestionAndAnswerStatus Status { get; set; } = ProductQuestionAndAnswerStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    public Product Product { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ProductQuestionAnswer> Answers { get; set; } = new List<ProductQuestionAnswer>();
    public ICollection<ProductQuestionReaction> Reactions { get; set; } = new List<ProductQuestionReaction>();
}