using System.Security.Claims;
using Domain.Enums;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/questions/{questionId:int}/reactions")]
[Authorize]
public class ProductQuestionReactionsController : BaseController
{
    private readonly IProductQuestionReactionService _reactionService;

    public ProductQuestionReactionsController(IProductQuestionReactionService reactionService)
    {
        _reactionService = reactionService;
    }
    
    [HttpPut("like")]
    public async Task<IActionResult> Like(int questionId)
    {
        var result = await _reactionService.ToggleAsync(questionId, GetUserId(), true);

        return MapResult(result);
    }
    
    [HttpPut("dislike")]
    public async Task<IActionResult> Dislike(int questionId)
    {
        var result = await _reactionService.ToggleAsync(questionId, GetUserId(), false);

        return MapResult(result);
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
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