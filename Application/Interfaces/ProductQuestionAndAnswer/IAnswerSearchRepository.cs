using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Entities;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IAnswerSearchRepository
{
    Task<PagedResult<ProductQuestionAnswer>> SearchAsync(
        AnswerSearchRequest request,
        CancellationToken cancellationToken = default);
}