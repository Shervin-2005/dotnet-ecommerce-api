using Application.DTOs.Common;
using Application.Interfaces.Order;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Order;

public class OrderRepository : GenericRepository<Domain.Entities.Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Domain.Entities.Order?> GetByIdWithDetailsAsync(int orderId) =>
        await _dbSet
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Items)
            .ThenInclude(i => i.ProductVariant)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    
    public async Task<Domain.Entities.Order?> GetByIdWithItemsAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }
    
    public async Task<Domain.Entities.Order?> GetByOrderNumberWithDetailsAsync(string orderNumber)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Items)
            .ThenInclude(x => x.ProductVariant)
            .SingleOrDefaultAsync(x => x.OrderNumber == orderNumber);
    }

    public async Task<PagedResult<Domain.Entities.Order>> GetByUserIdPagedWithDetailsAsync(int userId, PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(o => o.UserId == userId);

        return await GetPagedOrdersAsync(query, request, cancellationToken);
    }

    public async Task<PagedResult<Domain.Entities.Order>> GetAllPagedWithDetailsAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await GetPagedOrdersAsync(_dbSet, request, cancellationToken);
    }

    private async Task<PagedResult<Domain.Entities.Order>> GetPagedOrdersAsync(IQueryable<Domain.Entities.Order> query, PaginationRequest request, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var pageIds = await query
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.OrderId)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(o => o.OrderId)
            .ToListAsync(cancellationToken);

        var orders = await _dbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Where(o => pageIds.Contains(o.OrderId))
            .Include(o => o.Items)
            .ThenInclude(i => i.ProductVariant)
            .ToListAsync(cancellationToken);

        var positions = pageIds
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);

        var orderedOrders = orders
            .OrderBy(o => positions[o.OrderId])
            .ToList();

        return new PagedResult<Domain.Entities.Order>
        {
            Items = orderedOrders,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<Domain.Entities.Order>> GetPendingOrdersOlderThanAsync(DateTime expirationTime)
    {
        return await _dbSet
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Items)
            .ThenInclude(i => i.ProductVariant)
            .Where(o =>
                o.Status == Domain.Enums.OrderStatus.Pending &&
                o.CreatedAt <= expirationTime)
            .ToListAsync();
    }
    
    public async Task<bool> HasUserPurchasedProductAsync(int userId, int productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            o => o.UserId == userId &&
                 o.Status == OrderStatus.Delivered &&
                 o.Items.Any(i => i.ProductId == productId),
            cancellationToken);
    }
}