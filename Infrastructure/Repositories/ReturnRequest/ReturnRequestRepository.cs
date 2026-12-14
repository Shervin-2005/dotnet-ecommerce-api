using Application.DTOs.Common;
using Application.Interfaces.ReturnRequest;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ReturnRequest;

public class ReturnRequestRepository : GenericRepository<Domain.Entities.ReturnRequest>, IReturnRequestRepository
{
    public ReturnRequestRepository(AppDbContext context) : base(context)
    {
    }

   

    public async Task<PagedResult<Domain.Entities.ReturnRequest>> GetAllWithDetailsAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.ReturnRequests.AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(((long)request.Page - 1) * request.PageSize, int.MaxValue);

        var pageIds = await query
            .OrderBy(x => x.RequestedAt)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var returnRequests = await _context.ReturnRequests
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x => pageIds.Contains(x.Id))
            .Include(x => x.Items)
            .ThenInclude(x => x.OrderItem)
            .Include(x => x.Items)
            .ThenInclude(x => x.Images)
            .ToListAsync(cancellationToken);

        var positions = pageIds
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);

        var orderedReturnRequests = returnRequests
            .OrderBy(x => positions[x.Id])
            .ToList();

        return new PagedResult<Domain.Entities.ReturnRequest>
        {
            Items = orderedReturnRequests,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Domain.Entities.ReturnRequest?> GetByReturnNumberAsync(string returnNumber)
    {
        return await _context.ReturnRequests
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.OrderItem)
            .Include(x => x.Items)
            .ThenInclude(x => x.Images)
            .FirstOrDefaultAsync(x => x.ReturnNumber == returnNumber);
    }

    public async Task<Domain.Entities.ReturnRequest?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.ReturnRequests
            .Include(x => x.Order)
            .Include(x => x.Items)
            .ThenInclude(x => x.OrderItem)
            .Include(x => x.Items)
            .ThenInclude(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<Domain.Entities.ReturnRequest>> GetByUserIdAsync(int userId)
    {
        return await _context.ReturnRequests
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Items)
            .ThenInclude(x => x.Images)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }
    public async Task<int> GetReservedOrReturnedQuantityAsync(int orderItemId)
    {
        return await _context.ReturnRequestItems
            .Where(x =>
                x.OrderItemId == orderItemId &&
                x.ReturnRequest.Status != ReturnStatus.Rejected &&
                x.ReturnRequest.Status != ReturnStatus.Cancelled)
            .SumAsync(x => (int?)x.Quantity) ?? 0;
    }
}