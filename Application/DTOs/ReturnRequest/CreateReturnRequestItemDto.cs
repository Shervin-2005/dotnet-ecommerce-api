using Application.DTOs.Product;
using Domain.Enums;

namespace Application.DTOs.ReturnRequest;

public class CreateReturnRequestItemDto
{
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
    public ReturnReason Reason { get; set; }
    public string? Description { get; set; }

    public List<ReturnReuestImageUploadDto> Images { get; set; } = new();
}