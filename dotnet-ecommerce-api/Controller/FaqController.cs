using Application.DTOs.Common;
using Application.Interfaces.FAQ;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class FaqController : BaseController
{
    private readonly IFaqService _faqService;

    public FaqController(IFaqService faqService)
    {
        _faqService = faqService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest request,
        [FromQuery] int? categoryId,
        CancellationToken cancellationToken)
    {
        var result = await _faqService.GetAllAsync(
            request,
            activeOnly: true,
            categoryId: categoryId,
            cancellationToken: cancellationToken);

        return Ok(result);
    }
}