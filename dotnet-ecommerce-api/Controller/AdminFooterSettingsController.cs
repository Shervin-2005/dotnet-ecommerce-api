using Application.DTOs.Footer;
using Application.Interfaces.Footer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize(Roles = "Admin")]
public class AdminFooterSettingsController : BaseController
{
    private readonly IFooterSettingsService _footerSettingsService;

    public AdminFooterSettingsController(IFooterSettingsService footerSettingsService)
    {
        _footerSettingsService = footerSettingsService;
    }

    [HttpGet]
    public async Task<ActionResult<FooterSettingsDto>> GetSettings(CancellationToken cancellationToken)
    {
        var result = await _footerSettingsService.GetSettingsAsync(cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateFooterSettingsDto dto, CancellationToken cancellationToken)
    {
        await _footerSettingsService.UpdateSettingsAsync(dto, cancellationToken);

        return NoContent();
    }
}