using Application.DTOs.ReviewReport;
using Application.DTOs.Common;
using Domain.Enums;

namespace Application.Interfaces.ReviewReport;

public interface IReviewReportService
{
    Task<ReviewReportDto> CreateReportAsync(int reviewId, int userId, CreateReviewReportDto dto);
    Task<PagedResult<ReviewReportDto>> GetAllReportsAsync(PaginationRequest request, CancellationToken cancellationToken = default);
    Task<ReviewReportDto?> GetReportByIdAsync(int reportId);
    Task<ReviewReportDto?> GetMyReportByIdAsync(int reportId, int userId);
    Task<ReviewActionResult> DismissReportAsync(int reportId);
    Task<ReviewActionResult> ResolveReportAsync(int reportId);
}