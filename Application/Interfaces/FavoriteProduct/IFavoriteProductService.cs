using Application.DTOs.Common;
using Application.DTOs.FavoriteProduct;
using Domain.Enums;

namespace Application.Interfaces.FavoriteProduct;

public interface IFavoriteProductService
{
    Task<PagedResult<FavoriteProductDto>> GetMyFavoritesAsync(
        int userId,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<FavoriteProductActionResult> AddAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default);

    Task<FavoriteProductActionResult> RemoveAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default);
}