namespace Application.DTOs.SearchTerm;

public class UserSearchDto
{
    public int Id { get; set; }
    public string Term { get; set; } = null!;
    public DateTime SearchedAt { get; set; }
}