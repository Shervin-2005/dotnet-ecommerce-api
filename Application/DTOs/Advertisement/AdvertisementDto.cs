using Domain.Enums;

namespace Application.DTOs.Advertisement;

public class AdvertisementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public AdvertisementPlacement Placement { get; set; }
    public string ImageUrl { get; set; } = null!;
    public string? TargetUrl { get; set; }
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
    public DateTime CreatedAt { get; set; }
}