# FanCup26

Aplicacao Blazor Hybrid para previsoes do Mundial 2026, com uma experiencia web em Blazor Web App e uma experiencia mobile/desktop em .NET MAUI Blazor Hybrid.

## Estrutura

- `FanCup26.Domain`: entidades e modelos do dominio, como jogos, cidades anfitrias, rankings, previsoes e premio do patrocinador.
- `FanCup26.Application`: contratos e regras de aplicacao, incluindo o calculo inicial de pontos projetados.
- `FanCup26.Infrastructure`: implementacao in-memory com dados seed para o primeiro MVP.
- `FanCup26.Infrastructure.Services.OllamaAiPredictionProvider`: cliente Ollama com selecao automatica de modelo e fallback.
- `FanCup26.Shared`: UI Razor partilhada entre web e mobile.
- `FanCup26.Web`: host Blazor Web App para browser.
- `FanCup26`: host .NET MAUI Blazor Hybrid para Android, iOS, MacCatalyst e Windows.

## Funcionalidades ja modeladas

- Previsao de vencedor, total de golos, prolongamento e penaltis.
- Associacao de cada jogo a cidade anfitria, sem logica casa/fora.
- Ranking humano, ranking IA, ranking por pais e comparativo Humano vs IA.
- Area "Previsao IA FanCup26" com bloqueio premium de baixo custo.
- Banner publicitario no host web/browser.
- Cartao partilhavel e representacao do utilizador por pais.
- Concurso gratuito do patrocinador Advance com criterios objetivos e separado do premium.
- Previsoes IA via Ollama em `http://172.20.10.55:11434`, com cache e redundancia entre modelos disponiveis. A prioridade atual e `gpt-oss:120b-cloud`, depois `minimax-m2:cloud`, `gpt-oss:20b-cloud`, `glm-4.6:cloud`, `deepseek-v3.1:671b-cloud` e `ministral-3:14b-cloud`.

## Executar

Web:

```powershell
dotnet run --project FanCup26.Web\FanCup26.Web.csproj
```

MAUI Windows:

```powershell
dotnet build FanCup26\FanCup26.csproj -f net10.0-windows10.0.19041.0
```

## Migrations

As migrations EF Core vivem em `FanCup26.Infrastructure`. A connection string deve ser passada por variavel de ambiente para evitar gravar credenciais no repositorio:

```powershell
$env:FANCUP26_CONNECTION_STRING='<connection-string>'
dotnet ef migrations add InitialCreate --project FanCup26.Infrastructure --startup-project FanCup26.Web --context FanCup26DbContext
dotnet ef database update --project FanCup26.Infrastructure --startup-project FanCup26.Web --context FanCup26DbContext
```

## Estado atual

Esta versao usa dados mockados em memoria para utilizadores/rankings, mas as previsoes IA ja tentam usar o Ollama configurado em `FanCup26.Web/appsettings.json`. A proxima etapa natural e substituir `InMemoryFanCupDataService` por API/EF, persistir previsoes por utilizador, autenticar jogadores e ligar pagamentos/patrocinador com regras legais finais.
