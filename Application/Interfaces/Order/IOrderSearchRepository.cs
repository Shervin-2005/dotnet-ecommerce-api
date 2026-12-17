using Application.DTOs.Common;
using Application.DTOs.Order;

namespace Application.Interfaces.Order;

public interface IOrderSearchRepository
{
    Task<PagedResult<Domain.Entities.Order>> SearchAsync(OrderSearchRequest request, CancellationToken cancellationToken = default);
}