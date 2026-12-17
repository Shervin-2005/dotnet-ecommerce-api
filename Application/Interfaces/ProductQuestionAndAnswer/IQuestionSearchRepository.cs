using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Entities;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IQuestionSearchRepository
{
    Task<PagedResult<ProductQuestion>> SearchAsync(
        QuestionSearchRequest request,
        CancellationToken cancellationToken = default);
}