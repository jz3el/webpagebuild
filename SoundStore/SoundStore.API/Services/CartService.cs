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
            .Where(c => c.UserId == userId)
            .Select(c => new CartItemDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                ProductImage = c.Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                Price = c.Product.Price,
                Quantity = c.Quantity,
            })
            .ToListAsync();
    }

    public async Task<CartItemDto> AddToCartAsync(string userId, AddCartItemDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var product = await _context.Products.FindAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        if (!product.IsActive)
            throw new ArgumentException("Product is not available.");

        if (product.StockQuantity < dto.Quantity)
            throw new ArgumentException($"Only {product.StockQuantity} of \"{product.Name}\" are in stock.");

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == dto.ProductId);

        if (existingItem != null)
        {
            const int maxAttempts = 5;
            for (var attempt = 0; attempt < maxAttempts; attempt++)
            {
                var newQuantity = existingItem.Quantity + dto.Quantity;
                if (newQuantity > product.StockQuantity)
                    throw new ArgumentException($"Only {product.StockQuantity} of \"{product.Name}\" are in stock.");

                var updated = await _context.CartItems
                    .Where(c => c.Id == existingItem.Id && c.UserId == userId && c.Quantity == existingItem.Quantity)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.Quantity, c => c.Quantity + dto.Quantity));

                if (updated == 1)
                {
                    return new CartItemDto
                    {
                        Id = existingItem.Id,
                        ProductId = product.Id,
                        ProductName = product.Name,
                        ProductImage = "",
                        Price = product.Price,
                        Quantity = newQuantity,
                    };
                }

                existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == dto.ProductId)
                    ?? throw new KeyNotFoundException("Cart item not found.");
            }

            throw new InvalidOperationException("Cart is busy. Please try again.");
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
            Quantity = cartItem.Quantity,
        };
    }

    public async Task<CartItemDto> UpdateQuantityAsync(string userId, int cartItemId, int quantity)
    {
        if (quantity <= 0)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
                ?? throw new KeyNotFoundException("Cart item not found.");

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return new CartItemDto { Id = cartItemId, Quantity = 0 };
        }

        var cartItem = await _context.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        if (cartItem.Product.StockQuantity < quantity)
            throw new ArgumentException($"Only {cartItem.Product.StockQuantity} of \"{cartItem.Product.Name}\" are in stock.");

        const int maxAttempts = 5;
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var updated = await _context.CartItems
                .Where(c => c.Id == cartItemId && c.UserId == userId && c.Quantity == cartItem.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Quantity, quantity));

            if (updated == 1)
            {
                return new CartItemDto
                {
                    Id = cartItem.Id,
                    ProductId = cartItem.ProductId,
                    ProductName = cartItem.Product.Name,
                    Price = cartItem.Product.Price,
                    Quantity = quantity,
                };
            }

            cartItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
                ?? throw new KeyNotFoundException("Cart item not found.");

            if (cartItem.Product.StockQuantity < quantity)
                throw new ArgumentException($"Only {cartItem.Product.StockQuantity} of \"{cartItem.Product.Name}\" are in stock.");
        }

        throw new InvalidOperationException("Cart is busy. Please try again.");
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
