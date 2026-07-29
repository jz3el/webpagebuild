using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface IWishlistService
{
    Task<List<WishlistItemDto>> GetWishlistAsync(string userId);
    Task<WishlistItemDto> AddToWishlistAsync(string userId, int productId);
    Task RemoveFromWishlistAsync(string userId, int productId);
    Task<bool> IsInWishlistAsync(string userId, int productId);
}

public class WishlistItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
