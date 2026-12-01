using System.Security.Claims;
using Application.Interfaces.ReviewReaction;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize]
public class ReviewReactionsController : BaseController
{
    private readonly IReviewReactionService _reviewReactionService;

    public ReviewReactionsController(IReviewReactionService reviewReactionService)
    {
        _reviewReactionService = reviewReactionService;
    }

    [HttpPost("{reviewId:int}/like")]
    public async Task<IActionResult> Like(int reviewId)
    {
        var result = await _reviewReactionService.LikeAsync(reviewId, GetUserId());

        return HandleReactionResult(result);
    }

    [HttpPost("{reviewId:int}/dislike")]
    public async Task<IActionResult> Dislike(int reviewId)
    {
        var result = await _reviewReactionService.DislikeAsync(reviewId, GetUserId());

        return HandleReactionResult(result);
    }

    [HttpDelete("{reviewId:int}/reaction")]
    public async Task<IActionResult> RemoveReaction(int reviewId)
    {
        var result = await _reviewReactionService.RemoveReactionAsync(reviewId, GetUserId());

        return HandleReactionResult(result);
    }
    
    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
    private IActionResult HandleReactionResult(ReviewReactionResult result)
    {
        return result switch
        {
            ReviewReactionResult.Success => NoContent(),
            ReviewReactionResult.NotFound => NotFound(),
            ReviewReactionResult.Conflict => Conflict(),
            _ => BadRequest()
        };
    }
}