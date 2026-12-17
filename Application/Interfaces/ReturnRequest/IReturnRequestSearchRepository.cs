using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;

namespace Application.Interfaces.ReturnRequest;

public interface IReturnRequestSearchRepository
{
    Task<PagedResult<Domain.Entities.ReturnRequest>> SearchAsync(
        ReturnRequestSearchRequest request,
        CancellationToken cancellationToken = default);
}