using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SoundStore.API.Common;

namespace SoundStore.API.Controllers;

[ApiController]
[Route("api/config")]
public class ConfigController : ControllerBase
{
    private readonly PricingSettings _pricing;

    public ConfigController(IOptions<PricingSettings> pricing)
    {
        _pricing = pricing.Value;
    }

    [HttpGet]
    [AllowAnonymous]
    public ActionResult<ApiResponse<object>> Get()
    {
        var config = new
        {
            _pricing.FreeShippingThreshold,
            _pricing.ShippingFee,
            _pricing.TaxRate,
            _pricing.LowStockThreshold
        };
        return Ok(ApiResponse<object>.Ok(config));
    }
}
