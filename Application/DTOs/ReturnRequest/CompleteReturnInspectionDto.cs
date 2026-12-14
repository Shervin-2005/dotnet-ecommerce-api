namespace Application.DTOs.ReturnRequest;

public class CompleteReturnInspectionDto
{
    public List<InspectReturnItemDto> Items { get; set; } = new();
    public string? AdminNote { get; set; }
}