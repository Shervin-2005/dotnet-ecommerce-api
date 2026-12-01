using Domain.Enums;

namespace Application.Interfaces.ReviewReaction;

public interface IReviewReactionService
{
    Task<ReviewReactionResult> LikeAsync(int reviewId, int userId);

    Task<ReviewReactionResult> DislikeAsync(int reviewId, int userId);

    Task<ReviewReactionResult> RemoveReactionAsync(int reviewId, int userId);
}