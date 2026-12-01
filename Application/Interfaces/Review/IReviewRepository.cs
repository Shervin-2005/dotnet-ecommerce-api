using Application.DTOs.Common;
using Application.Interfaces.Common;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Review
{
    public interface IReviewRepository : IGenericRepository<Domain.Entities.Review>
    {
        Task<PagedResult<Domain.Entities.Review>> GetAllPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);
      
        Task<PagedResult<Domain.Entities.Review>> GetByStatusPagedAsync(ReviewStatus status, PaginationRequest request, CancellationToken cancellationToken = default);

        Task<Domain.Entities.Review?> GetByProductAndUserAsync(int productId, int userId);
        
        Task<List<Domain.Entities.Review>> GetByProductAsync(int productId);
        
        Task<Dictionary<int, (double AverageRating, int Count)>> GetRatingSummariesAsync(IEnumerable<int> productIds);

        Task<Domain.Entities.Review?> GetByIdWithUserAsync(int reviewId);
    }
}