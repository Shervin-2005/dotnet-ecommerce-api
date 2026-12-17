using Application.DTOs.Common;
using Application.DTOs.Review;

namespace Application.Interfaces.Review;

public interface IReviewSearchRepository
{
    Task<PagedResult<Domain.Entities.Review>> SearchAsync(ReviewSearchRequest request, CancellationToken cancellationToken = default);
}