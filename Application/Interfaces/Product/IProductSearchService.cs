using Application.DTOs.Common;
using Application.DTOs.Product;

namespace Application.Interfaces.Product;

public interface IProductSearchService
{
    Task<PagedResult<ProductDto>> SearchAsync(ProductSearchRequest request, CancellationToken cancellationToken = default);
}