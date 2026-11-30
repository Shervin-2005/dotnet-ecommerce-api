using System.Security.Claims;
using Application.DTOs.ReviewReport;
using Application.Interfaces.ReviewReport;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize]
public class ReviewReportsController : BaseController
{
    private readonly IReviewReportService _reviewReportService;

    public ReviewReportsController(IReviewReportService reviewReportService)
    {
        _reviewReportService = reviewReportService;
    }

    [HttpPost("{reviewId:int}/reports")]
    public async Task<ActionResult<ReviewReportDto>> CreateReport(int reviewId, CreateReviewReportDto dto)
    { 
        var report = await _reviewReportService.CreateReportAsync(reviewId, GetUserId(), dto);

        return CreatedAtAction(
            nameof(GetMyReportById),
            new { reportId = report.ReviewReportId },
            report);
    }
    
    [HttpGet("{reportId:int}")]
    public async Task<ActionResult<ReviewReportDto>> GetMyReportById(int reportId)
    {
        var report = await _reviewReportService.GetMyReportByIdAsync(reportId, GetUserId());

        if (report is null)
            return NotFound();

        return Ok(report);
    }
    
    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}