using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface IBrandService
{
    Task<List<BrandDto>> GetAllAsync();
    Task<BrandDto?> GetByIdAsync(int id);
    Task<BrandDto> CreateAsync(BrandDto dto);
    Task<BrandDto> UpdateAsync(int id, BrandDto dto);
    Task DeleteAsync(int id);
}
