using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundStore.API.Common;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<BrandDto>>>> GetAll()
    {
        var result = await _brandService.GetAllAsync();
        return Ok(ApiResponse<List<BrandDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> GetById(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);
        if (brand == null)
            return NotFound(ApiResponse<BrandDto>.Fail("Brand not found."));
        return Ok(ApiResponse<BrandDto>.Ok(brand));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> Create([FromBody] BrandDto dto)
    {
        var result = await _brandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<BrandDto>.Ok(result, "Brand created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> Update(int id, [FromBody] BrandDto dto)
    {
        var result = await _brandService.UpdateAsync(id, dto);
        return Ok(ApiResponse<BrandDto>.Ok(result, "Brand updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        await _brandService.DeleteAsync(id);
        return Ok(ApiResponse.Ok("Brand deleted."));
    }
}
