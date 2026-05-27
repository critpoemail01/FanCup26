namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class FanCupUserEntity
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }

    public string? PasswordHash { get; set; }

    public string CountryCode { get; set; } = string.Empty;

    public bool IsPremiumUnlocked { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<UserPredictionEntity> Predictions { get; set; } = [];

    public ICollection<PremiumEntitlementEntity> PremiumEntitlements { get; set; } = [];
}
