using Domain.Enums;

namespace Domain.Entities;

public class ReturnRequest
{
    public int Id { get; set; }
    public string ReturnNumber { get; set; } = null!;
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public Guid ImageFolderId { get; set; }
    public ReturnStatus Status { get; set; } = ReturnStatus.Requested;
    public string? AdminNote { get; set; }
    
    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    public Order Order { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ReturnRequestItem> Items { get; set; } = new List<ReturnRequestItem>();
}