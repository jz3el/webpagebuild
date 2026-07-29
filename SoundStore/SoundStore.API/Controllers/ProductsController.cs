using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResult<ProductListItemDto>>>> GetProducts([FromQuery] ProductFilterDto filter)
    {
        var result = await _productService.GetProductsAsync(filter);
        return Ok(ApiResponse<PaginatedResult<ProductListItemDto>>.Ok(result));
    }

    [HttpGet("featured")]
    public async Task<ActionResult<ApiResponse<List<ProductListItemDto>>>> GetFeatured()
    {
        var result = await _productService.GetFeaturedProductsAsync();
        return Ok(ApiResponse<List<ProductListItemDto>>.Ok(result));
    }

    [HttpGet("recent")]
    public async Task<ActionResult<ApiResponse<List<ProductListItemDto>>>> GetRecent([FromQuery] int count = 8)
    {
        var result = await _productService.GetRecentProductsAsync(count);
        return Ok(ApiResponse<List<ProductListItemDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
            return NotFound(ApiResponse<ProductDto>.Fail("Product not found."));

        return Ok(ApiResponse<ProductDto>.Ok(product));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create([FromBody] CreateProductDto dto)
    {
        var result = await _productService.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ProductDto>.Ok(result, "Product created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var result = await _productService.UpdateProductAsync(id, dto);
        return Ok(ApiResponse<ProductDto>.Ok(result, "Product updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok(ApiResponse.Ok("Product deleted."));
    }
}
