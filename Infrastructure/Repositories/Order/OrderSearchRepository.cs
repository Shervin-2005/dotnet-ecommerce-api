using Application.DTOs.Common;
using Application.DTOs.Order;
using Application.Interfaces.Order;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Order;

public class OrderSearchRepository : IOrderSearchRepository
{
    private readonly AppDbContext _context;

    public OrderSearchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Domain.Entities.Order>> SearchAsync(
        OrderSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders.AsNoTracking();

        // General search: order number, customer name, phone, and address.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = $"%{EscapeLikePattern(request.Search.Trim())}%";

            query = query.Where(o =>
                EF.Functions.ILike(o.OrderNumber, search, "\\") ||
                EF.Functions.ILike(o.PostalCode, search, "\\") ||
                EF.Functions.ILike(o.RecipientName, search, "\\") ||
                EF.Functions.ILike(o.PhoneNumber, search, "\\") ||
                EF.Functions.ILike(o.Province, search, "\\") ||
                EF.Functions.ILike(o.City, search, "\\") ||
                EF.Functions.ILike(o.User.FirstName ?? "", search, "\\") ||
                EF.Functions.ILike(o.User.LastName ?? "", search, "\\") ||
                EF.Functions.ILike(
                    (o.User.FirstName ?? "") + " " + (o.User.LastName ?? ""),
                    search,
                    "\\") ||
                EF.Functions.ILike(o.User.PhoneNumber, search, "\\"));
        }

        // Order number filter.
        if (!string.IsNullOrWhiteSpace(request.OrderNumber))
        {
            var orderNumber = $"%{EscapeLikePattern(request.OrderNumber.Trim())}%";

            query = query.Where(o =>
                EF.Functions.ILike(o.OrderNumber, orderNumber, "\\"));
        }
        
        //Postcode fileter
        if (!string.IsNullOrWhiteSpace(request.PostalCode))
        {
            var postalCode = $"%{EscapeLikePattern(request.PostalCode.Trim())}%";

            query = query.Where(o =>
                EF.Functions.ILike(o.PostalCode, postalCode, "\\"));
        }

        // Customer filter.
        if (request.UserId.HasValue)
        {
            query = query.Where(o => o.UserId == request.UserId.Value);
        }

        // Order status filter.
        if (request.Status.HasValue)
        {
            query = query.Where(o => o.Status == request.Status.Value);
        }

        // Creation date filters.
        if (request.FromDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt <= request.ToDate.Value);
        }

        // Total amount filters.
        if (request.MinTotalAmount.HasValue)
        {
            query = query.Where(o =>
                o.TotalAmount >= request.MinTotalAmount.Value);
        }

        if (request.MaxTotalAmount.HasValue)
        {
            query = query.Where(o =>
                o.TotalAmount <= request.MaxTotalAmount.Value);
        }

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

        var orders = await _context.Orders
            .AsNoTracking()
            .AsSplitQuery()
            .Where(o => pageIds.Contains(o.OrderId))
            .Include(o => o.User)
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

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}