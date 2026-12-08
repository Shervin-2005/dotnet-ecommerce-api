using Application.DTOs.SearchTerm;
using Application.Interfaces.SearchTerm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class SearchController : ControllerBase
{
    private readonly ISearchTermService _searchTermService;
    private readonly IProductSearchService _productSearchService;
    

    public SearchController(ISearchTermService searchTermService, IProductSearchService productSearchService)
    {
        _searchTermService = searchTermService;
        _productSearchService = productSearchService;
    }

    [HttpGet("popular")]
    public async Task<IActionResult> GetPopularSearches([FromQuery] int count = 10, CancellationToken cancellationToken = default)
    {
        var result = await _searchTermService.GetPopularSearchesAsync(count, cancellationToken);

        return Ok(result);
    }
    
    [HttpPost("record")]
    public async Task<IActionResult> RecordSearch([FromBody] RecordSearchRequest request, CancellationToken cancellationToken)
    {
        await _searchTermService.RecordSearchAsync(request.Term, cancellationToken);

        return NoContent();
    }
    
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] ProductSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _productSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
}