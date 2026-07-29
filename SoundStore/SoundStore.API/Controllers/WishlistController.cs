using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<WishlistItemDto>>>> GetWishlist()
    {
        var result = await _wishlistService.GetWishlistAsync(UserId);
        return Ok(ApiResponse<List<WishlistItemDto>>.Ok(result));
    }

    [HttpGet("check/{productId:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Check(int productId)
    {
        var result = await _wishlistService.IsInWishlistAsync(UserId, productId);
        return Ok(ApiResponse<bool>.Ok(result));
    }

    [HttpPost("{productId:int}")]
    public async Task<ActionResult<ApiResponse<WishlistItemDto>>> Add(int productId)
    {
        var result = await _wishlistService.AddToWishlistAsync(UserId, productId);
        return Ok(ApiResponse<WishlistItemDto>.Ok(result, "Added to wishlist."));
    }

    [HttpDelete("{productId:int}")]
    public async Task<ActionResult<ApiResponse>> Remove(int productId)
    {
        await _wishlistService.RemoveFromWishlistAsync(UserId, productId);
        return Ok(ApiResponse.Ok("Removed from wishlist."));
    }
}
