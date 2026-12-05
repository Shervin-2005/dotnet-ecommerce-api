using Application.DTOs.Common;
using Application.DTOs.FavoriteProduct;
using Application.Interfaces.Common;
using Application.Interfaces.FavoriteProduct;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class FavoriteProductService : IFavoriteProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FavoriteProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<FavoriteProductDto>> GetMyFavoritesAsync(
        int userId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.FavoriteProducts
            .GetByUserPagedAsync(userId, request, cancellationToken);

        var favorites = _mapper.Map<List<FavoriteProductDto>>(result.Items);

        var productIds = favorites
            .Select(f => f.Product.ProductId)
            .ToList();

        var ratingSummaries = await _unitOfWork.Reviews
            .GetRatingSummariesAsync(productIds);

        foreach (var favorite in favorites)
        {
            if (ratingSummaries.TryGetValue(
                    favorite.Product.ProductId,
                    out var summary))
            {
                favorite.Product.AverageRating = summary.AverageRating;
                favorite.Product.ReviewCount = summary.Count;
            }
        }

        return new PagedResult<FavoriteProductDto>
        {
            Items = favorites,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<FavoriteProductActionResult> AddAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);

        if (product is null)
            return FavoriteProductActionResult.NotFound;

        var existingFavorite = await _unitOfWork.FavoriteProducts
            .GetByUserAndProductAsync(userId, productId, cancellationToken);

        if (existingFavorite is not null)
            return FavoriteProductActionResult.Conflict;

        var favorite = new FavoriteProduct
        {
            UserId = userId,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.FavoriteProducts.AddAsync(favorite);
        await _unitOfWork.SaveChangesAsync();

        return FavoriteProductActionResult.Success;
    }

    public async Task<FavoriteProductActionResult> RemoveAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        var favorite = await _unitOfWork.FavoriteProducts
            .GetByUserAndProductAsync(userId, productId, cancellationToken);

        if (favorite is null)
            return FavoriteProductActionResult.NotFound;

        _unitOfWork.FavoriteProducts.Delete(favorite);
        await _unitOfWork.SaveChangesAsync();

        return FavoriteProductActionResult.Success;
    }
}