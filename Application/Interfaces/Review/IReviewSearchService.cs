using Application.DTOs.Common;
using Application.DTOs.Review;

namespace Application.Interfaces.Review;

public interface IReviewSearchService
{
    Task<PagedResult<ReviewDto>> SearchAsync(
        ReviewSearchRequest request,
        int? userId = null,
        CancellationToken cancellationToken = default);
    
}