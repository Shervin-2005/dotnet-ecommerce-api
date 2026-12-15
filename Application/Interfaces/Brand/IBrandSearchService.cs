using Application.DTOs.Brand;
using Application.DTOs.Common;

namespace Application.Interfaces.Brand;

public interface IBrandSearchService
{
    Task<PagedResult<BrandDto>> SearchAsync(BrandSearchRequest request, CancellationToken cancellationToken = default);
}