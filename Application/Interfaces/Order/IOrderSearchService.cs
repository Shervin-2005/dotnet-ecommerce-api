using Application.DTOs.Common;
using Application.DTOs.Order;

namespace Application.Interfaces.Order;

public interface IOrderSearchService
{
    Task<PagedResult<OrderDto>> SearchAsync(OrderSearchRequest request, CancellationToken cancellationToken = default);
}