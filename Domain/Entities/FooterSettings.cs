namespace Domain.Entities;

public class FooterSettings
{
    public int Id { get; set; }
    public string BrandName { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string LandlinePhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}