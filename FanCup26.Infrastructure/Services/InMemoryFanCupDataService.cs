using FanCup26.Application.Contracts;
using FanCup26.Domain;

namespace FanCup26.Infrastructure.Services;

public sealed class InMemoryFanCupDataService : IFanCupDataService
{
    private readonly IAiPredictionProvider _aiPredictionProvider;
    private readonly Dictionary<Guid, UserPrediction> _predictions = new();
    private bool _isPremiumUnlocked;
    private string _countryCode = "PT";

    public InMemoryFanCupDataService(IAiPredictionProvider aiPredictionProvider)
    {
        _aiPredictionProvider = aiPredictionProvider;
    }

    private static readonly Team Brazil = new("BRA", "Brasil", "Brasil", "#a6d63a");
    private static readonly Team Portugal = new("POR", "Portugal", "Portugal", "#d8a43a");
    private static readonly Team Mexico = new("MEX", "Mexico", "Mexico", "#26b58a");
    private static readonly Team Canada = new("CAN", "Canada", "Canada", "#d84d4d");
    private static readonly Team Usa = new("USA", "Estados Unidos", "Estados Unidos", "#3a8bd8");
    private static readonly Team France = new("FRA", "Franca", "Franca", "#78a9ff");
    private static readonly Team Argentina = new("ARG", "Argentina", "Argentina", "#6fd2ff");
    private static readonly Team Japan = new("JPN", "Japao", "Japao", "#f4f4f4");

    private static readonly HostCity Miami = new("MIA", "Miami", "Estados Unidos", "Hard Rock Stadium", "UTC-04", "miami");
    private static readonly HostCity Toronto = new("TOR", "Toronto", "Canada", "BMO Field", "UTC-04", "toronto");
    private static readonly HostCity MexicoCity = new("MEX", "Mexico City", "Mexico", "Estadio Azteca", "UTC-06", "mexico-city");
    private static readonly HostCity Dallas = new("DAL", "Dallas", "Estados Unidos", "AT&T Stadium", "UTC-05", "dallas");
    private static readonly HostCity LisbonSignal = new("NYNJ", "New York/New Jersey", "Estados Unidos", "MetLife Stadium", "UTC-04", "new-york");

