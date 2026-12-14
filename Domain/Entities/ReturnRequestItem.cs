using Domain.Enums;

namespace Domain.Entities;

public class ReturnRequestItem
{
    public int Id { get; set; }
    public int ReturnRequestId { get; set; }
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
    public ReturnReason Reason { get; set; }
    public string? Description { get; set; }
    public decimal RefundAmount { get; set; }
    public bool IsRestockable { get; set; }

    public OrderItem OrderItem { get; set; } = null!;
    public ReturnRequest ReturnRequest { get; set; } = null!;
    public ICollection<ReturnRequestImage> Images { get; set; } = new List<ReturnRequestImage>();
}