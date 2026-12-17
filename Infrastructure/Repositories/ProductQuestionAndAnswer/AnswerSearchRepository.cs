using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswer;

public class AnswerSearchRepository : GenericRepository<ProductQuestionAnswer>, IAnswerSearchRepository
{

    public AnswerSearchRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ProductQuestionAnswer>> SearchAsync(
        AnswerSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = $"%{EscapeLikePattern(request.Search.Trim())}%";

            query = query.Where(a =>
                EF.Functions.ILike(a.Answer, search, "\\") ||
                EF.Functions.ILike(a.ProductQuestion.Question, search, "\\") ||
                EF.Functions.ILike(a.ProductQuestion.Product.ProductName, search, "\\") ||
                EF.Functions.ILike(a.User.FirstName!, search, "\\") ||
                EF.Functions.ILike(a.User.LastName!, search, "\\") ||
                EF.Functions.ILike(
                    (a.User.FirstName ?? "") + " " + (a.User.LastName ?? ""),
                    search,
                    "\\") ||
                EF.Functions.ILike(a.User.PhoneNumber, search, "\\"));
        }

        if (request.ProductId.HasValue)
        {
            query = query.Where(a =>
                a.ProductQuestion.ProductId == request.ProductId.Value);
        }

        if (request.QuestionId.HasValue)
        {
            query = query.Where(a =>
                a.ProductQuestionId == request.QuestionId.Value);
        }

        if (request.UserId.HasValue)
        {
            query = query.Where(a =>
                a.UserId == request.UserId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(a =>
                a.Status == request.Status.Value);
        }

        if (request.IsOfficial.HasValue)
        {
            query = query.Where(a =>
                a.IsOfficial == request.IsOfficial.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(a =>
                a.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(a =>
                a.CreatedAt <= request.ToDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var answers = await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.ProductQuestionAnswerId)
            .Skip(skip)
            .Take(request.PageSize)
            .Include(a => a.User)
            .Include(a => a.ProductQuestion)
                .ThenInclude(q => q.Product)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductQuestionAnswer>
        {
            Items = answers,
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