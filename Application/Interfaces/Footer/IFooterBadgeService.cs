using Application.DTOs.Common;
using Application.DTOs.Footer;

namespace Application.Interfaces.Footer;

public interface IFooterBadgeService
{
    Task<IEnumerable<FooterBadgeDto>> GetActiveBadgesAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<FooterBadgeDto>> GetAllAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default);
    
    Task<FooterBadgeDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateFooterBadgeDto dto);

    Task<bool> UpdateAsync(int id, UpdateFooterBadgeDto dto);

    Task<bool> DeleteAsync(int id);
}