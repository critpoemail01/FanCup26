using FanCup26.Domain;

namespace FanCup26.Application.Contracts;

public interface IAiPredictionProvider
{
    Task<AiPredictionBundle> GetPredictionsAsync(
        IReadOnlyList<Match> matches,
        IReadOnlyList<AiInsight> fallbackInsights,
        CancellationToken cancellationToken = default);
}

public sealed record AiPredictionBundle(
    IReadOnlyDictionary<Guid, AiMatchProjection> Projections,
    IReadOnlyList<AiInsight> Insights,
    string ModelName,
    bool IsLive);
