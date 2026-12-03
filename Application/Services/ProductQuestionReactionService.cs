using Domain.Enums;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Domain.Entities;

namespace Application.Services;

public class ProductQuestionReactionService : IProductQuestionReactionService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductQuestionReactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReactionResult> ToggleAsync(int questionId, int userId, bool isLike)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null || question.Status != ProductQuestionAndAnswerStatus.Approved)
            return ReactionResult.NotFound;
        

        var existingReaction = await _unitOfWork.ProductQuestionReactions.GetByQuestionAndUserAsync(questionId, userId);

        if (existingReaction is null)
        {
            var reaction = new ProductQuestionReaction
            {
                ProductQuestionId = questionId,
                UserId = userId,
                IsLike = isLike,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ProductQuestionReactions.AddAsync(reaction);
        }
        else if (existingReaction.IsLike == isLike)
        {
            _unitOfWork.ProductQuestionReactions.Delete(existingReaction);
        }
        else
        {
            existingReaction.IsLike = isLike;
        }

        await _unitOfWork.SaveChangesAsync();

        return ReactionResult.Success;
    }
}