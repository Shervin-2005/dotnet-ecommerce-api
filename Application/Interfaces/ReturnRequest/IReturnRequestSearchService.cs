using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;

namespace Application.Interfaces.ReturnRequest;

public interface IReturnRequestSearchService
{
    Task<PagedResult<ReturnRequestDto>> SearchAsync(
        ReturnRequestSearchRequest request,
        CancellationToken cancellationToken = default);
}