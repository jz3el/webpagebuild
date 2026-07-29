using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface IReviewService
{
    Task<List<ReviewDto>> GetProductReviewsAsync(int productId);
    Task<ReviewDto> AddReviewAsync(string userId, CreateReviewDto dto);
    Task<ReviewDto> UpdateReviewAsync(string userId, int reviewId, CreateReviewDto dto);
    Task DeleteReviewAsync(string userId, int reviewId);
    Task<ReviewSummaryDto> GetReviewSummaryAsync(int productId);
}

public class ReviewDto
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDto
{
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
}

public class ReviewSummaryDto
{
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public Dictionary<int, int> RatingDistribution { get; set; } = new();
}
