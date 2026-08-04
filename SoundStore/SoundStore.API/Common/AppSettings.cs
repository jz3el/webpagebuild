namespace SoundStore.API.Common;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; set; }
    public int RefreshTokenExpirationDays { get; set; }
}

public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
}

public class PricingSettings
{
    public decimal FreeShippingThreshold { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TaxRate { get; set; }
    public int LowStockThreshold { get; set; }
}

public class RateLimitSettings
{
    public int PermitsPerWindow { get; set; }
    public int WindowSeconds { get; set; }
    public int QueueLimit { get; set; }
}

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
}

public class FrontendSettings
{
    public string BaseUrl { get; set; } = string.Empty;
}
