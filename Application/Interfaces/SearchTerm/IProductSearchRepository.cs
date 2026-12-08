using Application.DTOs.Common;
using Application.DTOs.Product;
using Application.DTOs.SearchTerm;

namespace Application.Interfaces.SearchTerm;

public interface IProductSearchRepository
{
    Task<PagedResult<Domain.Entities.Product>> SearchAsync(ProductSearchRequest request, CancellationToken cancellationToken = default);

}