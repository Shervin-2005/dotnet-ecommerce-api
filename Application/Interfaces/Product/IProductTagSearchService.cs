using Application.DTOs.Common;
using Application.DTOs.Product;

namespace Application.Interfaces.Product;

public interface IProductTagSearchService
{
    Task<PagedResult<ProductTagDto>> SearchAsync(
        ProductTagSearchRequest request,
        CancellationToken cancellationToken = default);
}