using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface ICartService
{
    Task<List<CartItemDto>> GetCartAsync(string userId);
    Task<CartItemDto> AddToCartAsync(string userId, AddCartItemDto dto);
    Task<CartItemDto> UpdateQuantityAsync(string userId, int cartItemId, int quantity);
    Task RemoveFromCartAsync(string userId, int cartItemId);
    Task ClearCartAsync(string userId);
    Task<int> GetCartCountAsync(string userId);
}

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal => Price * Quantity;
}

public class AddCartItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}
