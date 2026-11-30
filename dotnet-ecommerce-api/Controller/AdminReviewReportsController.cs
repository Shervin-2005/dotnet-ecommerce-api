using Application.DTOs.Common;
using Application.DTOs.ReviewReport;
using Application.Interfaces.ReviewReport;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize(Roles = "Admin")]
public class AdminReviewReportsController : BaseController
{
    private readonly IReviewReportService _reviewReportService;

    public AdminReviewReportsController(IReviewReportService reviewReportService)
    {
        _reviewReportService = reviewReportService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReviewReportDto>>> GetAll([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
    {
        var reports = await _reviewReportService.GetAllReportsAsync(request, cancellationToken);

        return Ok(reports);
    }

    [HttpGet("{reportId:int}")]
    public async Task<ActionResult<ReviewReportDto>> GetById(int reportId)
    {
        var report = await _reviewReportService.GetReportByIdAsync(reportId);

        if (report is null)
            return NotFound();

        return Ok(report);
    }
    
    [HttpPut("{reportId:int}/dismiss")]
    public async Task<IActionResult> Dismiss(int reportId)
    {
        var result = await _reviewReportService.DismissReportAsync(reportId);

        return result switch
        {
            ReviewActionResult.Success => NoContent(),
            ReviewActionResult.NotFound => NotFound(),
            ReviewActionResult.Forbidden => Conflict(),
            _ => BadRequest()
        };
    }

    [HttpPut("{reportId:int}/resolve")]
    public async Task<IActionResult> Resolve(int reportId)
    {
        var result = await _reviewReportService.ResolveReportAsync(reportId);

        return result switch
        {
            ReviewActionResult.Success => NoContent(),
            ReviewActionResult.NotFound => NotFound(),
            ReviewActionResult.Forbidden => Conflict(),
            _ => BadRequest()
        };
    }
}