namespace Domain.Entities;

public class UserSearch
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Term { get; set; } = null!;

    public string NormalizedTerm { get; set; } = null!;

    public DateTime SearchedAt { get; set; }

    public User User { get; set; } = null!;
}