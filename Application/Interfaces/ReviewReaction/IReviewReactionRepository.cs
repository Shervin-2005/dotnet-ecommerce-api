using Application.DTOs.ReviewReaction;
using Application.Interfaces.Common;

namespace Application.Interfaces.ReviewReaction;

public interface IReviewReactionRepository : IGenericRepository<Domain.Entities.ReviewReaction>
{
    Task<Domain.Entities.ReviewReaction?> GetByReviewAndUserAsync(int reviewId, int userId);
    Task<List<ReviewReactionCountDto>> GetCountsByReviewIdsAsync(IReadOnlyCollection<int> reviewIds);
    Task<Dictionary<int, bool>> GetUserReactionsByReviewIdsAsync(IReadOnlyCollection<int> reviewIds, int userId);
}