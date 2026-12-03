using Domain.Enums;

namespace Domain.Entities;

public class ProductQuestionAnswer
{
    public int ProductQuestionAnswerId { get; set; }
    public int ProductQuestionId { get; set; }
    public int UserId { get; set; }
    public string Answer { get; set; } = null!;
    public ProductQuestionAndAnswerStatus Status { get; set; } = ProductQuestionAndAnswerStatus.Pending;
    public bool IsOfficial { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    public ProductQuestion ProductQuestion { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ProductQuestionAnswerReaction> Reactions { get; set; } = new List<ProductQuestionAnswerReaction>();
}