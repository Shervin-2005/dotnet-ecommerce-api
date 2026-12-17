namespace Application.DTOs.OfferCode;

public class OfferCodeSearchRequest
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsExpired { get; set; }
    public bool? HasUsage { get; set; }
    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public decimal? MinDiscountPercentage { get; set; }
    public decimal? MaxDiscountPercentage { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}