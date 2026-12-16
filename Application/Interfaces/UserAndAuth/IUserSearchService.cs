using Application.DTOs.Common;
using Application.DTOs.UserAndAuth;

namespace Application.Interfaces.UserAndAuth;

using Application.DTOs.SearchTerm;

public interface IUserSearchService
{
    
    Task<PagedResult<UserDto>> SearchAsync(
        UserSearchRequest request,
        CancellationToken cancellationToken = default);
    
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