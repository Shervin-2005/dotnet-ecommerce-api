using Domain.Enums;

namespace Application.DTOs.Advertisement;

public class CreateAdvertisementDto
{
    public string Title { get; set; } = null!;
    public AdvertisementPlacement Placement { get; set; }
    public Stream Image { get; set; } = null!;
    public string ImageName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string? TargetUrl { get; set; }
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}