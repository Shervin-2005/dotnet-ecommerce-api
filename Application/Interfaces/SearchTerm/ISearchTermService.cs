using Application.DTOs.SearchTerm;

namespace Application.Interfaces.SearchTerm;

public interface ISearchTermService
{
    Task RecordSearchAsync(string term, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SearchTermDto>> GetPopularSearchesAsync(int count, CancellationToken cancellationToken = default);
}