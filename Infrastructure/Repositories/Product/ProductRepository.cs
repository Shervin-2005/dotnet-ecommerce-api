using Application.DTOs.Common;
using Application.Interfaces.Product;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Product
{
    public class ProductRepository : GenericRepository<Domain.Entities.Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetByCategoryAsync(int categoryId) =>
            await _dbSet.Where(p => p.CategoryId == categoryId).ToListAsync();

        public async Task<Domain.Entities.Product?> GetByIdWithVariantsAsync(int productId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Include(p => p.Variants).FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken);
        } 
        
        public async Task<Domain.Entities.Product?> GetWithDetailsAsync(int id) =>
            await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .Include(p => p.Specifications)
                .Include(p => p.Attributes)
                .ThenInclude(a => a.Values)
                .Include(p => p.Variants)
                .ThenInclude(v => v.AttributeValues)
                .ThenInclude(av => av.ProductAttribute)
                .Include(p => p.ProductTags)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        
        public async Task<PagedResult<Domain.Entities.Product>> GetAllWithDetailsAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var query = _context.Products.AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var skip = (int)Math.Min(((long)request.Page - 1) * request.PageSize, int.MaxValue);

            var pageIds = await query
                .OrderBy(p => p.ProductId)
                .Skip(skip)
                .Take(request.PageSize)
                .Select(p => p.ProductId)
                .ToListAsync(cancellationToken);

            var products = await _context.Products
                .AsNoTracking()
                .AsSplitQuery()
                .Where(p => pageIds.Contains(p.ProductId))
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .Include(p => p.Specifications)
                .Include(p => p.Attributes)
                .ThenInclude(a => a.Values)
                .Include(p => p.Variants)
                .ThenInclude(v => v.AttributeValues)
                .ThenInclude(av => av.ProductAttribute)
                .Include(p => p.ProductTags)
                .ToListAsync(cancellationToken);

            var positions = pageIds
                .Select((id, index) => new { id, index })
                .ToDictionary(x => x.id, x => x.index);

            var orderedProducts = products
                .OrderBy(p => positions[p.ProductId])
                .ToList();

            return new PagedResult<Domain.Entities.Product>
            {
                Items = orderedProducts,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
        
        public async Task<IReadOnlyList<Domain.Entities.Product>> GetSimilarProductsAsync(int productId, int count = 8, CancellationToken cancellationToken = default) 
        { 
            count = Math.Clamp(count, 1, 20);
            
            var sourceProduct = await _context.Products
                .AsNoTracking()
                .Where(p => p.ProductId == productId)
                .Select(p => new 
                { 
                    p.ProductId, 
                    p.CategoryId, 
                    p.BrandId, 
                    p.ProductName 
                })
                .FirstOrDefaultAsync(cancellationToken);
            
            if (sourceProduct == null) 
                return Array.Empty<Domain.Entities.Product>();
            
            var sourceSpecificationCount = await _context.ProductSpecifications.CountAsync(s => s.ProductId == productId, cancellationToken);
            
            var escapedName = EscapeLikePattern(sourceProduct.ProductName.Trim()); 
            var namePattern = $"%{escapedName}%";
            
            var candidates = _context.Products
                .AsNoTracking()
                .Where(p => p.ProductId != productId)
                .Select(p => new 
                { 
                    Product = p,
                    
                    MatchingSpecificationCount = 
                        _context.ProductSpecifications.Count(candidateSpec => 
                            candidateSpec.ProductId == p.ProductId &&
                            _context.ProductSpecifications.Any(sourceSpec => 
                                sourceSpec.ProductId == productId && 
                                sourceSpec.Key == candidateSpec.Key && 
                                sourceSpec.Value == candidateSpec.Value)) 
                });
            
    var scoredProducts = candidates.Select(x => new
    {
        x.Product,
        Score = (x.Product.CategoryId == sourceProduct.CategoryId ? 40 : 0) + 
                (x.Product.BrandId == sourceProduct.BrandId ? 25 : 0) + 
                //Later we should alter this with pg_trgm 
                (EF.Functions.ILike(x.Product.ProductName, namePattern, "\\") ? 20 : 0) 
                +
                (sourceSpecificationCount == 0 ? 0
                    : x.MatchingSpecificationCount >= sourceSpecificationCount ? 15
                    : x.MatchingSpecificationCount * 15 / sourceSpecificationCount)
    });

    var productIds = await scoredProducts
        .Where(x => x.Score > 0)
        .OrderByDescending(x => x.Score)
        .ThenBy(x => x.Product.ProductId)
        .Take(count)
        .Select(x => x.Product.ProductId)
        .ToListAsync(cancellationToken);

    if (productIds.Count == 0)
        return Array.Empty<Domain.Entities.Product>();

    var products = await _context.Products
        .AsNoTracking()
        .AsSplitQuery()
        .Where(p => productIds.Contains(p.ProductId))
        .Include(p => p.Category)
        .Include(p => p.Brand)
        .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
        .Include(p => p.Specifications)
        .Include(p => p.Attributes)
            .ThenInclude(a => a.Values)
        .Include(p => p.Variants)
            .ThenInclude(v => v.AttributeValues)
                .ThenInclude(av => av.ProductAttribute)
        .Include(p => p.ProductTags)
        .ToListAsync(cancellationToken);

    var positions = productIds
        .Select((id, index) => new { id, index })
        .ToDictionary(x => x.id, x => x.index);

    return products
        .OrderBy(p => positions[p.ProductId])
        .ToList();
    
        }
        private static string EscapeLikePattern(string value) 
        { 
            return value
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_"); 
        } 
        public async Task<bool> IncrementViewCountAsync(int productId)
        {
            var affectedRows = await _context.Products
                .Where(p => p.ProductId == productId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        p => p.ViewCount,
                        p => p.ViewCount + 1));

            return affectedRows > 0;
        }
    } 
    
}
