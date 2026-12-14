using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;

namespace Application.Interfaces.ReturnRequest;

public interface IReturnService
{
    Task<ReturnRequestDto> CreateAsync(int userId, CreateReturnRequestDto dto);
    Task<IReadOnlyList<ReturnRequestDto>> GetMyReturnsAsync(int userId);
    Task<ReturnRequestDto> GetMyReturnByIdAsync(int userId, int returnRequestId);
    Task<ReturnRequestDto> GetMyReturnByNumberAsync(int userId, string returnNumber);
    Task CancelAsync(int userId, int returnRequestId);
    Task<PagedResult<ReturnRequestDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default);
    Task<ReturnRequestDto> GetByIdAsync(int returnRequestId);
    Task ApproveAsync(int returnRequestId, string? adminNote);
    Task RejectAsync(int returnRequestId, string adminNote);
    Task MarkAsInTransitAsync(int returnRequestId);
    Task MarkAsReceivedAsync(int returnRequestId);
    Task CompleteInspectionAsync(int returnRequestId, List<InspectReturnItemDto> items, string? adminNote);
    Task CompleteAsync(int returnRequestId);
    Task MarkAsRefundedAsync(int returnRequestId);
}