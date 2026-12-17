using Application.DTOs.Common;
using Application.DTOs.Product;
using Application.Interfaces.Product;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Product;

public class ProductTagSearchRepository : IProductTagSearchRepository
{
    private readonly AppDbContext _context;

    public ProductTagSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.ProductTag>> SearchAsync(
        ProductTagSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ProductTags.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = EscapeLikePattern(request.Search.Trim());
            var pattern = $"%{search}%";

            query = query.Where(t =>
                EF.Functions.ILike(t.Name, pattern, "\\") ||
                EF.Functions.ILike(t.Slug, pattern, "\\"));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var tags = await query
            .OrderBy(t => t.Name)
            .ThenBy(t => t.ProductTagId)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.ProductTag>
        {
            Items = tags,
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