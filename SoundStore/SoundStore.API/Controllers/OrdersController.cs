using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OrderDto>>>> GetUserOrders()
    {
        var result = await _orderService.GetUserOrdersAsync(UserId);
        return Ok(ApiResponse<List<OrderDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(UserId, id);
        if (order == null)
            return NotFound(ApiResponse<OrderDto>.Fail("Order not found."));
        return Ok(ApiResponse<OrderDto>.Ok(order));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Create([FromBody] CreateOrderDto dto)
    {
        var result = await _orderService.CreateOrderAsync(UserId, dto);
        return Ok(ApiResponse<OrderDto>.Ok(result, "Order placed successfully."));
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Cancel(int id)
    {
        var result = await _orderService.CancelOrderAsync(UserId, id);
        return Ok(ApiResponse<OrderDto>.Ok(result, "Order cancelled."));
    }

    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<PaginatedResult<OrderDto>>>> GetAllOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _orderService.GetAllOrdersAsync(page, pageSize);
        return Ok(ApiResponse<PaginatedResult<OrderDto>>.Ok(result));
    }

    [HttpPut("admin/{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, dto);
        return Ok(ApiResponse<OrderDto>.Ok(result, "Order status updated."));
    }
}
