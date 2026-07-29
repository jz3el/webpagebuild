using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface IProductService
{
    Task<PaginatedResult<ProductListItemDto>> GetProductsAsync(ProductFilterDto filter);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto);
    Task DeleteProductAsync(int id);
    Task<List<ProductListItemDto>> GetFeaturedProductsAsync();
    Task<List<ProductListItemDto>> GetRecentProductsAsync(int count = 8);
}
