using Application.DTOs.Common;
using Application.DTOs.FAQ;
using Application.Interfaces.FAQ;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize(Roles = "Admin")]
public class AdminFaqController : BaseController
{
    private readonly IFaqService _faqService;

    public AdminFaqController(IFaqService faqService)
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
            activeOnly: false,
            categoryId: categoryId,
            cancellationToken: cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _faqService.GetByIdAsync(id);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFaqDto dto)
    {
        var result = await _faqService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFaqDto dto)
    {
        var result = await _faqService.UpdateAsync(id, dto);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _faqService.DeleteAsync(id);

        return NoContent();
    }
}