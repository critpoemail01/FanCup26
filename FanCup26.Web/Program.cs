using FanCup26.Web.Components;
using FanCup26.Application.Contracts;
using FanCup26.Infrastructure.Persistence;
using FanCup26.Infrastructure.Services;
using FanCup26.Shared.Services;
using FanCup26.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add device-specific services used by the FanCup26.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddSingleton(new OllamaPredictionOptions
{
    BaseUrl = builder.Configuration["Ollama:BaseUrl"] ?? "http://172.20.10.55:11434"
});
builder.Services.AddSingleton<IAiPredictionProvider, OllamaAiPredictionProvider>();
builder.Services.AddFanCup26Persistence(
    builder.Configuration.GetConnectionString("FanCup26") ??
    Environment.GetEnvironmentVariable("FANCUP26_CONNECTION_STRING"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(FanCup26.Shared._Imports).Assembly);

app.Run();
