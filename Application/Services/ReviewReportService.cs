using Application.DTOs.Common;
using Application.DTOs.ReviewReport;
using Application.Interfaces.Common;
using Application.Interfaces.ReviewReport;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

public class ReviewReportService : IReviewReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReviewReportService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ReviewReportDto> CreateReportAsync(int reviewId, int userId, CreateReviewReportDto dto)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);

        if (review is null)
            throw new NotFoundException("Review not found.");

        if (review.Status != ReviewStatus.Approved)
            throw new ConflictException("Only approved reviews can be reported.");

        if (review.UserId == userId)
            throw new ConflictException("You cannot report your own review.");

        var existingReport = await _unitOfWork.ReviewReports.GetByReviewAndUserAsync(reviewId, userId);

        if (existingReport is not null)
            throw new ConflictException("You have already reported this review.");

        var reporter = await _unitOfWork.Users.GetByIdAsync(userId);

        if (reporter is null)
            throw new NotFoundException("User not found.");

        var report = new ReviewReport
        {
            ProductReviewId = reviewId,
            ReporterUserId = userId,
            ReporterUser = reporter,
            Reason = dto.Reason,
            Description = dto.Description,
            Status = ReviewReportStatus.Pending,
            ReportedReviewRating = review.Rating,
            ReportedReviewComment = review.Comment
        };

        await _unitOfWork.ReviewReports.AddAsync(report);

        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ReviewReportDto>(report);
    }

    public async Task<PagedResult<ReviewReportDto>> GetAllReportsAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ReviewReports.GetAllPagedAsync(request, cancellationToken);

        return new PagedResult<ReviewReportDto>
        {
            Items = _mapper.Map<List<ReviewReportDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
    
    public async Task<ReviewReportDto?> GetReportByIdAsync(int reportId)
    {
        var report = await _unitOfWork.ReviewReports.GetByIdAsync(reportId);

        return report is null ? null : _mapper.Map<ReviewReportDto>(report);
    }

    public async Task<ReviewReportDto?> GetMyReportByIdAsync(int reportId, int userId)
    {
        var report = await _unitOfWork.ReviewReports.GetByReviewAndUserAsync(reportId, userId);

        return report is null ? null : _mapper.Map<ReviewReportDto>(report);
    }


    public async Task<ReviewActionResult> DismissReportAsync(int reportId)
    {
        var report = await _unitOfWork.ReviewReports.GetByIdAsync(reportId);

        if (report is null)
            return ReviewActionResult.NotFound;

        if (report.Status != ReviewReportStatus.Pending)
            return ReviewActionResult.Forbidden;

        report.Status = ReviewReportStatus.Dismissed;
        report.ResolvedAt = DateTime.UtcNow;

        _unitOfWork.ReviewReports.Update(report);

        await _unitOfWork.SaveChangesAsync();

        return ReviewActionResult.Success;
    }

    public async Task<ReviewActionResult> ResolveReportAsync(int reportId)
    {
        var report = await _unitOfWork.ReviewReports.GetByIdAsync(reportId);

        if (report is null)
            return ReviewActionResult.NotFound;

        if (report.Status != ReviewReportStatus.Pending)
            return ReviewActionResult.Forbidden;

        if (!report.ProductReviewId.HasValue)
            return ReviewActionResult.Forbidden;

        var reviewId = report.ProductReviewId.Value;

        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);

        if (review is null)
            return ReviewActionResult.NotFound;

        var relatedReports = await _unitOfWork.ReviewReports.GetByReviewIdAsync(reviewId);

        foreach (var relatedReport in relatedReports)
        {
            if (relatedReport.Status != ReviewReportStatus.Pending)
                continue;

            relatedReport.Status = ReviewReportStatus.Resolved;
            relatedReport.ResolvedAt = DateTime.UtcNow;

            _unitOfWork.ReviewReports.Update(relatedReport);
        }

        _unitOfWork.Reviews.Delete(review);

        await _unitOfWork.SaveChangesAsync();

        return ReviewActionResult.Success;
    }
}