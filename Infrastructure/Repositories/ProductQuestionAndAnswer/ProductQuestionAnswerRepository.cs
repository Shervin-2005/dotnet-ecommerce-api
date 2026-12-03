using Application.DTOs.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswer;

public class ProductQuestionAnswerRepository : GenericRepository<ProductQuestionAnswer>, IProductQuestionAnswerRepository
{
    public ProductQuestionAnswerRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ProductQuestionAnswer>> GetByQuestionPagedAsync(
        int questionId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(a =>
                a.ProductQuestionId == questionId &&
                a.Status == ProductQuestionAndAnswerStatus.Approved);

        var totalCount = await query.CountAsync(cancellationToken);

        var answers = await query
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.ProductQuestionAnswerId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestionAnswer>
        {
            Items = answers,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
    
    public async Task<PagedResult<ProductQuestionAnswer>> GetByStatusPagedAsync(
        ProductQuestionAndAnswerStatus status,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(a => a.Status == status);

        var totalCount = await query.CountAsync(cancellationToken);

        var answers = await query
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.ProductQuestionAnswerId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestionAnswer>
        {
            Items = answers,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductQuestionAnswer?> GetByIdWithDetailsAsync(
        int answerId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.User)
            .Include(a => a.ProductQuestion)
            .FirstOrDefaultAsync(
                a => a.ProductQuestionAnswerId == answerId,
                cancellationToken);
    }

    public async Task<ProductQuestionAnswer?> GetByIdForUserAsync(
        int answerId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(a => a.User)
            .FirstOrDefaultAsync(
                a => a.ProductQuestionAnswerId == answerId &&
                     a.UserId == userId,
                cancellationToken);
    }
}