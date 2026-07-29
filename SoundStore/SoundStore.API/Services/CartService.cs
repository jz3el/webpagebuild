using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CartItemDto>> GetCartAsync(string userId)
    {
        return await _context.CartItems
            .Include(c => c.Product)
            .ThenInclude(p => p.Images)
            .Where(c => c.UserId == userId)
            .Select(c => new CartItemDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                ProductImage = c.Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                Price = c.Product.Price,
                Quantity = c.Quantity
            })
            .ToListAsync();
    }

    public async Task<CartItemDto> AddToCartAsync(string userId, AddCartItemDto dto)
    {
        var product = await _context.Products.FindAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == dto.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            await _context.SaveChangesAsync();

            return new CartItemDto
            {
                Id = existingItem.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImage = "",
                Price = product.Price,
                Quantity = existingItem.Quantity
            };
        }

        var cartItem = new CartItem
        {
            UserId = userId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };

        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();

        return new CartItemDto
        {
            Id = cartItem.Id,
            ProductId = product.Id,
            ProductName = product.Name,
            ProductImage = "",
            Price = product.Price,
            Quantity = cartItem.Quantity
        };
    }

    public async Task<CartItemDto> UpdateQuantityAsync(string userId, int cartItemId, int quantity)
    {
        var cartItem = await _context.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        if (quantity <= 0)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return new CartItemDto { Id = cartItemId, Quantity = 0 };
        }

        cartItem.Quantity = quantity;
        await _context.SaveChangesAsync();

        return new CartItemDto
        {
            Id = cartItem.Id,
            ProductId = cartItem.ProductId,
            ProductName = cartItem.Product.Name,
            Price = cartItem.Product.Price,
            Quantity = cartItem.Quantity
        };
    }

    public async Task RemoveFromCartAsync(string userId, int cartItemId)
    {
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task ClearCartAsync(string userId)
    {
        var items = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetCartCountAsync(string userId)
    {
        return await _context.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);
    }
}
