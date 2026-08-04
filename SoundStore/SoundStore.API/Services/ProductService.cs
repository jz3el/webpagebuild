using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResult<ProductListItemDto>> GetProductsAsync(ProductFilterDto filter)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(p => p.Name.Contains(search) ||
                                     p.Description.Contains(search) ||
                                     p.Category.Name.Contains(search) ||
                                     p.Brand.Name.Contains(search));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (filter.BrandId.HasValue)
            query = query.Where(p => p.BrandId == filter.BrandId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (filter.MinRating.HasValue)
            query = query.Where(p => p.AverageRating >= filter.MinRating.Value);

        if (filter.InStock == true)
            query = query.Where(p => p.StockQuantity > 0);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.Descending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "name" => filter.Descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "rating" => filter.Descending ? query.OrderByDescending(p => p.AverageRating) : query.OrderBy(p => p.AverageRating),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.Id)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CompareAtPrice = p.CompareAtPrice,
                ImageUrl = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                IsFeatured = p.IsFeatured
            })
            .ToListAsync();

        return new PaginatedResult<ProductListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CompareAtPrice = p.CompareAtPrice,
                StockQuantity = p.StockQuantity,
                Sku = p.Sku,
                IsActive = p.IsActive,
                IsFeatured = p.IsFeatured,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                BrandId = p.BrandId,
                BrandName = p.Brand.Name,
                CreatedAt = p.CreatedAt,
                Images = p.Images.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    Url = i.Url,
                    AltText = i.AltText,
                    IsPrimary = i.IsPrimary,
                    SortOrder = i.SortOrder
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var product = new Models.Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CompareAtPrice = dto.CompareAtPrice,
            StockQuantity = dto.StockQuantity,
            Sku = dto.Sku,
            IsActive = dto.IsActive,
            IsFeatured = dto.IsFeatured,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        if (dto.ImageUrls.Any())
        {
            for (var i = 0; i < dto.ImageUrls.Count; i++)
            {
                _context.ProductImages.Add(new Models.ProductImage
                {
                    ProductId = product.Id,
                    Url = dto.ImageUrls[i],
                    IsPrimary = i == 0,
                    SortOrder = i + 1
                });
            }
            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        return (await GetProductByIdAsync(product.Id))!;
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.CompareAtPrice = dto.CompareAtPrice;
        product.StockQuantity = dto.StockQuantity;
        product.Sku = dto.Sku;
        product.IsActive = dto.IsActive;
        product.IsFeatured = dto.IsFeatured;
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.UpdatedAt = DateTime.UtcNow;
        product.Version++;

        await _context.SaveChangesAsync();
        return (await GetProductByIdAsync(id))!;
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        product.Version++;
        await _context.SaveChangesAsync();
    }

    public async Task<List<ProductListItemDto>> GetFeaturedProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.IsActive && p.IsFeatured)
            .Take(8)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CompareAtPrice = p.CompareAtPrice,
                ImageUrl = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                IsFeatured = true
            })
            .ToListAsync();
    }

    public async Task<List<ProductListItemDto>> GetRecentProductsAsync(int count = 8)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CompareAtPrice = p.CompareAtPrice,
                ImageUrl = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                IsFeatured = p.IsFeatured
            })
            .ToListAsync();
    }
}
