using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Services;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext _context;

    public BrandService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BrandDto>> GetAllAsync()
    {
        return await _context.Brands
            .Select(b => new BrandDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                LogoUrl = b.LogoUrl,
                ProductCount = b.Products.Count(p => p.IsActive)
            })
            .ToListAsync();
    }

    public async Task<BrandDto?> GetByIdAsync(int id)
    {
        return await _context.Brands
            .Where(b => b.Id == id)
            .Select(b => new BrandDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                LogoUrl = b.LogoUrl,
                ProductCount = b.Products.Count(p => p.IsActive)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<BrandDto> CreateAsync(BrandDto dto)
    {
        var brand = new Models.Brand
        {
            Name = dto.Name,
            Description = dto.Description,
            LogoUrl = dto.LogoUrl
        };

        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description,
            LogoUrl = brand.LogoUrl
        };
    }

    public async Task<BrandDto> UpdateAsync(int id, BrandDto dto)
    {
        var brand = await _context.Brands.FindAsync(id)
            ?? throw new KeyNotFoundException("Brand not found.");

        brand.Name = dto.Name;
        brand.Description = dto.Description;
        brand.LogoUrl = dto.LogoUrl;

        await _context.SaveChangesAsync();

        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description,
            LogoUrl = brand.LogoUrl
        };
    }

    public async Task DeleteAsync(int id)
    {
        var brand = await _context.Brands.FindAsync(id)
            ?? throw new KeyNotFoundException("Brand not found.");

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();
    }
}
