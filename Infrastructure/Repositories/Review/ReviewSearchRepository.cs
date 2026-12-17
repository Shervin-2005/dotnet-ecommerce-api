using Application.DTOs.Common;
using Application.DTOs.Review;
using Application.Interfaces.Review;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Review;

public class ReviewSearchRepository : IReviewSearchRepository
{
    private readonly AppDbContext _context;

    public ReviewSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.Review>> SearchAsync(
        ReviewSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reviews.AsNoTracking();

        // General search.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = $"%{EscapeLikePattern(request.Search.Trim())}%";

            query = query.Where(r =>
                EF.Functions.ILike(r.Comment, search, "\\") ||
                EF.Functions.ILike(r.Product.ProductName, search, "\\") ||
                EF.Functions.ILike(r.User.FirstName ?? "", search, "\\") ||
                EF.Functions.ILike(r.User.LastName ?? "", search, "\\") ||
                EF.Functions.ILike(
                    (r.User.FirstName ?? "") + " " + (r.User.LastName ?? ""),
                    search,
                    "\\") ||
                EF.Functions.ILike(r.User.PhoneNumber, search, "\\"));
        }

        // Product filter.
        if (request.ProductId.HasValue)
        {
            query = query.Where(r =>
                r.ProductId == request.ProductId.Value);
        }

        // Customer filter.
        if (request.UserId.HasValue)
        {
            query = query.Where(r =>
                r.UserId == request.UserId.Value);
        }

        // Rating filter.
        if (request.Rating.HasValue)
        {
            query = query.Where(r =>
                r.Rating == request.Rating.Value);
        }

        // Review status filter.
        if (request.Status.HasValue)
        {
            query = query.Where(r =>
                r.Status == request.Status.Value);
        }

        // Report filter.
        if (request.HasReports.HasValue)
        {
            query = request.HasReports.Value
                ? query.Where(r => r.Reports.Any())
                : query.Where(r => !r.Reports.Any());
        }

        // Creation date filters.
        if (request.FromDate.HasValue)
        {
            query = query.Where(r =>
                r.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(r =>
                r.CreatedAt <= request.ToDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var pageIds = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.ProductReviewId)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(r => r.ProductReviewId)
            .ToListAsync(cancellationToken);

        var reviews = await _context.Reviews
            .AsNoTracking()
            .AsSplitQuery()
            .Where(r => pageIds.Contains(r.ProductReviewId))
            .Include(r => r.User)
            .Include(r => r.Product)
            .ToListAsync(cancellationToken);

        var positions = pageIds
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);

        var orderedReviews = reviews
            .OrderBy(r => positions[r.ProductReviewId])
            .ToList();

        return new PagedResult<Domain.Entities.Review>
        {
            Items = orderedReviews,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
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