namespace Application.Interfaces.SearchTerm;

using Application.DTOs.SearchTerm;

public interface IUserSearchService
{
    Task RecordSearchAsync( 
        int userId,
        string term,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserSearchDto>> GetRecentSearchesAsync(
        int userId,
        int count = 10,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteSearchAsync(
        int userId,
        int searchId,
        CancellationToken cancellationToken = default);

    Task DeleteAllSearchesAsync(
        int userId,
        CancellationToken cancellationToken = default);
}