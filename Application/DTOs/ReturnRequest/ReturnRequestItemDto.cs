using Domain.Enums;

namespace Application.DTOs.ReturnRequest;

public class ReturnRequestItemDto
{
    public int Id { get; set; }
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
    public ReturnReason Reason { get; set; }
    public string? Description { get; set; }
    public decimal RefundAmount { get; set; }
    public bool IsRestockable { get; set; }
    public int DisplayOrder { get; set; }
    public List<ReturnReuestImageUploadDto> Images { get; set; } = new();
}