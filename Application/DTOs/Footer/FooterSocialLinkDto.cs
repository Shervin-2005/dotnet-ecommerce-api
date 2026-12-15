namespace Application.DTOs.Footer;

public class FooterSocialLinkDto
{
    public int Id { get; set; }
    public string Platform { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
}