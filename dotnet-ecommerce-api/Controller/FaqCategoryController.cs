using Application.Interfaces.FAQ;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class FaqCategoryController : BaseController
{
    private readonly IFaqCategoryService _categoryService;

    public FaqCategoryController(IFaqCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync(activeOnly: true);

        return Ok(result);
    }
}