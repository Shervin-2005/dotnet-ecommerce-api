using Application.DTOs.Common;
using Application.Interfaces.Common;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IProductQuestionAnswerRepository
    : IGenericRepository<ProductQuestionAnswer>
{
    Task<PagedResult<ProductQuestionAnswer>> GetByQuestionPagedAsync(
        int questionId,
        PaginationRequest request,
        CancellationToken cancellationToken = default);
    
    Task<PagedResult<ProductQuestionAnswer>> GetByStatusPagedAsync(
        ProductQuestionAndAnswerStatus status,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductQuestionAnswer?> GetByIdWithDetailsAsync(
        int answerId,
        CancellationToken cancellationToken = default);

    Task<ProductQuestionAnswer?> GetByIdForUserAsync(
        int answerId,
        int userId,
        CancellationToken cancellationToken = default);
}