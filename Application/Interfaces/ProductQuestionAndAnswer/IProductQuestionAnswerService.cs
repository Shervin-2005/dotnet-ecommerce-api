using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Enums;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IProductQuestionAnswerService
{
    Task<PagedResult<ProductQuestionAnswerDto>> GetByQuestionAsync(
        int questionId,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null);

    Task<ProductQuestionAnswerDto> CreateAsync(
        int questionId,
        int userId,
        bool isAdmin,
        CreateProductQuestionAnswerDto dto);
    
    Task<ProductQuestionAndAnswerActionResult> UpdateAsync(
        int answerId,
        int userId,
        UpdateProductQuestionAnswerDto dto);
    
    Task<ProductQuestionAndAnswerActionResult> DeleteAsync(int answerId, int userId);
    
    Task<ProductQuestionAndAnswerActionResult> AdminDeleteAsync(int answerId);
    
    Task<ProductQuestionAndAnswerActionResult> ApproveAsync(int answerId);
    
    Task<ProductQuestionAndAnswerActionResult> RejectAsync(int answerId);
    
    Task<PagedResult<ProductQuestionAnswerDto>> GetByStatusAsync(
        ProductQuestionAndAnswerStatus status,
        PaginationRequest request,
        CancellationToken cancellationToken = default);
}