using Application.DTOs.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/admin/product-question-answers")]
[Authorize(Roles = "Admin")]
public class AdminProductQuestionAnswersController : BaseController
{
    private readonly IProductQuestionAnswerService _answerService;

    public AdminProductQuestionAnswersController(IProductQuestionAnswerService answerService)
    {
        _answerService = answerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetByStatus(
        [FromQuery] ProductQuestionAndAnswerStatus status,
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(status))
            return BadRequest("Invalid answer status.");

        var result = await _answerService.GetByStatusAsync(status, request, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{answerId:int}/approve")]
    public async Task<IActionResult> Approve(int answerId)
    {
        var result = await _answerService.ApproveAsync(answerId);

        return MapResult(result);
    }

    [HttpPatch("{answerId:int}/reject")]
    public async Task<IActionResult> Reject(int answerId)
    {
        var result = await _answerService.RejectAsync(answerId);

        return MapResult(result);
    }

    [HttpDelete("{answerId:int}")]
    public async Task<IActionResult> Delete(int answerId)
    {
        var result = await _answerService.AdminDeleteAsync(answerId);

        return MapResult(result);
    }

    private IActionResult MapResult(
        ProductQuestionAndAnswerActionResult result)
    {
        return result switch
        {
            ProductQuestionAndAnswerActionResult.Success => NoContent(),
            ProductQuestionAndAnswerActionResult.NotFound => NotFound(),
            ProductQuestionAndAnswerActionResult.Forbidden => Forbid(),
            ProductQuestionAndAnswerActionResult.Conflict => Conflict(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}