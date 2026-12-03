using Domain.Enums;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class ProductQuestionAnswerReactionService : IProductQuestionAnswerReactionService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductQuestionAnswerReactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReactionResult> ToggleAsync(int answerId, int userId, bool isLike)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdWithDetailsAsync(answerId);

        if (
            answer is null 
            || answer.ProductQuestion.Status != ProductQuestionAndAnswerStatus.Approved 
            || answer.ProductQuestion.Status != ProductQuestionAndAnswerStatus.Approved)
            return ReactionResult.NotFound;
        

        var existingReaction = await _unitOfWork.ProductQuestionAnswerReactions
            .GetByAnswerAndUserAsync(answerId, userId);

        if (existingReaction is null)
        {
            var reaction = new ProductQuestionAnswerReaction
            {
                ProductQuestionAnswerId = answerId,
                UserId = userId,
                IsLike = isLike,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ProductQuestionAnswerReactions.AddAsync(reaction);
        }
        else if (existingReaction.IsLike == isLike)
        {
            _unitOfWork.ProductQuestionAnswerReactions.Delete(existingReaction);
        }
        else
        {
            existingReaction.IsLike = isLike;
        }

        await _unitOfWork.SaveChangesAsync();

        return ReactionResult.Success;
    }
}