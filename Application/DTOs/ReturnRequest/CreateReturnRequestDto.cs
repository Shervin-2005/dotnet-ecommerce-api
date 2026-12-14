namespace Application.DTOs.ReturnRequest;

public class CreateReturnRequestDto
{
    public int OrderId { get; set; }

    public List<CreateReturnRequestItemDto> Items { get; set; } = new();
}