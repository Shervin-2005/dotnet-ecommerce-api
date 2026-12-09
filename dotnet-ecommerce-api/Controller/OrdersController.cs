using System.Security.Claims;
using Application.DTOs.Common;
using Application.DTOs.Order;
using Application.Interfaces.Order;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_ecommerce_api.Controller
{
    [Authorize]
    public class OrdersController : BaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<OrderDto>> Checkout(CreateOrderDto dto)
        {
            var order = await _orderService.CheckoutAsync(GetUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<OrderDto>>> GetMyOrders([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetMyOrdersAsync(GetUserId(), request, cancellationToken);

            return Ok(orders);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResult<OrderDto>>> GetAll([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetAllOrdersAsync(request, cancellationToken);

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var isAdmin = User.IsInRole("Admin");
            var (result, order) = await _orderService.GetOrderDetailAsync(id, GetUserId(), isAdmin);

            return result switch
            {
                OrderActionResult.Success => Ok(order),
                OrderActionResult.NotFound => NotFound(),
                OrderActionResult.Forbidden => Forbid(),
                _ => BadRequest()
            };
        }
        
        [HttpGet("track/{orderNumber}")]
        [Authorize]
        public async Task<IActionResult> TrackOrder(string orderNumber)
        {
            var userId = GetUserId();
            var isAdmin = User.IsInRole("Admin");
            
            var order = await _orderService.GetOrderDetailByNumberAsync(orderNumber, userId, isAdmin);

            return Ok(order);
        }

        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
        {
            var result = await _orderService.UpdateStatusAsync(id, dto);

            return result switch
            {
                OrderActionResult.Success => NoContent(),
                OrderActionResult.NotFound => NotFound(),
                OrderActionResult.InvalidStatusTransition =>
                    Conflict("That status change isn't allowed from the order's current status."),
                _ => BadRequest()
            };
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _orderService.CancelAsync(id, GetUserId());

            return result switch
            {
                OrderActionResult.Success => NoContent(),
                OrderActionResult.NotFound => NotFound(),
                OrderActionResult.Forbidden => Forbid(),
                OrderActionResult.InvalidStatusTransition =>
                    Conflict("This order can no longer be cancelled."),
                _ => BadRequest()
            };
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}