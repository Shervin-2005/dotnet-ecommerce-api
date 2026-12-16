namespace Application.DTOs.UserAndAuth;

public class UserSearchRequest
{
    public string? Search { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public bool? IsDeleted { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}