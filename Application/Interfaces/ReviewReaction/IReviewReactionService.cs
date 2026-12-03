using Domain.Enums;

namespace Application.Interfaces.ReviewReaction;

public interface IReviewReactionService
{
    Task<ReactionResult> LikeAsync(int reviewId, int userId);

    Task<ReactionResult> DislikeAsync(int reviewId, int userId);

    Task<ReactionResult> RemoveReactionAsync(int reviewId, int userId);
}