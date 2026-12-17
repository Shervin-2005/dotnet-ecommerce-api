using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IQuestionSearchService
{
    Task<PagedResult<ProductQuestionDto>> SearchAsync(
        QuestionSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default);
}