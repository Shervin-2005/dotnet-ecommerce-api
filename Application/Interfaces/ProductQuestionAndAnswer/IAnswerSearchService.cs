using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;

namespace Application.Interfaces.ProductQuestionAndAnswer;

public interface IAnswerSearchService
{
    Task<PagedResult<ProductQuestionAnswerDto>> SearchAsync(
        AnswerSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default);
}