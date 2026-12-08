using Domain.Entities;

namespace Application.Interfaces.SearchTerm;

public interface IUserSearchRepository
{
    Task RecordSearchAsync(
        int userId,
        string term,
        string normalizedTerm,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserSearch>> GetRecentSearchesAsync(
        int userId,
        int count,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteSearchAsync(
        int userId,
        int searchId,
        CancellationToken cancellationToken = default);

    Task DeleteAllSearchesAsync(
        int userId,
        CancellationToken cancellationToken = default);
}