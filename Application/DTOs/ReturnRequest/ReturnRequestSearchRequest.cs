using Domain.Enums;

namespace Application.DTOs.ReturnRequest;

public class ReturnRequestSearchRequest
{
    public string? Search { get; set; }
    public string? ReturnNumber { get; set; }
    public int? OrderId { get; set; }
    public int? UserId { get; set; }
    public ReturnStatus? Status { get; set; }
    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}