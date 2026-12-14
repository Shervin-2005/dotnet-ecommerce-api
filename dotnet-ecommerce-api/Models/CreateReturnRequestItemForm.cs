using Domain.Enums;

namespace dotnet_ecommerce_api.Models;

public class CreateReturnRequestItemForm
{
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
    public ReturnReason Reason { get; set; }
    public string? Description { get; set; }
    public List<IFormFile> Images { get; set; } = new();
}