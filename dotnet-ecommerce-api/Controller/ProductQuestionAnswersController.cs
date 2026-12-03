using System.Security.Claims;
using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/questions/{questionId:int}/answers")]
public class ProductQuestionAnswersController : BaseController
{
    private readonly IProductQuestionAnswerService _answerService;

    public ProductQuestionAnswersController(IProductQuestionAnswerService answerService)
    {
        _answerService = answerService;
    }
    
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetByQuestion(int questionId, [FromQuery] PaginationRequest request,CancellationToken cancellationToken)
    {
        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : (int?)null;
        
        var result = await _answerService.GetByQuestionAsync(
            questionId,
            request,
            cancellationToken,
            userId);

        return Ok(result);
    }
    
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(int questionId, [FromBody] CreateProductQuestionAnswerDto dto)
    {
        var result = await _answerService.CreateAsync(
            questionId,
            GetUserId(),
            User.IsInRole("Admin"),
            dto);

        return CreatedAtAction(nameof(GetByQuestion), new { questionId }, result);
    }

    [HttpPut("~/api/question-answers/{answerId:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int answerId, [FromBody] UpdateProductQuestionAnswerDto dto)
    {
        var result = await _answerService.UpdateAsync(
            answerId,
            GetUserId(),
            dto);

        return MapResult(result);
    }

    [HttpDelete("~/api/question-answers/{answerId:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int answerId)
    {
        var result = await _answerService.DeleteAsync(answerId, GetUserId());

        return MapResult(result);
    }
    
    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
    private IActionResult MapResult(
        ProductQuestionAndAnswerActionResult result)
    {
        return result switch
        {
            ProductQuestionAndAnswerActionResult.Success
                => NoContent(),

            ProductQuestionAndAnswerActionResult.NotFound
                => NotFound(),

            ProductQuestionAndAnswerActionResult.Forbidden
                => Forbid(),

            ProductQuestionAndAnswerActionResult.Conflict
                => Conflict(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}