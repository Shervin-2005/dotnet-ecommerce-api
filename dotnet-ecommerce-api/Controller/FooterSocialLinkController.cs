using Application.DTOs.Common;
using Application.DTOs.Footer;
using Application.Interfaces.Footer;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class FooterSocialLinkController : BaseController
{
    private readonly IFooterSocialLinkService _footerSocialLinkService;

    public FooterSocialLinkController(IFooterSocialLinkService footerSocialLinkService)
    {
        _footerSocialLinkService = footerSocialLinkService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResult<FooterSocialLinkDto>>> GetAll(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var links = await _footerSocialLinkService.GetAllAsync(request, cancellationToken);

        return Ok(links);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<FooterSocialLinkDto>>> GetActiveSocialLinks(
        CancellationToken cancellationToken)
    {
        var links = await _footerSocialLinkService.GetActiveSocialLinksAsync(cancellationToken);

        return Ok(links);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FooterSocialLinkDto>> GetById(int id)
    {
        var link = await _footerSocialLinkService.GetByIdAsync(id);

        if (link is null)
            throw new NotFoundException("Footer social link not found.");

        return Ok(link);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create([FromBody] CreateFooterSocialLinkDto dto)
    {
        var id = await _footerSocialLinkService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFooterSocialLinkDto dto)
    {
        var updated = await _footerSocialLinkService.UpdateAsync(id, dto);

        if (!updated)
            throw new NotFoundException("Footer social link not found.");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _footerSocialLinkService.DeleteAsync(id);

        if (!deleted)
            throw new NotFoundException("Footer social link not found.");

        return NoContent();
    }
}