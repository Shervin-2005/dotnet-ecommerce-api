using Application.DTOs.Common;
using Application.Interfaces.Common;

namespace Application.Interfaces.ReturnRequest;

public interface IReturnRequestRepository : IGenericRepository<Domain.Entities.ReturnRequest>
{
    Task<PagedResult<Domain.Entities.ReturnRequest>> GetAllWithDetailsAsync(PaginationRequest request, CancellationToken cancellationToken = default);    Task<Domain.Entities.ReturnRequest?> GetByReturnNumberAsync(string returnNumber);
    Task<Domain.Entities.ReturnRequest?> GetByIdWithDetailsAsync(int id);
    Task<IReadOnlyList<Domain.Entities.ReturnRequest>> GetByUserIdAsync(int userId);
    Task<int> GetReservedOrReturnedQuantityAsync(int orderItemId);
}