using Domain.Enums;

namespace dotnet_ecommerce_api.Models;

public class AdvertisementFormBase
{
    public string Title { get; set; } = string.Empty;
    public AdvertisementPlacement Placement { get; set; }
    public IFormFile? Image { get; set; }
    public string? TargetUrl { get; set; }
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}