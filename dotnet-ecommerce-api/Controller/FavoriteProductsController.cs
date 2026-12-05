using System.Security.Claims;
using Application.DTOs.Common;
using Application.Interfaces.FavoriteProduct;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoriteProductsController : BaseController
{
    private readonly IFavoriteProductService _favoriteService;

    public FavoriteProductsController(IFavoriteProductService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFavorites([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
    {
        var result = await _favoriteService.GetMyFavoritesAsync(GetUserId(), request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> Add(int productId, CancellationToken cancellationToken)
    {
        var result = await _favoriteService.AddAsync(GetUserId(), productId, cancellationToken);

        return MapResult(result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId, CancellationToken cancellationToken)
    {
        var result = await _favoriteService.RemoveAsync(GetUserId(), productId, cancellationToken);

        return MapResult(result);
    }
    
    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IActionResult MapResult(FavoriteProductActionResult result)
    {
        return result switch
        {
            FavoriteProductActionResult.Success => NoContent(),
            FavoriteProductActionResult.NotFound => NotFound(),
            FavoriteProductActionResult.Conflict => Conflict(),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}