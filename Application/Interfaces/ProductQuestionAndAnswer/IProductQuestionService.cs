using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Enums;
using Domain.Enums;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IProductQuestionService
{
    Task<PagedResult<ProductQuestionDto>> GetByProductAsync(
        int productId,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null);

    Task<PagedResult<ProductQuestionDto>> GetByStatusAsync(
        ProductQuestionAndAnswerStatus andAnswerStatus,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null);

    Task<ProductQuestionDto> GetByIdAsync(
        int questionId,
        CancellationToken cancellationToken = default,
        int? userId = null);

    Task<ProductQuestionDto> CreateAsync(
        int productId,
        int userId,
        CreateProductQuestionDto dto);

    Task<ProductQuestionAndAnswerActionResult> UpdateAsync(
        int questionId,
        int userId,
        UpdateProductQuestionDto dto);

    Task<ProductQuestionAndAnswerActionResult> DeleteAsync(
        int questionId,
        int userId);

    Task<ProductQuestionAndAnswerActionResult> AdminDeleteAsync(int questionId);

    Task<ProductQuestionAndAnswerActionResult> ApproveAsync(int questionId);

    Task<ProductQuestionAndAnswerActionResult> RejectAsync(int questionId);
}