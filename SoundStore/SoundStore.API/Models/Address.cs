namespace SoundStore.API.Models;

public class Address
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public AddressType Type { get; set; }

    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}

public enum AddressType
{
    Shipping,
    Billing
}
