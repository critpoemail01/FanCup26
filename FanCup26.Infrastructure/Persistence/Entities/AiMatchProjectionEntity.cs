using FanCup26.Domain;

namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class AiMatchProjectionEntity
{
    public Guid MatchId { get; set; }

    public WorldCupMatchEntity Match { get; set; } = null!;

    public PredictionWinner Pick { get; set; }

    public decimal WinnerChance { get; set; }

    public decimal ExpectedGoals { get; set; }

    public decimal ExtraTimeChance { get; set; }

    public decimal PenaltiesChance { get; set; }

    public string Signal { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public DateTimeOffset GeneratedAt { get; set; }
}
