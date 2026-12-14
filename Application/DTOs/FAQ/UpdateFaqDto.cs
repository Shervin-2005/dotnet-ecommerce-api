namespace Application.DTOs.FAQ;

public class UpdateFaqDto
{
    public string Question { get; set; } = null!;
    public string Answer { get; set; } = null!;
    public int CategoryId { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}