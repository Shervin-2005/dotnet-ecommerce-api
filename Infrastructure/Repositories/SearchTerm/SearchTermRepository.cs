using Application.Interfaces.SearchTerm;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.SearchTerm;

public class SearchTermRepository : GenericRepository<Domain.Entities.SearchTerm>, ISearchTermRepository
{
    public SearchTermRepository(AppDbContext context) : base(context)
    {
    }

    public async Task RecordSearchAsync(string term, string normalizedTerm, CancellationToken cancellationToken = default)
    {
        //Atomic operation
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""
             INSERT INTO "SearchTerms"
                 ("Term", "NormalizedTerm", "SearchCount", "LastSearchedAt")
             VALUES
                 ({term}, {normalizedTerm}, 1, CURRENT_TIMESTAMP)
             ON CONFLICT ("NormalizedTerm")
             DO UPDATE SET
                 "SearchCount" = "SearchTerms"."SearchCount" + 1,
                 "LastSearchedAt" = CURRENT_TIMESTAMP;
             """,
            cancellationToken);
    }
    
    public async Task<IReadOnlyList<Domain.Entities.SearchTerm>> GetPopularSearchesAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _context.SearchTerms
            .AsNoTracking()
            .OrderByDescending(x => x.SearchCount)
            .ThenByDescending(x => x.LastSearchedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}