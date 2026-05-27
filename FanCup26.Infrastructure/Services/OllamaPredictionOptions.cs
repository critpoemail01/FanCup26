namespace FanCup26.Infrastructure.Services;

public sealed class OllamaPredictionOptions
{
    public string BaseUrl { get; init; } = "http://172.20.10.55:11434";

    public int TimeoutSeconds { get; init; } = 60;

    public int CacheMinutes { get; init; } = 10;

    public IReadOnlyList<string> PreferredModels { get; init; } =
    [
        "gpt-oss:120b-cloud",
        "minimax-m2:cloud",
        "gpt-oss:20b-cloud",
        "glm-4.6:cloud",
        "deepseek-v3.1:671b-cloud",
        "ministral-3:14b-cloud"
    ];
}
