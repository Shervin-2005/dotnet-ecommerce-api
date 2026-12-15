namespace Application.DTOs.Footer;

public class UpdateFooterSocialLinkDto
{
    public string Platform { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}