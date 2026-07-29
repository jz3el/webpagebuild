using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CartItemDto>>>> GetCart()
    {
        var result = await _cartService.GetCartAsync(UserId);
        return Ok(ApiResponse<List<CartItemDto>>.Ok(result));
    }

    [HttpGet("count")]
    public async Task<ActionResult<ApiResponse<int>>> GetCount()
    {
        var count = await _cartService.GetCartCountAsync(UserId);
        return Ok(ApiResponse<int>.Ok(count));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CartItemDto>>> AddToCart([FromBody] AddCartItemDto dto)
    {
        var result = await _cartService.AddToCartAsync(UserId, dto);
        return Ok(ApiResponse<CartItemDto>.Ok(result, "Added to cart."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<CartItemDto>>> UpdateQuantity(int id, [FromBody] int quantity)
    {
        var result = await _cartService.UpdateQuantityAsync(UserId, id, quantity);
        return Ok(ApiResponse<CartItemDto>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> RemoveFromCart(int id)
    {
        await _cartService.RemoveFromCartAsync(UserId, id);
        return Ok(ApiResponse.Ok("Removed from cart."));
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse>> ClearCart()
    {
        await _cartService.ClearCartAsync(UserId);
        return Ok(ApiResponse.Ok("Cart cleared."));
    }
}
