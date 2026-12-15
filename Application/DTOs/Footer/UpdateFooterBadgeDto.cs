namespace Application.DTOs.Footer;

public class UpdateFooterBadgeDto
{
    public string Title { get; set; } = null!;
    public string AltText { get; set; } = null!;
    public string? TargetUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public Stream? Image { get; set; }
    public string? ImageName { get; set; }
    public string? ContentType { get; set; }
}