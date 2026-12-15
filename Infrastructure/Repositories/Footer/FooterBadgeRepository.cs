using Application.DTOs.Common;
using Application.Interfaces.Footer;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Footer;

public class FooterBadgeRepository : GenericRepository<FooterBadge>, IFooterBadgeRepository
{
    private readonly AppDbContext _context;

    public FooterBadgeRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FooterBadge>> GetActiveBadgesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.FooterBadges
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<PagedResult<FooterBadge>> GetAllPagedAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FooterBadges
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<FooterBadge>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}