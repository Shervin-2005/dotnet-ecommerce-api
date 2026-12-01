using Application.DTOs.Common;
using Application.Interfaces.ReviewReport;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Review;

public class ReviewReportRepository : GenericRepository<ReviewReport>, IReviewReportRepository
{
    public ReviewReportRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<ReviewReport?> GetByReviewAndUserAsync(int reviewId, int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(r => r.ProductReviewId == reviewId && r.ReporterUserId == userId);
    }

    public async Task<List<ReviewReport>> GetByReviewIdAsync(int reviewId)
    {
        return await _dbSet
            .Where(r => r.ProductReviewId == reviewId)
            .ToListAsync();
    }
    
    public async Task<PagedResult<ReviewReport>> GetAllPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(r => r.ReporterUser)
            .AsQueryable();

        var totalCount = await query.CountAsync(cancellationToken);

        var reports = await query
            .OrderBy(r => r.Status)
            .ThenByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.ReviewReportId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ReviewReport>
        {
            Items = reports,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    async Task<ReviewReport?> IReviewReportRepository.GetByIdWithReporterAsync(int reportId) =>
        await _dbSet
            .Include(r => r.ReporterUser)
            .FirstOrDefaultAsync(r => r.ReviewReportId == reportId);
}