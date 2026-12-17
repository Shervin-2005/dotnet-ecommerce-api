using Application.DTOs.Common;
using Application.DTOs.Review;
using Application.Interfaces.Common;
using Application.Interfaces.Review;
using AutoMapper;

namespace Application.Services;

public class ReviewSearchService : IReviewSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReviewSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReviewDto>> SearchAsync(
        ReviewSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ReviewSearches.SearchAsync(
            request, cancellationToken);

        var reviews = _mapper.Map<List<ReviewDto>>(result.Items);

        await EnrichWithReactionsAsync(reviews, userId);

        return new PagedResult<ReviewDto>
        {
            Items = reviews,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private async Task EnrichWithReactionsAsync(
        List<ReviewDto> reviews,
        int? userId)
    {
        if (reviews.Count == 0)
            return;

        var reviewIds = reviews
            .Select(r => r.ProductReviewId)
            .ToList();

        var counts = await _unitOfWork.ReviewReactions
            .GetCountsByReviewIdsAsync(reviewIds);

        var countsDictionary = counts.ToDictionary(
            r => r.ProductReviewId);

        Dictionary<int, bool> userReactions = new();

        if (userId.HasValue)
        {
            userReactions = await _unitOfWork.ReviewReactions
                .GetUserReactionsByReviewIdsAsync(
                    reviewIds, userId.Value);
        }

        foreach (var review in reviews)
        {
            if (countsDictionary.TryGetValue(
                review.ProductReviewId, out var count))
            {
                review.LikeCount = count.LikeCount;
                review.DislikeCount = count.DislikeCount;
            }

            if (userReactions.TryGetValue(
                review.ProductReviewId, out var isLike))
            {
                review.CurrentUserReaction = isLike;
            }
        }
    }
}