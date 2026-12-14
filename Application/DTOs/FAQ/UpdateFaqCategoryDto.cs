namespace Application.DTOs.FAQ;

public class UpdateFaqCategoryDto
{
    public string Name { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}