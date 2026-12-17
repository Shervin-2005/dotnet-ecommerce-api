using Application.DTOs.Common;
using Application.DTOs.Product;
using Domain.Entities;

namespace Application.Interfaces.Product;

public interface IProductTagSearchRepository
{
    Task<PagedResult<ProductTag>> SearchAsync(
        ProductTagSearchRequest request,
        CancellationToken cancellationToken = default);
}