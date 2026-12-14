namespace Application.DTOs.ReturnRequest;

public class InspectReturnItemDto
{
    public int ReturnRequestItemId { get; set; }
    public decimal RefundAmount { get; set; }
    public bool IsRestockable { get; set; }
}