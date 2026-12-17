using Domain.Enums;

namespace Application.DTOs.Order;

public class OrderSearchRequest
{
    public string? Search { get; set; }
    public string? OrderNumber { get; set; }
    public string? PostalCode { get; set; }
    
    public int? UserId { get; set; }

    public OrderStatus? Status { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public decimal? MinTotalAmount { get; set; }
    public decimal? MaxTotalAmount { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}