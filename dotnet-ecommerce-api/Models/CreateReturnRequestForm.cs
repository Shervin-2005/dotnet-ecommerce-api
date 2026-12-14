namespace dotnet_ecommerce_api.Models;

public class CreateReturnRequestForm
{
    public int OrderId { get; set; }
    public List<CreateReturnRequestItemForm> Items { get; set; } = new();
}