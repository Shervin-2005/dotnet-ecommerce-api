using Application.Interfaces.SearchTerm;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.SearchTerm;

public class UserSearchRepository : IUserSearchRepository
{
    private readonly AppDbContext _context;

    public UserSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task RecordSearchAsync(
        int userId,
        string term,
        string normalizedTerm,
        CancellationToken cancellationToken = default)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO "UserSearches"
                ("UserId", "Term", "NormalizedTerm", "SearchedAt")
            VALUES
                ({userId}, {term}, {normalizedTerm}, CURRENT_TIMESTAMP)
            ON CONFLICT ("UserId", "NormalizedTerm")
            DO UPDATE SET
                "Term" = EXCLUDED."Term",
                "SearchedAt" = CURRENT_TIMESTAMP;
            """,
            cancellationToken);
    }

    public async Task<IReadOnlyList<UserSearch>> GetRecentSearchesAsync(
        int userId,
        int count,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserSearches
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.SearchedAt)
            .ThenByDescending(x => x.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteSearchAsync(
        int userId,
        int searchId,
        CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.UserSearches
            .Where(x => x.UserId == userId && x.Id == searchId)
            .ExecuteDeleteAsync(cancellationToken);

        return affectedRows > 0;
    }

    public async Task DeleteAllSearchesAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        await _context.UserSearches
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}