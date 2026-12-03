using System.Security.Claims;
using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswer;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/products/{productId:int}/questions")]
public class ProductQuestionsController : BaseController
{
    private readonly IProductQuestionService _questionService;

    public ProductQuestionsController(IProductQuestionService questionService)
    {
        _questionService = questionService;
    }
    
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetByProduct(
        int productId,
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        
        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : (int?)null;
        
        var result = await _questionService.GetByProductAsync(
            productId,
            request,
            cancellationToken,
            userId);

        return Ok(result);
    }
    
    [HttpGet("~/api/questions/{questionId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int questionId, CancellationToken cancellationToken)
    {
        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : (int?)null;
        
        var result = await _questionService.GetByIdAsync(
            questionId,
            cancellationToken
            ,userId);

        return Ok(result);
    }
    
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(int productId, [FromBody] CreateProductQuestionDto dto)
    {
        var result = await _questionService.CreateAsync(
            productId,
            GetUserId(),
            dto);

        return CreatedAtAction(nameof(GetById), new { questionId = result.ProductQuestionId }, result);
    }
    
    [HttpPut("~/api/questions/{questionId:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int questionId, [FromBody] UpdateProductQuestionDto dto)
    {
        var result = await _questionService.UpdateAsync(
            questionId,
            GetUserId(),
            dto);

        return MapResult(result);
    }
    
    [HttpDelete("~/api/questions/{questionId:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int questionId)
    {
        var result = await _questionService.DeleteAsync(questionId, GetUserId());

        return MapResult(result);
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
    private IActionResult MapResult(ProductQuestionAndAnswerActionResult result)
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