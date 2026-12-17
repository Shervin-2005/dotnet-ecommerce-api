using Application.DTOs.Common;
using Application.DTOs.OfferCode;
using Application.Interfaces.Common;

namespace Application.Interfaces.OfferCode;

public interface IOfferCodeSearchRepository: IGenericRepository<Domain.Entities.OfferCode>
{
    Task<PagedResult<Domain.Entities.OfferCode>> SearchAsync(
        OfferCodeSearchRequest request,
        CancellationToken cancellationToken = default);
}