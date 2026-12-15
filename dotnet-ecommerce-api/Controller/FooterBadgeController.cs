using Application.DTOs.Common;
using Application.DTOs.Footer;
using Application.Interfaces.Footer;
using Domain.Exceptions;
using dotnet_ecommerce_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class FooterBadgeController : BaseController
{
    private readonly IFooterBadgeService _footerBadgeService;

    public FooterBadgeController(IFooterBadgeService footerBadgeService)
    {
        _footerBadgeService = footerBadgeService;
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<FooterBadgeDto>>> GetActiveBadges(
        CancellationToken cancellationToken)
    {
        var badges = await _footerBadgeService
            .GetActiveBadgesAsync(cancellationToken);

        return Ok(badges);
    }
    
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResult<FooterBadgeDto>>> GetAll(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var badges = await _footerBadgeService.GetAllAsync(
            request,
            cancellationToken);

        return Ok(badges);
    }
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FooterBadgeDto>> GetById(int id)
    {
        var badge = await _footerBadgeService.GetByIdAsync(id);

        if (badge is null)
            throw new NotFoundException("Footer badge not found.");

        return Ok(badge);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromForm] CreateFooterBadgeRequest request)
    {
        await using var stream = request.File.OpenReadStream();

        var dto = new CreateFooterBadgeDto
        {
            Title = request.Title,
            AltText = request.AltText,
            TargetUrl = request.TargetUrl,
            DisplayOrder = request.DisplayOrder,
            Image = stream,
            ImageName = request.File.FileName,
            ContentType = request.File.ContentType
        };

        var id = await _footerBadgeService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] UpdateFooterBadgeRequest request)
    {
        Stream? imageStream = null;

        try
        {
            var dto = new UpdateFooterBadgeDto
            {
                Title = request.Title,
                AltText = request.AltText,
                TargetUrl = request.TargetUrl,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive
            };

            if (request.File is not null)
            {
                imageStream = request.File.OpenReadStream();

                dto.Image = imageStream;
                dto.ImageName = request.File.FileName;
                dto.ContentType = request.File.ContentType;
            }

            var updated = await _footerBadgeService.UpdateAsync(id, dto);

            if (!updated)
                throw new NotFoundException("Footer badge not found.");

            return NoContent();
        }
        finally
        {
            if (imageStream is not null)
                await imageStream.DisposeAsync();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _footerBadgeService.DeleteAsync(id);

        if (!deleted)
            throw new NotFoundException("Footer badge not found.");

        return NoContent();
    }
}