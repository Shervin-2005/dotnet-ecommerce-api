using Application.Interfaces.Common;
using Application.Interfaces.ReviewReaction;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class ReviewReactionService : IReviewReactionService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewReactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<ReviewReactionResult> LikeAsync(int reviewId, int userId)
    {
        return SetReactionAsync(reviewId, userId, true);
    }

    public Task<ReviewReactionResult> DislikeAsync(int reviewId, int userId)
    {
        return SetReactionAsync(reviewId, userId, false);
    }

    public async Task<ReviewReactionResult> RemoveReactionAsync(int reviewId, int userId)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);

        if (review is null || review.Status != ReviewStatus.Approved)
            return ReviewReactionResult.NotFound;

        var reaction = await _unitOfWork.ReviewReactions.GetByReviewAndUserAsync(reviewId, userId);

        if (reaction is null)
            return ReviewReactionResult.Conflict;

        _unitOfWork.ReviewReactions.Delete(reaction);

        await _unitOfWork.SaveChangesAsync();

        return ReviewReactionResult.Success;
    }

    private async Task<ReviewReactionResult> SetReactionAsync(int reviewId, int userId, bool isLike)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);

        if (review is null || review.Status != ReviewStatus.Approved)
            return ReviewReactionResult.NotFound;

        var reaction = await _unitOfWork.ReviewReactions.GetByReviewAndUserAsync(reviewId, userId);

        if (reaction is null)
        {
            reaction = new ReviewReaction
            {
                ProductReviewId = reviewId,
                UserId = userId,
                IsLike = isLike
            };

            await _unitOfWork.ReviewReactions.AddAsync(reaction);
        }
        else if (reaction.IsLike == isLike)
        {
            // Clicking the same reaction again removes it.
            _unitOfWork.ReviewReactions.Delete(reaction);
        }
        else
        {
            // Switch between Like and Dislike.
            reaction.IsLike = isLike;
            _unitOfWork.ReviewReactions.Update(reaction);
        }

        await _unitOfWork.SaveChangesAsync();

        return ReviewReactionResult.Success;
    }
}