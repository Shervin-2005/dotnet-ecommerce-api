using Application.DTOs.Category;
using Application.DTOs.Common;
using Application.Interfaces.Category;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Category;

public class CategorySearchRepository : ICategorySearchRepository
{
    private readonly AppDbContext _context;

    public CategorySearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.Category>> SearchAsync(
        CategorySearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(c =>
                EF.Functions.ILike(c.CategoryName, $"%{search}%"));
        }

        if (request.ParentCategoryId.HasValue)
        {
            query = query.Where(c =>
                c.ParentCategoryId == request.ParentCategoryId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var items = await query
            .OrderBy(c => c.CategoryName)
            .ThenBy(c => c.CategoryId)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.Category>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}