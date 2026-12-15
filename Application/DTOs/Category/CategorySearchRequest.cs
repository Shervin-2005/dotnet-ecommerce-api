namespace Application.DTOs.Category;

public class CategorySearchRequest
{
    public string? Search { get; set; }
    public int? ParentCategoryId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}