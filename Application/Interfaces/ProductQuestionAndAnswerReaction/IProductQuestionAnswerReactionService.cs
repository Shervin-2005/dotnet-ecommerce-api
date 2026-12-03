using Domain.Enums;

namespace Application.Interfaces.ProductQuestionAndAnswerReaction;

public interface IProductQuestionAnswerReactionService
{
    Task<ReactionResult> ToggleAsync(
        int answerId,
        int userId,
        bool isLike);
}