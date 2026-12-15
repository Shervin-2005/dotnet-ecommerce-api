using Application.DTOs.Common;
using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.Footer;

public interface IFooterBadgeRepository : IGenericRepository<FooterBadge>
{
    Task<IEnumerable<FooterBadge>> GetActiveBadgesAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<FooterBadge>> GetAllPagedAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default);
}