namespace Application.DTOs.Footer;

public class CreateFooterSocialLinkDto
{
    public string Platform { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
}