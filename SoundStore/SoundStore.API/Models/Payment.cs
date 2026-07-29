namespace SoundStore.API.Models;

public class Payment
{
    public int Id { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}
