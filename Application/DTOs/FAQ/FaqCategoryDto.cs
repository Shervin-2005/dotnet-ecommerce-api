namespace Application.DTOs.FAQ;

public class FaqCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}