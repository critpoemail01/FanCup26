namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class RankingEntryEntity
{
    public Guid Id { get; set; }

    public string RankingType { get; set; } = string.Empty;

    public int Position { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    public int Points { get; set; }

    public int CorrectWinners { get; set; }

    public int ExactGoalPredictions { get; set; }

    public int AiProjectedPoints { get; set; }

    public bool IsCurrentUser { get; set; }

    public bool IsAi { get; set; }
}
