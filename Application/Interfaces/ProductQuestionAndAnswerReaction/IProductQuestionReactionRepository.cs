using Application.DTOs.ProductQuestionAndAnswerReaction;
using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.ProductQuestionAndAnswerReaction;

public interface IProductQuestionReactionRepository
    : IGenericRepository<ProductQuestionReaction>
{
    Task<ProductQuestionReaction?> GetByQuestionAndUserAsync(
        int questionId,
        int userId);

    Task<List<ProductQuestionReactionCountDto>> GetCountsByQuestionIdsAsync(
        IReadOnlyCollection<int> questionIds);
    
    Task<Dictionary<int, bool>> GetUserReactionsByQuestionIdsAsync(
        IReadOnlyCollection<int> questionIds,
        int userId);
}