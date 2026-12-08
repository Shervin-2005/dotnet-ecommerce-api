namespace Domain.Entities;

public class SearchTerm
{
    public int Id { get; set; }
    public string Term { get; set; } = null!;
    public string NormalizedTerm { get; set; } = null!;
    public long SearchCount { get; set; }
    public DateTime LastSearchedAt { get; set; }
}