    private static readonly IReadOnlyList<Match> Matches =
    [
        new(
            Guid.Parse("5CDE8DF2-5829-4E2D-9B47-473958DE99E1"),
            "J01",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 11, 20, 0, 0, TimeSpan.Zero),
            Mexico,
            Canada,
            MexicoCity,
            43.2m,
            28.1m,
            28.7m,
            2.12m,
            new AiMatchProjection(PredictionWinner.TeamA, 47.8m, 2.35m, 7.5m, 3.1m, "Altitude e posse favorecem o Mexico")),
        new(
            Guid.Parse("A8BD8D8F-96C9-4A4B-8B4D-3F34CE385284"),
            "J18",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 16, 22, 0, 0, TimeSpan.Zero),
            Brazil,
            Portugal,
            Miami,
            39.4m,
            26.3m,
            34.3m,
            2.45m,
            new AiMatchProjection(PredictionWinner.TeamA, 41.9m, 2.62m, 12.4m, 6.8m, "Transicoes ofensivas em alta")),
        new(
            Guid.Parse("3B292B10-054F-4853-9E82-03A82201CB21"),
            "J27",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 20, 1, 0, 0, TimeSpan.Zero),
            Usa,
            Japan,
            Dallas,
            46.5m,
            24.8m,
            28.7m,
            2.31m,
            new AiMatchProjection(PredictionWinner.TeamA, 50.1m, 2.44m, 9.2m, 4.5m, "Ritmo alto e pressao em casa")),
        new(
            Guid.Parse("5A69D2C9-0BD9-4625-8CEB-F5043FCA7CB0"),
            "O08",
            "Oitavos de final",
            new DateTimeOffset(2026, 6, 29, 23, 0, 0, TimeSpan.Zero),
            France,
            Argentina,
            Toronto,
            33.8m,
            29.4m,
            36.8m,
            2.18m,
            new AiMatchProjection(PredictionWinner.TeamB, 38.7m, 2.21m, 31.6m, 18.9m, "Jogo equilibrado com risco de prolongamento")),
        new(
            Guid.Parse("60C49D73-7BD0-4B36-820E-25CB50E22FD5"),
            "FIN",
            "Final",
            new DateTimeOffset(2026, 7, 19, 19, 0, 0, TimeSpan.Zero),
            Brazil,
            Argentina,
            LisbonSignal,
            35.1m,
            30.6m,
            34.3m,
            2.05m,
            new AiMatchProjection(PredictionWinner.TeamA, 37.4m, 2.18m, 28.6m, 21.4m, "Final com margem curta e penaltis provaveis"),
            IsLive: true)
    ];

    public Task<FanCupDashboard> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        return GetDashboardCoreAsync(cancellationToken);
    }

    private async Task<FanCupDashboard> GetDashboardCoreAsync(CancellationToken cancellationToken)
    {
        var fallbackInsights = BuildAiInsights();
        var aiBundle = await _aiPredictionProvider.GetPredictionsAsync(Matches, fallbackInsights, cancellationToken);
        var matches = Matches
            .Select(match => aiBundle.Projections.TryGetValue(match.Id, out var projection)
                ? match with { AiProjection = projection }
                : match)
            .ToArray();

        var dashboard = new FanCupDashboard(
            CurrentUserName: "Fanatico26",
            CurrentCountryCode: _countryCode,
            CurrentCountryName: GetCountryName(_countryCode),
            IsPremiumUnlocked: _isPremiumUnlocked,
            Matches: matches,
            UserPredictions: new Dictionary<Guid, UserPrediction>(_predictions),
            AiInsights: aiBundle.Insights,
            AiModelName: aiBundle.ModelName,
            IsAiOnline: aiBundle.IsLive,
            HumanRanking: BuildHumanRanking(),
            AiRanking: BuildAiRanking(),
            CountryRanking: BuildCountryRanking(),
            SponsorPrize: BuildSponsorPrize());

        return dashboard;
    }

    public Task<UserPrediction> SavePredictionAsync(
        UserPredictionDraft draft,
        CancellationToken cancellationToken = default)
    {
        var prediction = new UserPrediction(
            draft.MatchId,
            draft.Winner,
            Math.Clamp(draft.Goals, 0, 12),
            draft.ExtraTime,
            draft.Penalties,
            DateTimeOffset.UtcNow);

        _predictions[draft.MatchId] = prediction;
        return Task.FromResult(prediction);
    }

    public Task SetPremiumAccessAsync(bool isUnlocked, CancellationToken cancellationToken = default)
    {
        _isPremiumUnlocked = isUnlocked;
        return Task.CompletedTask;
    }

    public Task SetRepresentedCountryAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        _countryCode = string.IsNullOrWhiteSpace(countryCode) ? "PT" : countryCode.ToUpperInvariant();
        return Task.CompletedTask;
    }

    private static IReadOnlyList<AiInsight> BuildAiInsights() =>
    [
        new("Brasil em alta", "A IA aumentou a chance de titulo de 18.7% para 21.4%.", 2.7m, false),
        new("Golos por jogo", "A media prevista sobe nas fases a eliminar.", 0.23m, false),
        new("Prolongamentos", "Probabilidade acima de 28% nos jogos equilibrados.", 4.3m, true),
        new("Disputas de penaltis", "Cenario mais provavel em quartas e semifinal.", 3.1m, true)
    ];

    private static IReadOnlyList<RankingEntry> BuildHumanRanking() =>
    [
        new(1, "Campeao", "BR", "Brasil", 12540, 32, 11, 13100),
        new(2, "GlobalFan", "PT", "Portugal", 11230, 30, 9, 11920),
        new(3, "Preditor26", "MX", "Mexico", 10890, 29, 8, 11600),
        new(4, "Fanatico", "CA", "Canada", 9780, 26, 7, 10410),
        new(5, "TopPlayer", "US", "Estados Unidos", 9120, 24, 6, 9900),
        new(56, "Voce", "PT", "Portugal", 6250, 18, 4, 7710, IsCurrentUser: true)
    ];

    private static IReadOnlyList<RankingEntry> BuildAiRanking() =>
    [
        new(1, "IA Master", "AI", "FanCup26 IA", 13460, 35, 13, 13460, IsAi: true),
        new(2, "AlgoritmoFC", "AI", "FanCup26 IA", 12310, 33, 12, 12310, IsAi: true),
        new(3, "DataWinner", "AI", "FanCup26 IA", 11070, 30, 10, 11070, IsAi: true),
        new(4, "NeuralFan", "AI", "FanCup26 IA", 9980, 27, 8, 9980, IsAi: true),
        new(5, "IA Champion", "AI", "FanCup26 IA", 9220, 25, 7, 9220, IsAi: true),
        new(56, "Voce", "PT", "Portugal", 6250, 18, 4, 7710, IsCurrentUser: true)
    ];

    private static IReadOnlyList<CountryRanking> BuildCountryRanking() =>
    [
        new(1, "BR", "Brasil", 42810, 915600, 63.4m),
        new(2, "PT", "Portugal", 20140, 684300, 60.8m),
        new(3, "MX", "Mexico", 37200, 631200, 59.1m),
        new(4, "US", "Estados Unidos", 58400, 598700, 57.5m),
        new(5, "CA", "Canada", 18900, 421100, 54.2m)
    ];

    private static SponsorPrize BuildSponsorPrize() =>
        new(
            "Advance",
            "Viagem a Portugal",
            "Concurso gratuito do patrocinador para a final, separado do acesso premium.",
            [
                new("Resultado exato", "Acertar vencedor, total de golos, prolongamento e penaltis da final."),
                new("Quem, quando e como", "Indicar marcador decisivo, minuto/faixa temporal e metodo da vitoria."),
                new("Desempate auditavel", "Ganha a submissao valida mais antiga apos aplicacao dos criterios objetivos."),
                new("Separacao comercial", "Comprar premium nao aumenta a probabilidade de ganhar o premio.")
            ]);

    private static string GetCountryName(string countryCode) =>
        countryCode.ToUpperInvariant() switch
        {
            "BR" => "Brasil",
            "MX" => "Mexico",
            "US" => "Estados Unidos",
            "CA" => "Canada",
            "AR" => "Argentina",
            "FR" => "Franca",
            _ => "Portugal"
        };
}
