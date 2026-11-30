using Application.DTOs.Common;
using Application.Interfaces.Common;

namespace Application.Interfaces.ReviewReport;

public interface IReviewReportRepository : IGenericRepository<Domain.Entities.ReviewReport>
{
    Task<Domain.Entities.ReviewReport?> GetByReviewAndUserAsync(int reviewId, int userId);
    Task<List<Domain.Entities.ReviewReport>> GetByReviewIdAsync(int reviewId);
    Task<Domain.Entities.ReviewReport?> GetByIdWithReporterAsync(int reportId);
    Task<PagedResult<Domain.Entities.ReviewReport>> GetAllPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);
}