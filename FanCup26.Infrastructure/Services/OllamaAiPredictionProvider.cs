using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FanCup26.Application.Contracts;
using FanCup26.Domain;

namespace FanCup26.Infrastructure.Services;

public sealed class OllamaAiPredictionProvider : IAiPredictionProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly OllamaPredictionOptions _options;
    private readonly SemaphoreSlim _cacheLock = new(1, 1);
    private AiPredictionBundle? _cachedBundle;
    private DateTimeOffset _cacheUntil;

    public OllamaAiPredictionProvider(OllamaPredictionOptions options)
    {
        _options = options;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(Math.Max(10, options.TimeoutSeconds))
        };
    }

    public async Task<AiPredictionBundle> GetPredictionsAsync(
        IReadOnlyList<Match> matches,
        IReadOnlyList<AiInsight> fallbackInsights,
        CancellationToken cancellationToken = default)
    {
        if (_cachedBundle is not null && DateTimeOffset.UtcNow < _cacheUntil)
        {
            return _cachedBundle;
        }

        await _cacheLock.WaitAsync(cancellationToken);
        try
        {
            if (_cachedBundle is not null && DateTimeOffset.UtcNow < _cacheUntil)
            {
                return _cachedBundle;
            }

            var fallback = BuildFallback(matches, fallbackInsights);
            var modelNames = await GetOrderedModelsAsync(cancellationToken);

            foreach (var modelName in modelNames)
            {
                try
                {
                    var bundle = await AskModelAsync(modelName, matches, fallbackInsights, cancellationToken);
                    if (bundle.Projections.Count > 0)
                    {
                        _cachedBundle = bundle;
                        _cacheUntil = DateTimeOffset.UtcNow.AddMinutes(Math.Max(1, _options.CacheMinutes));
                        return bundle;
                    }
                }
                catch
                {
                    // The next configured model is the redundancy path.
                }
            }

            _cachedBundle = fallback;
            _cacheUntil = DateTimeOffset.UtcNow.AddMinutes(1);
            return fallback;
        }
        finally
        {
            _cacheLock.Release();
        }
    }

    private async Task<IReadOnlyList<string>> GetOrderedModelsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync("api/tags", cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var available = document.RootElement
                .GetProperty("models")
                .EnumerateArray()
                .Select(model => model.TryGetProperty("name", out var name) ? name.GetString() : null)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (available.Length == 0)
            {
                return _options.PreferredModels;
            }

            return available
                .OrderByDescending(ModelScore)
                .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        catch
        {
            return _options.PreferredModels;
        }
    }

    private async Task<AiPredictionBundle> AskModelAsync(
        string modelName,
        IReadOnlyList<Match> matches,
        IReadOnlyList<AiInsight> fallbackInsights,
        CancellationToken cancellationToken)
    {
        var prompt = BuildPrompt(matches);
        var request = new
        {
            model = modelName,
            stream = false,
            format = "json",
            options = new
            {
                temperature = 0.2,
                top_p = 0.85
            },
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "Responde apenas JSON valido, sem markdown. Usa probabilidades 0-100. winner deve ser exatamente TeamA, Draw ou TeamB. Escreve todos os textos em portugues de Portugal, sem ingles."
                },
                new
                {
                    role = "user",
                    content = prompt
                }
            }
        };

        using var response = await _httpClient.PostAsJsonAsync("api/chat", request, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var content = document.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("Ollama response did not include content.");
        }

        var json = ExtractJson(content);
        var parsed = ParseForecast(json, matches, fallbackInsights);
        return parsed with { ModelName = modelName, IsLive = true };
    }

    private static string BuildPrompt(IReadOnlyList<Match> matches)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Gera previsoes para a app FanCup26 no Mundial 2026.");
        builder.AppendLine("Cada jogo e neutro e associado a cidade anfitria, sem casa/fora.");
        builder.AppendLine("Devolve exatamente este objeto JSON:");
        builder.AppendLine("{\"matches\":[{\"code\":\"J01\",\"winner\":\"TeamA\",\"winnerChance\":48.5,\"expectedGoals\":2.35,\"extraTimeChance\":8.2,\"penaltiesChance\":4.1,\"signal\":\"texto curto\"}],\"insights\":[{\"title\":\"texto\",\"description\":\"texto\",\"delta\":2.7,\"premiumOnly\":false}]}");
        builder.AppendLine("Jogos:");

        foreach (var match in matches)
        {
            builder.Append("- code: ").Append(match.Code)
                .Append("; stage: ").Append(match.Stage)
                .Append("; city: ").Append(match.City.Name).Append(", ").Append(match.City.Country)
                .Append("; venue: ").Append(match.City.Venue)
                .Append("; kickoffUtc: ").Append(match.Kickoff.UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))
                .Append("; TeamA: ").Append(match.TeamA.Name).Append(" (").Append(match.TeamA.Country).Append(')')
                .Append("; TeamB: ").Append(match.TeamB.Name).Append(" (").Append(match.TeamB.Country).Append(')')
                .Append("; humanTeamAChance: ").Append(match.HumanTeamAChance.ToString(CultureInfo.InvariantCulture))
                .Append("; humanDrawChance: ").Append(match.HumanDrawChance.ToString(CultureInfo.InvariantCulture))
                .Append("; humanTeamBChance: ").Append(match.HumanTeamBChance.ToString(CultureInfo.InvariantCulture))
                .Append("; humanExpectedGoals: ").Append(match.HumanExpectedGoals.ToString(CultureInfo.InvariantCulture))
                .AppendLine();
        }

        builder.AppendLine("Os insights devem resumir tendencia de vencedor, golos, prolongamento e penaltis. Escreve titulos e descricoes em portugues de Portugal, sem palavras em ingles e sem prometer certezas.");
        return builder.ToString();
    }

    private static AiPredictionBundle ParseForecast(
        string json,
        IReadOnlyList<Match> matches,
        IReadOnlyList<AiInsight> fallbackInsights)
    {
        using var document = JsonDocument.Parse(json);
        var projections = new Dictionary<Guid, AiMatchProjection>();

        if (document.RootElement.TryGetProperty("matches", out var matchesElement) &&
            matchesElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in matchesElement.EnumerateArray())
            {
                var code = GetString(item, "code");
                var match = matches.FirstOrDefault(match => match.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
                if (match is null)
                {
                    continue;
                }

                var winner = ParseWinner(GetString(item, "winner"), match);
                var fallback = match.AiProjection;
                var projection = new AiMatchProjection(
                    winner,
                    ClampDecimal(GetDecimal(item, "winnerChance", fallback.WinnerChance), 1m, 99m),
                    ClampDecimal(GetDecimal(item, "expectedGoals", fallback.ExpectedGoals), 0m, 8m),
                    ClampDecimal(GetDecimal(item, "extraTimeChance", fallback.ExtraTimeChance), 0m, 100m),
                    ClampDecimal(GetDecimal(item, "penaltiesChance", fallback.PenaltiesChance), 0m, 100m),
                    CleanSignal(GetString(item, "signal"), fallback.Signal));

                projections[match.Id] = projection;
            }
        }

        var insights = ParseInsights(document.RootElement, fallbackInsights);
        return new AiPredictionBundle(projections, insights, "heuristica-local", false);
    }

    private static IReadOnlyList<AiInsight> ParseInsights(JsonElement root, IReadOnlyList<AiInsight> fallbackInsights)
    {
        if (!root.TryGetProperty("insights", out var insightsElement) ||
            insightsElement.ValueKind != JsonValueKind.Array)
        {
            return fallbackInsights;
        }

        var insights = new List<AiInsight>();
        foreach (var item in insightsElement.EnumerateArray())
        {
            var title = CleanSignal(GetString(item, "title"), string.Empty);
            var description = CleanSignal(GetString(item, "description"), string.Empty);
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
            {
                continue;
            }

            insights.Add(new AiInsight(
                title,
                description,
                ClampDecimal(GetDecimal(item, "delta", 0m), -99m, 99m),
                GetBool(item, "premiumOnly")));
        }

        return insights.Count == 0 ? fallbackInsights : insights.Take(4).ToArray();
    }

    private static AiPredictionBundle BuildFallback(IReadOnlyList<Match> matches, IReadOnlyList<AiInsight> fallbackInsights)
    {
        return new AiPredictionBundle(
            matches.ToDictionary(match => match.Id, match => match.AiProjection),
            fallbackInsights,
            "heuristica-local",
            IsLive: false);
    }

    private static int ModelScore(string name)
    {
        var lower = name.ToLowerInvariant();
        if (lower.Contains("gpt-oss:120b"))
        {
            return 100;
        }

        if (lower.Contains("minimax-m2"))
        {
            return 95;
        }

        if (lower.Contains("gpt-oss:20b"))
        {
            return 90;
        }

        if (lower.Contains("glm-4.6"))
        {
            return 84;
        }

        if (lower.Contains("deepseek-v3.1"))
        {
            return 75;
        }

        if (lower.Contains("ministral"))
        {
            return 60;
        }

        if (lower.Contains("qwen3-coder"))
        {
            return 50;
        }

        if (lower.Contains("qwen3-vl"))
        {
            return 45;
        }

        return 10;
    }

    private static string ExtractJson(string content)
    {
        var start = content.IndexOf('{');
        var end = content.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            throw new JsonException("Could not find a JSON object in the model response.");
        }

        return content[start..(end + 1)];
    }

    private static PredictionWinner ParseWinner(string value, Match match)
    {
        var normalized = value.Trim().ToLowerInvariant();
        if (normalized is "teama" or "team_a" or "a")
        {
            return PredictionWinner.TeamA;
        }

        if (normalized is "teamb" or "team_b" or "b")
        {
            return PredictionWinner.TeamB;
        }

        if (normalized is "draw" or "empate" or "x")
        {
            return PredictionWinner.Draw;
        }

        if (normalized.Contains(match.TeamA.Name.ToLowerInvariant()) ||
            normalized.Contains(match.TeamA.Code.ToLowerInvariant()))
        {
            return PredictionWinner.TeamA;
        }

        if (normalized.Contains(match.TeamB.Name.ToLowerInvariant()) ||
            normalized.Contains(match.TeamB.Code.ToLowerInvariant()))
        {
            return PredictionWinner.TeamB;
        }

        return match.AiProjection.Pick;
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private static bool GetBool(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) &&
               property.ValueKind is JsonValueKind.True or JsonValueKind.False &&
               property.GetBoolean();
    }

    private static decimal GetDecimal(JsonElement element, string propertyName, decimal fallback)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return fallback;
        }

        if (property.ValueKind == JsonValueKind.Number && property.TryGetDecimal(out var number))
        {
            return number;
        }

        if (property.ValueKind == JsonValueKind.String &&
            decimal.TryParse(property.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
        {
            return parsed;
        }

        return fallback;
    }

    private static decimal ClampDecimal(decimal value, decimal min, decimal max)
    {
        return Math.Min(max, Math.Max(min, value));
    }

    private static string CleanSignal(string value, string fallback)
    {
        var signal = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        signal = signal.ReplaceLineEndings(" ");
        return signal.Length <= 140 ? signal : signal[..140];
    }
}
