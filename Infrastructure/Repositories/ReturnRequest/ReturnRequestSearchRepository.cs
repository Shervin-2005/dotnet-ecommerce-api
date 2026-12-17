using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;
using Application.Interfaces.ReturnRequest;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ReturnRequest;

public class ReturnRequestSearchRepository : IReturnRequestSearchRepository
{
    private readonly AppDbContext _context;

    public ReturnRequestSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.ReturnRequest>> SearchAsync(
        ReturnRequestSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ReturnRequests
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = EscapeLikePattern(request.Search.Trim());
            var pattern = $"%{search}%";

            query = query.Where(r =>
                EF.Functions.ILike(r.ReturnNumber, pattern, "\\") ||
                EF.Functions.ILike(r.Order.OrderNumber, pattern, "\\") ||
                EF.Functions.ILike(r.User.FirstName ?? "", pattern, "\\") ||
                EF.Functions.ILike(r.User.LastName ?? "", pattern, "\\") ||
                EF.Functions.ILike(
                    (r.User.FirstName ?? "") + " " + (r.User.LastName ?? ""),
                    pattern,
                    "\\") ||
                EF.Functions.ILike(r.User.PhoneNumber, pattern, "\\") ||
                r.Items.Any(i =>
                    EF.Functions.ILike(i.OrderItem.ProductName, pattern, "\\")));
        }

        if (!string.IsNullOrWhiteSpace(request.ReturnNumber))
        {
            var returnNumber = EscapeLikePattern(request.ReturnNumber.Trim());

            query = query.Where(r =>
                EF.Functions.ILike(r.ReturnNumber, $"%{returnNumber}%", "\\"));
        }

        if (request.OrderId.HasValue)
            query = query.Where(r => r.OrderId == request.OrderId.Value);

        if (request.UserId.HasValue)
            query = query.Where(r => r.UserId == request.UserId.Value);

        if (request.Status.HasValue)
            query = query.Where(r => r.Status == request.Status.Value);

        if (request.FromDate.HasValue)
            query = query.Where(r => r.RequestedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(r => r.RequestedAt <= request.ToDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var ids = await query
            .OrderByDescending(r => r.RequestedAt)
            .ThenByDescending(r => r.Id)
            .Select(r => r.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = await _context.ReturnRequests
            .AsNoTracking()
            .Where(r => ids.Contains(r.Id))
            .Include(r => r.User)
            .Include(r => r.Order)
            .Include(r => r.Items)
                .ThenInclude(i => i.OrderItem)
            .Include(r => r.Items)
                .ThenInclude(i => i.Images)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var orderedItems = ids
            .Join(items, id => id, item => item.Id, (_, item) => item)
            .ToList();

        return new PagedResult<Domain.Entities.ReturnRequest>
        {
            Items = orderedItems,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}