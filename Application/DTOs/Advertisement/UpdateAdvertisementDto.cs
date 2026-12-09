using Domain.Enums;

namespace Application.DTOs.Advertisement;

public class UpdateAdvertisementDto
{
    public string Title { get; set; } = null!;
    public AdvertisementPlacement Placement { get; set; }
    public Stream? Image { get; set; }
    public string? ImageName { get; set; }
    public string? ContentType { get; set; }
    public string? TargetUrl { get; set; }
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}