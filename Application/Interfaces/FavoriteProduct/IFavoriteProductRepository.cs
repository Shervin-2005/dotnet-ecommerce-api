using Application.DTOs.Common;
using Application.Interfaces.Common;

namespace Application.Interfaces.FavoriteProduct;

public interface IFavoriteProductRepository : IGenericRepository<Domain.Entities.FavoriteProduct>
{
    Task<PagedResult<Domain.Entities.FavoriteProduct>> GetByUserPagedAsync(
        int userId,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<Domain.Entities.FavoriteProduct?> GetByUserAndProductAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default);
}