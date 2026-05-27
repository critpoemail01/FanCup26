using FanCup26.Domain;

namespace FanCup26.Application.Contracts;

public interface IFanCupDataService
{
    Task<FanCupDashboard> GetDashboardAsync(CancellationToken cancellationToken = default);

    Task<UserPrediction> SavePredictionAsync(
        UserPredictionDraft draft,
        CancellationToken cancellationToken = default);

    Task SetPremiumAccessAsync(bool isUnlocked, CancellationToken cancellationToken = default);

    Task SetRepresentedCountryAsync(string countryCode, CancellationToken cancellationToken = default);
}

public sealed record UserPredictionDraft(
    Guid MatchId,
    PredictionWinner Winner,
    int Goals,
    bool ExtraTime,
    bool Penalties);

public sealed record FanCupDashboard(
    string CurrentUserName,
    string CurrentCountryCode,
    string CurrentCountryName,
    bool IsPremiumUnlocked,
    IReadOnlyList<Match> Matches,
    IReadOnlyDictionary<Guid, UserPrediction> UserPredictions,
    IReadOnlyList<AiInsight> AiInsights,
    string AiModelName,
    bool IsAiOnline,
    IReadOnlyList<RankingEntry> HumanRanking,
    IReadOnlyList<RankingEntry> AiRanking,
    IReadOnlyList<CountryRanking> CountryRanking,
    SponsorPrize SponsorPrize);
