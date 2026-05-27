namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class PremiumEntitlementEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public FanCupUserEntity User { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Provider { get; set; } = string.Empty;

    public string ExternalReference { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTimeOffset PurchasedAt { get; set; }
}
