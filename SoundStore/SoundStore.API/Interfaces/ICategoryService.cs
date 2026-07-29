using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(CategoryDto dto);
    Task<CategoryDto> UpdateAsync(int id, CategoryDto dto);
    Task DeleteAsync(int id);
}
