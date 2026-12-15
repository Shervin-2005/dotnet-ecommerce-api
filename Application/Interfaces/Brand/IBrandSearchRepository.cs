using Application.DTOs.Brand;
using Application.DTOs.Common;

namespace Application.Interfaces.Brand;

public interface IBrandSearchRepository
{
    Task<PagedResult<Domain.Entities.Brand>> SearchAsync(
        BrandSearchRequest request,
        CancellationToken cancellationToken = default);
}