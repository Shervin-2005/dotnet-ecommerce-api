using Application.DTOs.Common;
using Application.DTOs.UserAndAuth;
using Domain.Entities;

namespace Application.Interfaces.UserAndAuth;

public interface IUserSearchRepository
{
    Task<PagedResult<User>> SearchAsync(
        UserSearchRequest request,
        CancellationToken cancellationToken = default);
    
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