using Application.DTOs.Brand;
using Application.DTOs.Common;
using Application.Interfaces.Brand;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Brand;

public class BrandSearchRepository : IBrandSearchRepository
{
    private readonly AppDbContext _context;

    public BrandSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.Brand>> SearchAsync(
        BrandSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Brands.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(b =>
                EF.Functions.ILike(b.BrandName, $"%{search}%"));
        }

        if (request.BrandGroupId.HasValue)
        {
            query = query.Where(b =>
                b.BrandGroupId == request.BrandGroupId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var items = await query
            .OrderBy(b => b.BrandName)
            .ThenBy(b => b.BrandId)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.Brand>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}