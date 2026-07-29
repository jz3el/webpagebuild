using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    public ReviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReviewDto>> GetProductReviewsAsync(int productId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                UserName = $"{r.User.FirstName} {r.User.LastName}",
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ReviewDto> AddReviewAsync(string userId, CreateReviewDto dto)
    {
        var existing = await _context.Reviews
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == dto.ProductId);

        if (existing != null)
            throw new ArgumentException("You have already reviewed this product.");

        var review = new Review
        {
            UserId = userId,
            ProductId = dto.ProductId,
            Rating = dto.Rating,
            Title = dto.Title,
            Comment = dto.Comment
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        await UpdateProductRatingAsync(dto.ProductId);

        var user = await _context.Users.FindAsync(userId);
        return new ReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Title = review.Title,
            Comment = review.Comment,
            UserName = $"{user!.FirstName} {user.LastName}",
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<ReviewDto> UpdateReviewAsync(string userId, int reviewId, CreateReviewDto dto)
    {
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId)
            ?? throw new KeyNotFoundException("Review not found.");

        review.Rating = dto.Rating;
        review.Title = dto.Title;
        review.Comment = dto.Comment;
        review.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await UpdateProductRatingAsync(review.ProductId);

        var user = await _context.Users.FindAsync(userId);
        return new ReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Title = review.Title,
            Comment = review.Comment,
            UserName = $"{user!.FirstName} {user.LastName}",
            CreatedAt = review.CreatedAt
        };
    }

    public async Task DeleteReviewAsync(string userId, int reviewId)
    {
        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId)
            ?? throw new KeyNotFoundException("Review not found.");

        var productId = review.ProductId;
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        await UpdateProductRatingAsync(productId);
    }

    public async Task<ReviewSummaryDto> GetReviewSummaryAsync(int productId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.ProductId == productId)
            .ToListAsync();

        var summary = new ReviewSummaryDto
        {
            TotalReviews = reviews.Count,
            AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0
        };

        for (int i = 1; i <= 5; i++)
            summary.RatingDistribution[i] = reviews.Count(r => r.Rating == i);

        return summary;
    }

    private async Task UpdateProductRatingAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return;

        var reviews = await _context.Reviews.Where(r => r.ProductId == productId).ToListAsync();
        product.AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 2) : 0;
        product.ReviewCount = reviews.Count;

        await _context.SaveChangesAsync();
    }
}
