namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class AiInsightEntity
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Delta { get; set; }

    public bool PremiumOnly { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public DateTimeOffset GeneratedAt { get; set; }
}
