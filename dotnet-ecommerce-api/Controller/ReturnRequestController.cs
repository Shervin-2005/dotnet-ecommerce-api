using System.Security.Claims;
using Application.DTOs.Product;
using Application.DTOs.ReturnRequest;
using Application.Interfaces.ReturnRequest;
using Domain.Exceptions;
using dotnet_ecommerce_api.Models;
using dotnet_ecommerce_api.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize]
public class ReturnRequestController : BaseController
{   
    private readonly IReturnService _returnService;

    public ReturnRequestController(IReturnService returnService)
    {
        _returnService = returnService;
    } 
    
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateReturnRequestForm form)
    {
        var streams = new List<Stream>();

        try
        {
            var userId = GetUserId();

            var dto = new CreateReturnRequestDto
            {
                OrderId = form.OrderId,
                Items = form.Items.Select(item =>
                {
                    var images = new List<ReturnReuestImageUploadDto>();

                    foreach (var file in item.Images)
                    {
                        var stream = file.OpenReadStream();
                        streams.Add(stream);

                        images.Add(new ReturnReuestImageUploadDto
                        {
                            Image = stream,
                            ImageName = file.FileName,
                            ContentType = file.ContentType
                        });
                    }

                    return new CreateReturnRequestItemDto
                    {
                        OrderItemId = item.OrderItemId,
                        Quantity = item.Quantity,
                        Reason = item.Reason,
                        Description = item.Description,
                        Images = images
                    };
                }).ToList()
            };

            var result = await _returnService.CreateAsync(userId, dto);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        finally
        {
            foreach (var stream in streams)
            {
                await stream.DisposeAsync();
            }
        }
    }

    [HttpGet("my-returns")]
    public async Task<IActionResult> GetMyReturns()
    {
        var userId = GetUserId();

        var result = await _returnService.GetMyReturnsAsync(userId);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var result = await _returnService.GetMyReturnByIdAsync(userId, id);

        return Ok(result);
    }
    
    [HttpGet("number/{returnNumber}")]
    [Authorize]
    public async Task<ActionResult<ReturnRequestDto>> GetByReturnNumber(string returnNumber)
    {
        var userId = GetUserId();

        var result = await _returnService.GetMyReturnByNumberAsync(userId, returnNumber);

        return Ok(result);
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetUserId();

        await _returnService.CancelAsync(userId, id);

        return NoContent();
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedException("Invalid user ID.");

        return id;
    }
}