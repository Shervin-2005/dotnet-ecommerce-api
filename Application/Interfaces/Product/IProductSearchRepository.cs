using Application.DTOs.Common;
using Application.DTOs.Product;

namespace Application.Interfaces.Product;

public interface IProductSearchRepository
{
    Task<PagedResult<Domain.Entities.Product>> SearchAsync(ProductSearchRequest request, CancellationToken cancellationToken = default);

}