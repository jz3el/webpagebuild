using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet("product/{productId:int}")]
    public async Task<ActionResult<ApiResponse<List<ReviewDto>>>> GetProductReviews(int productId)
    {
        var result = await _reviewService.GetProductReviewsAsync(productId);
        return Ok(ApiResponse<List<ReviewDto>>.Ok(result));
    }

    [HttpGet("product/{productId:int}/summary")]
    public async Task<ActionResult<ApiResponse<ReviewSummaryDto>>> GetSummary(int productId)
    {
        var result = await _reviewService.GetReviewSummaryAsync(productId);
        return Ok(ApiResponse<ReviewSummaryDto>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> Add([FromBody] CreateReviewDto dto)
    {
        if (string.IsNullOrEmpty(UserId))
            return Unauthorized(ApiResponse<ReviewDto>.Fail("Please login to review."));
        var result = await _reviewService.AddReviewAsync(UserId, dto);
        return Ok(ApiResponse<ReviewDto>.Ok(result, "Review added."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> Update(int id, [FromBody] CreateReviewDto dto)
    {
        if (string.IsNullOrEmpty(UserId))
            return Unauthorized(ApiResponse<ReviewDto>.Fail("Please login."));
        var result = await _reviewService.UpdateReviewAsync(UserId, id, dto);
        return Ok(ApiResponse<ReviewDto>.Ok(result, "Review updated."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        if (string.IsNullOrEmpty(UserId))
            return Unauthorized(ApiResponse.Fail("Please login."));
        await _reviewService.DeleteReviewAsync(UserId, id);
        return Ok(ApiResponse.Ok("Review deleted."));
    }
}
