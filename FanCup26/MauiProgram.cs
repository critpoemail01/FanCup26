using FanCup26.Application.Contracts;
using FanCup26.Infrastructure.Persistence;
using FanCup26.Infrastructure.Services;
using FanCup26.Services;
using FanCup26.Shared.Services;
using Microsoft.Extensions.Logging;

namespace FanCup26;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddSingleton<IFormFactor, FormFactor>();
        builder.Services.AddSingleton(new OllamaPredictionOptions
        {
            BaseUrl = "http://172.20.10.55:11434"
        });
        builder.Services.AddSingleton<IAiPredictionProvider, OllamaAiPredictionProvider>();
        builder.Services.AddFanCup26Persistence(Environment.GetEnvironmentVariable("FANCUP26_CONNECTION_STRING"));

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
