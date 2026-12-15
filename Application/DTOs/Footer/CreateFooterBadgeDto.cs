namespace Application.DTOs.Footer;

public class CreateFooterBadgeDto
{
    public string Title { get; set; } = null!;
    public string AltText { get; set; } = null!;
    public string? TargetUrl { get; set; }
    public int DisplayOrder { get; set; }
    public Stream Image { get; set; } = default!;
    public string ImageName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
}