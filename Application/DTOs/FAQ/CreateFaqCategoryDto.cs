namespace Application.DTOs.FAQ;

public class CreateFaqCategoryDto
{
    public string Name { get; set; } = null!;
    public int DisplayOrder { get; set; }
}