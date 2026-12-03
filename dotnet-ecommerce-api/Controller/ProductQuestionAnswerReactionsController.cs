using System.Security.Claims;
using Domain.Enums;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/question-answers/{answerId:int}/reactions")]
[Authorize]
public class ProductQuestionAnswerReactionsController : BaseController
{
    private readonly IProductQuestionAnswerReactionService _reactionService;

    public ProductQuestionAnswerReactionsController(IProductQuestionAnswerReactionService reactionService)
    {
        _reactionService = reactionService;
    }
    
    [HttpPut("like")]
    public async Task<IActionResult> Like(int answerId)
    {
        var result = await _reactionService.ToggleAsync(answerId, GetUserId(), true);

        return MapResult(result);
    }

    [HttpPut("dislike")]
    public async Task<IActionResult> Dislike(int answerId)
    {
        var result = await _reactionService.ToggleAsync(answerId,  GetUserId(), false);

        return MapResult(result);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);   
    
    private IActionResult MapResult(ReactionResult result)
    {
        return result switch
        {
           ReactionResult.Success => NoContent(),
            ReactionResult.NotFound => NotFound(),
            ReactionResult.Conflict => Conflict(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}