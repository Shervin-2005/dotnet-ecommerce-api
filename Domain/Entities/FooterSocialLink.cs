namespace Domain.Entities;

public class FooterSocialLink
{
    public int Id { get; set; }
    public string Platform { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}