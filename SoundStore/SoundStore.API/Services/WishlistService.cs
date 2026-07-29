using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Services;

public class WishlistService : IWishlistService
{
    private readonly ApplicationDbContext _context;

    public WishlistService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WishlistItemDto>> GetWishlistAsync(string userId)
    {
        return await _context.Wishlists
            .Include(w => w.Product)
            .ThenInclude(p => p.Images)
            .Where(w => w.UserId == userId)
            .Select(w => new WishlistItemDto
            {
                Id = w.Id,
                ProductId = w.ProductId,
                ProductName = w.Product.Name,
                ProductImage = w.Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                Price = w.Product.Price,
                IsActive = w.Product.IsActive
            })
            .ToListAsync();
    }

    public async Task<WishlistItemDto> AddToWishlistAsync(string userId, int productId)
    {
        var existing = await _context.Wishlists
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

        if (existing != null)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstAsync(p => p.Id == productId);

            return new WishlistItemDto
            {
                Id = existing.Id,
                ProductId = productId,
                ProductName = product.Name,
                ProductImage = product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                Price = product.Price,
                IsActive = product.IsActive
            };
        }

        var wishlist = new Models.Wishlist
        {
            UserId = userId,
            ProductId = productId
        };

        _context.Wishlists.Add(wishlist);
        await _context.SaveChangesAsync();

        var p = await _context.Products.Include(x => x.Images).FirstAsync(x => x.Id == productId);
        return new WishlistItemDto
        {
            Id = wishlist.Id,
            ProductId = productId,
            ProductName = p.Name,
            ProductImage = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
            Price = p.Price,
            IsActive = p.IsActive
        };
    }

    public async Task RemoveFromWishlistAsync(string userId, int productId)
    {
        var item = await _context.Wishlists
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

        if (item != null)
        {
            _context.Wishlists.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> IsInWishlistAsync(string userId, int productId)
    {
        return await _context.Wishlists
            .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
    }
}
