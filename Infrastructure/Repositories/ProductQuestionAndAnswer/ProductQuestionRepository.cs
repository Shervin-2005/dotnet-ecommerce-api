using Application.DTOs.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswer;

public class ProductQuestionRepository
    : GenericRepository<ProductQuestion>, IProductQuestionRepository
{
    public ProductQuestionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ProductQuestion>> GetByProductPagedAsync(
        int productId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(q =>
                q.ProductId == productId &&
                q.Status == ProductQuestionAndAnswerStatus.Approved);

        var totalCount = await query.CountAsync(cancellationToken);

        var questions = await query
            .Include(q => q.User)
            .Include(q => q.Answers)
            .OrderByDescending(q => q.CreatedAt)
            .ThenByDescending(q => q.ProductQuestionId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestion>
        {
            Items = questions,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PagedResult<ProductQuestion>> GetByStatusPagedAsync(
        ProductQuestionAndAnswerStatus andAnswerStatus,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(q => q.Status == andAnswerStatus);

        var totalCount = await query.CountAsync(cancellationToken);

        var questions = await query
            .Include(q => q.User)
            .Include(q => q.Answers)
            .OrderByDescending(q => q.CreatedAt)
            .ThenByDescending(q => q.ProductQuestionId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestion>
        {
            Items = questions,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductQuestion?> GetByIdWithDetailsAsync(
        int questionId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(q => q.User)
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(
                q => q.ProductQuestionId == questionId,
                cancellationToken);
    }

    public async Task<ProductQuestion?> GetByIdForUserAsync(
        int questionId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(q => q.User)
            .FirstOrDefaultAsync(
                q => q.ProductQuestionId == questionId &&
                     q.UserId == userId,
                cancellationToken);
    }
}