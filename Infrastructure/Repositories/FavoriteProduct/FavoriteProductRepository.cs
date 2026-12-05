using Application.DTOs.Common;
using Application.Interfaces.FavoriteProduct;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.FavoriteProduct;

public class FavoriteProductRepository
    : GenericRepository<Domain.Entities.FavoriteProduct>, IFavoriteProductRepository
{
    public FavoriteProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Domain.Entities.FavoriteProduct>> GetByUserPagedAsync(
        int userId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(fp => fp.UserId == userId);

        var totalCount = await query.CountAsync(cancellationToken);

        var favorites = await query
            .AsSplitQuery()
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Category)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Brand)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Images)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Specifications)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Attributes)
            .ThenInclude(a => a.Values)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.Variants)
            .ThenInclude(v => v.AttributeValues)
            .ThenInclude(av => av.ProductAttribute)
            .Include(fp => fp.Product)
            .ThenInclude(p => p.ProductTags)
            .OrderByDescending(fp => fp.CreatedAt)
            .ThenByDescending(fp => fp.FavoriteProductId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Domain.Entities.FavoriteProduct>
        {
            Items = favorites,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Domain.Entities.FavoriteProduct?> GetByUserAndProductAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(fp => fp.UserId == userId && fp.ProductId == productId, cancellationToken);
    }
}