namespace Application.DTOs.Footer;

public class FooterBadgeDto
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;

    public string AltText { get; set; } = null!;

    public string? TargetUrl { get; set; }

    public int DisplayOrder { get; set; }
}