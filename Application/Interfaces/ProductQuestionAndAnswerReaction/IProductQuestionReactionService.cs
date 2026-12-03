using Domain.Enums;

namespace Application.Interfaces.ProductQuestionAndAnswerReaction;

public interface IProductQuestionReactionService
{
    Task<ReactionResult> ToggleAsync(
        int questionId,
        int userId,
        bool isLike);
}