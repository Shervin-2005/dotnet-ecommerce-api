using Application.DTOs.Common;
using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.Footer;

public interface IFooterSocialLinkRepository : IGenericRepository<FooterSocialLink>
{
    Task<IEnumerable<FooterSocialLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<FooterSocialLink>> GetAllPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);
}