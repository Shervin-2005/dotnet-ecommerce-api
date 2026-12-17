using Application.DTOs.Common;
using Application.DTOs.OfferCode;
using Application.Interfaces.OfferCode;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.OfferCode;

public class OfferCodeSearchRepository :GenericRepository<Domain.Entities.OfferCode>, IOfferCodeSearchRepository
{
    public OfferCodeSearchRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Domain.Entities.OfferCode>> SearchAsync(
        OfferCodeSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = EscapeLikePattern(request.Search.Trim());

            query = query.Where(x =>
                EF.Functions.ILike(x.Code, $"%{search}%", "\\"));
        }

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        var now = DateTime.UtcNow;

        if (request.IsExpired.HasValue)
        {
            query = request.IsExpired.Value
                ? query.Where(x => x.ExpiresAt <= now)
                : query.Where(x => x.ExpiresAt > now);
        }

        if (request.HasUsage.HasValue)
        {
            query = request.HasUsage.Value
                ? query.Where(x => x.UsedCount > 0)
                : query.Where(x => x.UsedCount == 0);
        }

        if (request.FromDate.HasValue)
            query = query.Where(x => x.CreatedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(x => x.CreatedAt <= request.ToDate.Value);

        if (request.MinDiscountPercentage.HasValue)
        {
            query = query.Where(x =>
                x.DiscountPercentage >= request.MinDiscountPercentage.Value);
        }

        if (request.MaxDiscountPercentage.HasValue)
        {
            query = query.Where(x =>
                x.DiscountPercentage <= request.MaxDiscountPercentage.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var offerCodes = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.OfferCodeId)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.OfferCode>
        {
            Items = offerCodes,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}