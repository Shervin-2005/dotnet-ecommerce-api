using Application.DTOs.Common;
using Domain.Entities;
using Domain.Enums;
using Application.Interfaces.Common;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IProductQuestionRepository : IGenericRepository<ProductQuestion>
{
    Task<PagedResult<ProductQuestion>> GetByProductPagedAsync(
        int productId,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ProductQuestion>> GetByStatusPagedAsync(
        ProductQuestionAndAnswerStatus andAnswerStatus,
        PaginationRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductQuestion?> GetByIdWithDetailsAsync(
        int questionId,
        CancellationToken cancellationToken = default);

    Task<ProductQuestion?> GetByIdForUserAsync(
        int questionId,
        int userId,
        CancellationToken cancellationToken = default);
}