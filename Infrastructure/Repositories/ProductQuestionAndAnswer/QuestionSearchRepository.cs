using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswer;

public class QuestionSearchRepository : GenericRepository<ProductQuestion>, IQuestionSearchRepository
{
    public QuestionSearchRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ProductQuestion>> SearchAsync(
        QuestionSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = $"%{EscapeLikePattern(request.Search.Trim())}%";

            query = query.Where(q =>
                EF.Functions.ILike(q.Question, search, "\\") ||
                EF.Functions.ILike(q.Product.ProductName, search, "\\") ||
                EF.Functions.ILike(q.User.FirstName!, search, "\\") ||
                EF.Functions.ILike(q.User.LastName!, search, "\\") ||
                EF.Functions.ILike(
                    (q.User.FirstName ?? "") + " " + (q.User.LastName ?? ""),
                    search,
                    "\\") ||
                EF.Functions.ILike(q.User.PhoneNumber, search, "\\"));
        }

        if (request.ProductId.HasValue)
        {
            query = query.Where(q =>
                q.ProductId == request.ProductId.Value);
        }

        if (request.UserId.HasValue)
        {
            query = query.Where(q =>
                q.UserId == request.UserId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(q =>
                q.Status == request.Status.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(q =>
                q.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(q =>
                q.CreatedAt <= request.ToDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var questions = await query
            .OrderByDescending(q => q.CreatedAt)
            .ThenByDescending(q => q.ProductQuestionId)
            .Skip(skip)
            .Take(request.PageSize)
            .Include(q => q.User)
            .Include(q => q.Product)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestion>
        {
            Items = questions,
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