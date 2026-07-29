using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoundStore.API.Common;
using SoundStore.API.Data;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AddressController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AddressController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AddressDto>>>> GetAll()
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == UserId)
            .Select(a => new AddressDto
            {
                Id = a.Id,
                FullName = a.FullName,
                PhoneNumber = a.PhoneNumber,
                StreetAddress = a.StreetAddress,
                City = a.City,
                State = a.State,
                ZipCode = a.ZipCode,
                Country = a.Country,
                IsDefault = a.IsDefault,
                Type = a.Type.ToString()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<AddressDto>>.Ok(addresses));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AddressDto>>> Create([FromBody] AddressDto dto)
    {
        var address = new Address
        {
            UserId = UserId,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            StreetAddress = dto.StreetAddress,
            City = dto.City,
            State = dto.State,
            ZipCode = dto.ZipCode,
            Country = dto.Country,
            IsDefault = dto.IsDefault,
            Type = Enum.TryParse<AddressType>(dto.Type, out var type) ? type : AddressType.Shipping
        };

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();

        dto.Id = address.Id;
        return Ok(ApiResponse<AddressDto>.Ok(dto, "Address added."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<AddressDto>>> Update(int id, [FromBody] AddressDto dto)
    {
        var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId)
            ?? throw new KeyNotFoundException("Address not found.");

        address.FullName = dto.FullName;
        address.PhoneNumber = dto.PhoneNumber;
        address.StreetAddress = dto.StreetAddress;
        address.City = dto.City;
        address.State = dto.State;
        address.ZipCode = dto.ZipCode;
        address.Country = dto.Country;
        address.IsDefault = dto.IsDefault;
        address.Type = Enum.TryParse<AddressType>(dto.Type, out var type) ? type : AddressType.Shipping;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<AddressDto>.Ok(dto, "Address updated."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId)
            ?? throw new KeyNotFoundException("Address not found.");

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse.Ok("Address deleted."));
    }
}
