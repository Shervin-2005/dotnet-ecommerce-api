using Application.DTOs.Common;
using Application.DTOs.OfferCode;

namespace Application.Interfaces.OfferCode;

public interface IOfferCodeSearchService
{
    Task<PagedResult<OfferCodeDto>> SearchAsync(
        OfferCodeSearchRequest request,
        CancellationToken cancellationToken = default);
}