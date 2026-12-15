using Application.DTOs.Common;
using Application.DTOs.Footer;

namespace Application.Interfaces.Footer;

public interface IFooterSocialLinkService
{
    Task<IEnumerable<FooterSocialLinkDto>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<FooterSocialLinkDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default);
    Task<FooterSocialLinkDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateFooterSocialLinkDto dto);
    Task<bool> UpdateAsync(int id, UpdateFooterSocialLinkDto dto);
    Task<bool> DeleteAsync(int id);
}