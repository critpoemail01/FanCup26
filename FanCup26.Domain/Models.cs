namespace FanCup26.Domain;

public enum PredictionWinner
{
    TeamA,
    Draw,
    TeamB
}

public sealed record Team(
    string Code,
    string Name,
    string Country,
    string Color);

public sealed record HostCity(
    string Code,
    string Name,
    string Country,
    string Venue,
    string TimeZone,
    string ImageKey);

public sealed record AiMatchProjection(
    PredictionWinner Pick,
    decimal WinnerChance,
    decimal ExpectedGoals,
    decimal ExtraTimeChance,
    decimal PenaltiesChance,
    string Signal);

public sealed record Match(
    Guid Id,
    string Code,
    string Stage,
    DateTimeOffset Kickoff,
    Team TeamA,
    Team TeamB,
    HostCity City,
    decimal HumanTeamAChance,
    decimal HumanDrawChance,
    decimal HumanTeamBChance,
    decimal HumanExpectedGoals,
    AiMatchProjection AiProjection,
    bool IsLive = false);

public sealed record UserPrediction(
    Guid MatchId,
    PredictionWinner Winner,
    int Goals,
    bool ExtraTime,
    bool Penalties,
    DateTimeOffset SubmittedAt);

public sealed record AiInsight(
    string Title,
    string Description,
    decimal Delta,
    bool PremiumOnly);

public sealed record RankingEntry(
    int Position,
    string DisplayName,
    string CountryCode,
    string CountryName,
    int Points,
    int CorrectWinners,
    int ExactGoalPredictions,
    int AiProjectedPoints,
    bool IsCurrentUser = false,
    bool IsAi = false);

public sealed record CountryRanking(
    int Position,
    string CountryCode,
    string CountryName,
    int Players,
    int Points,
    decimal Accuracy);

public sealed record PrizeRule(
    string Title,
    string Description);

public sealed record SponsorPrize(
    string SponsorName,
    string PrizeName,
    string Summary,
    IReadOnlyList<PrizeRule> Rules);
