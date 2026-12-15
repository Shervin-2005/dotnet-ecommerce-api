using Application.DTOs.Common;
using Application.Interfaces.Footer;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Footer;

public class FooterSocialLinkRepository : GenericRepository<FooterSocialLink>, IFooterSocialLinkRepository
{
    private readonly AppDbContext _context;

    public FooterSocialLinkRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FooterSocialLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FooterSocialLinks
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<FooterSocialLink>> GetAllPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.FooterSocialLinks
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var items = await query
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<FooterSocialLink>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}