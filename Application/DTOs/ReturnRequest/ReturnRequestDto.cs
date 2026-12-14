using Domain.Enums;

namespace Application.DTOs.ReturnRequest;

public class ReturnRequestDto
{
    public int Id { get; set; }

    public string ReturnNumber { get; set; } = null!;

    public int OrderId { get; set; }

    public ReturnStatus Status { get; set; }

    public string? AdminNote { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? ReceivedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public List<ReturnRequestItemDto> Items { get; set; } = new();
}