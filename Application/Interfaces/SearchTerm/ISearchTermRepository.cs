namespace Application.Interfaces.SearchTerm;

public interface ISearchTermRepository
{
    Task RecordSearchAsync(string term, string normalizedTerm, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.SearchTerm>> GetPopularSearchesAsync(int count, CancellationToken cancellationToken = default);
}