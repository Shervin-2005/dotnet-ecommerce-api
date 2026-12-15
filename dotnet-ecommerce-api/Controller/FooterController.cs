using Application.DTOs.Footer;
using Application.Interfaces.Footer;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class FooterController : BaseController
{
    private readonly IFooterSettingsService _footerSettingsService;

    public FooterController(IFooterSettingsService footerSettingsService)
    {
        _footerSettingsService = footerSettingsService;
    }

    [HttpGet]
    public async Task<ActionResult<FooterSettingsDto>> GetFooter(CancellationToken cancellationToken)
    {
        var result = await _footerSettingsService.GetSettingsAsync(cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}