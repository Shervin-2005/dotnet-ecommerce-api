using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using AutoMapper;

namespace Application.Services;

public class AnswerSearchService : IAnswerSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AnswerSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductQuestionAnswerDto>> SearchAsync(
        AnswerSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.AnswerSearches.SearchAsync(
            request,
            cancellationToken);

        var answers = _mapper.Map<List<ProductQuestionAnswerDto>>(result.Items);

        await EnrichWithReactionsAsync(answers, userId);

        return new PagedResult<ProductQuestionAnswerDto>
        {
            Items = answers,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private async Task EnrichWithReactionsAsync(
        List<ProductQuestionAnswerDto> answers,
        int? userId)
    {
        if (answers.Count == 0)
            return;

        var answerIds = answers
            .Select(a => a.ProductQuestionAnswerId)
            .ToList();

        var counts = await _unitOfWork.ProductQuestionAnswerReactions
            .GetCountsByAnswerIdsAsync(answerIds);

        var countsDictionary = counts.ToDictionary(
            r => r.ProductQuestionAnswerId);

        Dictionary<int, bool> userReactions = new();

        if (userId.HasValue)
        {
            userReactions = await _unitOfWork.ProductQuestionAnswerReactions
                .GetUserReactionsByAnswerIdsAsync(
                    answerIds,
                    userId.Value);
        }

        foreach (var answer in answers)
        {
            if (countsDictionary.TryGetValue(
                    answer.ProductQuestionAnswerId,
                    out var count))
            {
                answer.LikeCount = count.LikeCount;
                answer.DislikeCount = count.DislikeCount;
            }

            if (userReactions.TryGetValue(
                    answer.ProductQuestionAnswerId,
                    out var isLike))
            {
                answer.CurrentUserReaction = isLike;
            }
        }
    }
}