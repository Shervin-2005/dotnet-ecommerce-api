using System.Security.Claims;
using Application.DTOs.Brand;
using Application.DTOs.Category;
using Application.DTOs.OfferCode;
using Application.DTOs.Order;
using Application.DTOs.Product;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.DTOs.ReturnRequest;
using Application.DTOs.Review;
using Application.DTOs.SearchTerm;
using Application.DTOs.UserAndAuth;
using Application.Interfaces.Brand;
using Application.Interfaces.Category;
using Application.Interfaces.OfferCode;
using Application.Interfaces.Order;
using Application.Interfaces.Product;
using Application.Interfaces.ProductQuestionAndAnswer;
using Application.Interfaces.ReturnRequest;
using Application.Interfaces.Review;
using Application.Interfaces.SearchTerm;
using Application.Interfaces.UserAndAuth;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class SearchController : BaseController
{
    private readonly ISearchTermService _searchTermService;
    private readonly IProductSearchService _productSearchService;
    private readonly IProductTagSearchService _productTagSearchService;
    private readonly IUserSearchService _userSearchService;
    private readonly IBrandSearchService _brandSearchService;
    private readonly ICategorySearchService _categorySearchService;
    private readonly IOrderSearchService _orderSearchService;
    private readonly IReviewSearchService _reviewSearchService;
    private readonly IQuestionSearchService _questionSearchService;
    private readonly IAnswerSearchService _answerSearchService;
    private readonly IReturnRequestSearchService _returnRequestSearchService;
    private readonly IOfferCodeSearchService _offerCodeSearchService;

    public SearchController(ISearchTermService searchTermService,
        IProductSearchService productSearchService,
        IProductTagSearchService productTagSearchService,
        IUserSearchService userSearchService,
        IBrandSearchService brandSearchService,
        ICategorySearchService categorySearchService,
        IOrderSearchService orderSearchService,
        IReviewSearchService reviewSearchService,
        IQuestionSearchService questionSearchService,
        IAnswerSearchService answerSearchService,
        IReturnRequestSearchService returnRequestSearchService,
        IOfferCodeSearchService offerCodeSearchService)
    {
        _searchTermService = searchTermService;
        _productSearchService = productSearchService;
        _userSearchService = userSearchService;
        _brandSearchService = brandSearchService;
        _categorySearchService = categorySearchService;
        _orderSearchService = orderSearchService;
        _reviewSearchService = reviewSearchService;
        _questionSearchService = questionSearchService;
        _answerSearchService = answerSearchService;
        _returnRequestSearchService = returnRequestSearchService;
        _offerCodeSearchService = offerCodeSearchService;
        _productTagSearchService = productTagSearchService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<IActionResult> SearchUsers([FromQuery] UserSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _userSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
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
    
    [Authorize]
    [HttpPost("recent")]
    public async Task<IActionResult> RecordRecentSearch([FromBody] RecordSearchRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        await _userSearchService.RecordSearchAsync(userId, request.Term, cancellationToken);

        return Ok();
    }
    
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] ProductSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _productSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("product-tags")]
    public async Task<IActionResult> SearchProductTags(
        [FromQuery] ProductTagSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _productTagSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("questions")]
    public async Task<IActionResult> SearchQuestions(
        [FromQuery] QuestionSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _questionSearchService.SearchAsync(
            request,
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("answers")]
    public async Task<IActionResult> SearchAnswers(
        [FromQuery] AnswerSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _answerSearchService.SearchAsync(
            request,
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("brands")]
    public async Task<IActionResult> SearchBrands([FromQuery] BrandSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _brandSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("categories")]
    public async Task<IActionResult> SearchCategories([FromQuery] CategorySearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _categorySearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("orders")]
    public async Task<IActionResult> SearchOrders([FromQuery] OrderSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _orderSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("reviews")]
    public async Task<IActionResult> SearchReviews(
        [FromQuery] ReviewSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _reviewSearchService.SearchAsync(
            request,
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("return-requests")]
    public async Task<IActionResult> SearchReturnRequests(
        [FromQuery] ReturnRequestSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _returnRequestSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("offer-codes")]
    public async Task<IActionResult> SearchOfferCodes(
        [FromQuery] OfferCodeSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _offerCodeSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
    
    [Authorize]
    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentSearches([FromQuery] int count = 10, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var result = await _userSearchService.GetRecentSearchesAsync(userId, count, cancellationToken);

        return Ok(result);
    }
    
    [Authorize]
    [HttpDelete("recent/{searchId:int}")]
    public async Task<IActionResult> DeleteSearch(int searchId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var deleted = await _userSearchService.DeleteSearchAsync(userId, searchId, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
    
    [Authorize]
    [HttpDelete("recent")]
    public async Task<IActionResult> DeleteAllSearches(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        await _userSearchService.DeleteAllSearchesAsync(userId, cancellationToken);

        return NoContent();
    }
    
    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedException();

        return id;
    }
}