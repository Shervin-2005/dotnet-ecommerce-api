using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;
using Application.Interfaces.ReturnRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller;

[Authorize(Roles = "Admin")]
public class AdminReturnRequestController : BaseController
{
    private readonly IReturnService _returnService;

    public AdminReturnRequestController(IReturnService returnService)
    {
        _returnService = returnService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
    {
        var result = await _returnService.GetAllAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _returnService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPatch("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, string? adminNote)
    {
        await _returnService.ApproveAsync(id, adminNote);
        return NoContent();
    }

    [HttpPatch("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id,  string adminNote)
    {
        await _returnService.RejectAsync(id, adminNote);
        return NoContent();
    }

    [HttpPatch("{id:int}/in-transit")]
    public async Task<IActionResult> MarkAsInTransit(int id)
    {
        await _returnService.MarkAsInTransitAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/received")]
    public async Task<IActionResult> MarkAsReceived(int id)
    {
        await _returnService.MarkAsReceivedAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/inspection")]
    public async Task<IActionResult> CompleteInspection(int id, [FromBody] CompleteReturnInspectionDto dto)
    {
        await _returnService.CompleteInspectionAsync(id, dto.Items, dto.AdminNote);

        return NoContent();
    }

    [HttpPatch("{id:int}/refunded")]
    public async Task<IActionResult> MarkAsRefunded(int id)
    {
        await _returnService.MarkAsRefundedAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        await _returnService.CompleteAsync(id);
        return NoContent();
    }
}