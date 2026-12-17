using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using AutoMapper;

namespace Application.Services;

public class QuestionSearchService : IQuestionSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public QuestionSearchService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductQuestionDto>> SearchAsync(
        QuestionSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.QuestionSearches.SearchAsync(
            request,
            cancellationToken);

        var questions = _mapper.Map<List<ProductQuestionDto>>(result.Items);

        await EnrichWithReactionsAsync(questions, userId);

        return new PagedResult<ProductQuestionDto>
        {
            Items = questions,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private async Task EnrichWithReactionsAsync(
        List<ProductQuestionDto> questions,
        int? userId)
    {
        if (questions.Count == 0)
            return;

        var questionIds = questions
            .Select(q => q.ProductQuestionId)
            .ToList();

        var counts = await _unitOfWork.ProductQuestionReactions
            .GetCountsByQuestionIdsAsync(questionIds);

        var countsDictionary = counts.ToDictionary(
            r => r.ProductQuestionId);

        Dictionary<int, bool> userReactions = new();

        if (userId.HasValue)
        {
            userReactions = await _unitOfWork.ProductQuestionReactions
                .GetUserReactionsByQuestionIdsAsync(
                    questionIds,
                    userId.Value);
        }

        foreach (var question in questions)
        {
            if (countsDictionary.TryGetValue(
                    question.ProductQuestionId,
                    out var count))
            {
                question.LikeCount = count.LikeCount;
                question.DislikeCount = count.DislikeCount;
            }

            if (userReactions.TryGetValue(
                    question.ProductQuestionId,
                    out var isLike))
            {
                question.CurrentUserReaction = isLike;
            }
        }
    }
}