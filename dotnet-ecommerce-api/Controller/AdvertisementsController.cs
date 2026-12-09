using Application.DTOs.Advertisement;
using Application.Interfaces.Advertisement;
using Domain.Enums;
using dotnet_ecommerce_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

public class AdvertisementsController : BaseController
{
    private readonly IAdvertisementService _advertisementService;

    public AdvertisementsController(
        IAdvertisementService advertisementService)
    {
        _advertisementService = advertisementService;
    }

    [HttpGet("placement/{placement}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublicByPlacement(AdvertisementPlacement placement)
    {
        if (!Enum.IsDefined(placement))
            return BadRequest("Invalid advertisement placement.");

        var advertisements = await _advertisementService
            .GetPublicByPlacementAsync(placement);

        return Ok(advertisements);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var advertisements = await _advertisementService.GetAllAsync();

        return Ok(advertisements);
    }

    [HttpGet("admin/placement/{placement}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetByPlacement(AdvertisementPlacement placement)
    {
        if (!Enum.IsDefined(placement))
            return BadRequest("Invalid advertisement placement.");

        var advertisements = await _advertisementService
            .GetByPlacementAsync(placement);

        return Ok(advertisements);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromForm] CreateAdvertisementRequest request)
    {
        using var imageStream = request.Image!.OpenReadStream();

        var dto = new CreateAdvertisementDto
        {
            Title = request.Title,
            Placement = request.Placement,
            Image = imageStream,
            ImageName = request.Image.FileName,
            ContentType = request.Image.ContentType,
            TargetUrl = request.TargetUrl,
            AltText = request.AltText,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt
        };

        var created = await _advertisementService.CreateAsync(dto);

        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateAdvertisementRequest request)
    {
        using var imageStream = request.Image?.OpenReadStream();

        var dto = new UpdateAdvertisementDto
        {
            Title = request.Title,
            Placement = request.Placement,
           TargetUrl = request.TargetUrl,
            AltText = request.AltText,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt
        };
        
        if (request.Image is not null)
        {
            dto.Image = imageStream;
            dto.ImageName = request.Image.FileName;
            dto.ContentType = request.Image.ContentType;
        }

        var updated = await _advertisementService.UpdateAsync(id, dto);

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _advertisementService.DeleteAsync(id);

        return NoContent();
    }
}
