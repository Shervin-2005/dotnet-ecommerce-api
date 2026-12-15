namespace Application.DTOs.Footer;

public class UpdateFooterSettingsDto
{
    public string BrandName { get; set; } = null!;
    public string Description { get; set; } = null!;

    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string LandlinePhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
}