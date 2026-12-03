using Application.DTOs.ProductQuestionAndAnswerReaction;
using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.ProductQuestionAndAnswerReaction;

public interface IProductQuestionAnswerReactionRepository
    : IGenericRepository<ProductQuestionAnswerReaction>
{
    Task<ProductQuestionAnswerReaction?> GetByAnswerAndUserAsync(
        int answerId,
        int userId);

    Task<List<ProductQuestionAnswerReactionCountDto>> GetCountsByAnswerIdsAsync(
        IReadOnlyCollection<int> answerIds);
    
    Task<Dictionary<int, bool>> GetUserReactionsByAnswerIdsAsync(
        IReadOnlyCollection<int> answerIds,
        int userId);
}