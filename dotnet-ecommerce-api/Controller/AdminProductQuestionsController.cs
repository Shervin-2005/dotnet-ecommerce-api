using Application.DTOs.Common;
using Domain.Enums;
using Application.Interfaces.ProductQuestionAndAnswer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/admin/product-questions")]
[Authorize(Roles = "Admin")]
public class AdminProductQuestionsController : BaseController
{
    private readonly IProductQuestionService _questionService;
    private readonly IProductQuestionAnswerService _answerService;

    public AdminProductQuestionsController(IProductQuestionService questionService, IProductQuestionAnswerService answerService)
    {
        _questionService = questionService;
        _answerService = answerService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetByStatus(
        [FromQuery] ProductQuestionAndAnswerStatus andAnswerStatus,
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(andAnswerStatus)) return BadRequest("Invalid question status.");

        var result = await _questionService.GetByStatusAsync(andAnswerStatus, request, cancellationToken);

        return Ok(result);
    }
    
    [HttpPatch("{questionId:int}/approve")]
    public async Task<IActionResult> Approve(int questionId)
    {
        var result = await _questionService.ApproveAsync(questionId);

        return MapQuestionResult(result);
    }
    
    [HttpPatch("{questionId:int}/reject")]
    public async Task<IActionResult> Reject(int questionId)
    {
        var result = await _questionService.RejectAsync(questionId);

        return MapQuestionResult(result);
    }
    
    [HttpDelete("{questionId:int}")]
    public async Task<IActionResult> DeleteQuestion(int questionId)
    {
        var result = await _questionService.AdminDeleteAsync(questionId);

        return MapQuestionResult(result);
    }
    
    [HttpDelete("answers/{answerId:int}")]
    public async Task<IActionResult> DeleteAnswer(int answerId)
    {
        var result = await _answerService.AdminDeleteAsync(answerId);

        return MapAnswerResult(result);
    }

    private IActionResult MapQuestionResult(ProductQuestionAndAnswerActionResult result)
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

    private IActionResult MapAnswerResult(ProductQuestionAndAnswerActionResult result)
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