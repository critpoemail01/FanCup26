using FanCup26.Application.Contracts;
using FanCup26.Domain;
using FanCup26.Infrastructure.Persistence;
using FanCup26.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FanCup26.Infrastructure.Services;

public sealed class EfFanCupDataService : IFanCupDataService
{
    private static readonly Guid DemoUserId = Guid.Parse("7FEE9B3A-3685-4482-9A42-A37CC96910E1");

    private readonly FanCup26DbContext _dbContext;
    private readonly IAiPredictionProvider _aiPredictionProvider;
    private readonly ICurrentFanCupUserContext _currentUser;

    public EfFanCupDataService(
        FanCup26DbContext dbContext,
        IAiPredictionProvider aiPredictionProvider,
        ICurrentFanCupUserContext currentUser)
    {
        _dbContext = dbContext;
        _aiPredictionProvider = aiPredictionProvider;
        _currentUser = currentUser;
    }

    public async Task<FanCupDashboard> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var user = await GetOrCreateCurrentUserAsync(cancellationToken);
        var countries = await LoadCountryLookupAsync(cancellationToken);
        var persistedMatches = await _dbContext.Matches
            .AsNoTracking()
            .Include(match => match.TeamA)
            .Include(match => match.TeamB)
            .Include(match => match.HostCity)
            .Include(match => match.AiProjection)
            .OrderBy(match => match.KickoffUtc)
            .ToArrayAsync(cancellationToken);

        var fallbackInsights = await LoadAiInsightsAsync(cancellationToken);
        var matches = persistedMatches
            .Select(match => ToDomain(match, countries))
            .ToArray();

        var aiBundle = await _aiPredictionProvider.GetPredictionsAsync(
            matches,
            fallbackInsights,
            cancellationToken);

        if (aiBundle.IsLive)
        {
            await PersistAiBundleAsync(aiBundle, cancellationToken);
        }

        var projectedMatches = matches
            .Select(match => aiBundle.Projections.TryGetValue(match.Id, out var projection)
                ? match with { AiProjection = projection }
                : match)
            .ToArray();

        var predictions = await _dbContext.UserPredictions
            .AsNoTracking()
            .Where(prediction => prediction.UserId == user.Id)
            .ToDictionaryAsync(
                prediction => prediction.MatchId,
                prediction => new UserPrediction(
                    prediction.MatchId,
                    prediction.Winner,
                    prediction.Goals,
                    prediction.ExtraTime,
                    prediction.Penalties,
                    prediction.SubmittedAt),
                cancellationToken);

        return new FanCupDashboard(
            CurrentUserName: user.DisplayName,
            CurrentCountryCode: user.CountryCode,
            CurrentCountryName: GetCountryName(user.CountryCode, countries),
            IsPremiumUnlocked: user.IsPremiumUnlocked,
            Matches: projectedMatches,
            UserPredictions: predictions,
            AiInsights: aiBundle.Insights,
            AiModelName: aiBundle.ModelName,
            IsAiOnline: aiBundle.IsLive,
            HumanRanking: await LoadRankingAsync("human", user, countries, cancellationToken),
            AiRanking: await LoadRankingAsync("ai", user, countries, cancellationToken),
            CountryRanking: await LoadCountryRankingAsync(cancellationToken),
            SponsorPrize: await LoadSponsorPrizeAsync(cancellationToken));
    }

    public async Task<UserPrediction> SavePredictionAsync(
        UserPredictionDraft draft,
        CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var user = await GetOrCreateCurrentUserAsync(cancellationToken);
        var matchExists = await _dbContext.Matches
            .AnyAsync(match => match.Id == draft.MatchId, cancellationToken);

        if (!matchExists)
        {
            throw new InvalidOperationException("Cannot save a prediction for an unknown match.");
        }

        var submittedAt = DateTimeOffset.UtcNow;
        var prediction = await _dbContext.UserPredictions
            .FirstOrDefaultAsync(
                item => item.UserId == user.Id && item.MatchId == draft.MatchId,
                cancellationToken);

        if (prediction is null)
        {
            prediction = new UserPredictionEntity
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                MatchId = draft.MatchId
            };

            _dbContext.UserPredictions.Add(prediction);
        }

        prediction.Winner = draft.Winner;
        prediction.Goals = Math.Clamp(draft.Goals, 0, 12);
        prediction.ExtraTime = draft.ExtraTime;
        prediction.Penalties = draft.Penalties;
        prediction.SubmittedAt = submittedAt;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UserPrediction(
            prediction.MatchId,
            prediction.Winner,
            prediction.Goals,
            prediction.ExtraTime,
            prediction.Penalties,
            prediction.SubmittedAt);
    }

    public async Task SetPremiumAccessAsync(bool isUnlocked, CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var user = await GetOrCreateCurrentUserAsync(cancellationToken);
        user.IsPremiumUnlocked = isUnlocked;

        if (isUnlocked)
        {
            var hasActiveEntitlement = await _dbContext.PremiumEntitlements
                .AnyAsync(
                    entitlement => entitlement.UserId == user.Id && entitlement.IsActive,
                    cancellationToken);

            if (!hasActiveEntitlement)
            {
                _dbContext.PremiumEntitlements.Add(new PremiumEntitlementEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Amount = 0m,
                    Currency = "EUR",
                    Provider = "manual",
                    ExternalReference = "demo-unlock",
                    IsActive = true,
                    PurchasedAt = DateTimeOffset.UtcNow
                });
            }
        }
        else
        {
            var activeEntitlements = await _dbContext.PremiumEntitlements
                .Where(entitlement => entitlement.UserId == user.Id && entitlement.IsActive)
                .ToArrayAsync(cancellationToken);

            foreach (var entitlement in activeEntitlements)
            {
                entitlement.IsActive = false;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SetRepresentedCountryAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var normalizedCountryCode = string.IsNullOrWhiteSpace(countryCode)
            ? "PT"
            : countryCode.Trim().ToUpperInvariant();

        if (!await _dbContext.Countries.AnyAsync(country => country.Code == normalizedCountryCode, cancellationToken))
        {
            _dbContext.Countries.Add(new CountryEntity
            {
                Code = normalizedCountryCode,
                Name = normalizedCountryCode,
                PlayerCount = 0,
                Points = 0,
                Accuracy = 0m
            });
        }

        var user = await GetOrCreateCurrentUserAsync(cancellationToken);
        user.CountryCode = normalizedCountryCode;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<FanCupUserEntity> GetOrCreateCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? DemoUserId;
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(item => item.Id == userId, cancellationToken);

        if (user is not null)
        {
            return user;
        }

        if (_currentUser.UserId is not null)
        {
            _currentUser.SignOut();
            return await GetOrCreateCurrentUserAsync(cancellationToken);
        }

        user = new FanCupUserEntity
        {
            Id = DemoUserId,
            DisplayName = "Fanatico26",
            CountryCode = "PT",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    private async Task<IReadOnlyDictionary<string, CountryEntity>> LoadCountryLookupAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Countries
            .AsNoTracking()
            .ToDictionaryAsync(country => country.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
    }

    private async Task<IReadOnlyList<AiInsight>> LoadAiInsightsAsync(CancellationToken cancellationToken)
    {
        var insights = await _dbContext.AiInsights
            .AsNoTracking()
            .OrderByDescending(insight => insight.GeneratedAt)
            .Take(4)
            .Select(insight => new AiInsight(
                insight.Title,
                insight.Description,
                insight.Delta,
                insight.PremiumOnly))
            .ToArrayAsync(cancellationToken);

        return insights.Length == 0 ? BuildFallbackInsights() : insights;
    }

    private async Task<IReadOnlyList<RankingEntry>> LoadRankingAsync(
        string rankingType,
        FanCupUserEntity currentUser,
        IReadOnlyDictionary<string, CountryEntity> countries,
        CancellationToken cancellationToken)
    {
        var ranking = await _dbContext.RankingEntries
            .AsNoTracking()
            .Where(entry => entry.RankingType == rankingType)
            .OrderBy(entry => entry.Position)
            .Select(entry => new
            {
                entry.Position,
                entry.DisplayName,
                entry.CountryCode,
                entry.Points,
                entry.CorrectWinners,
                entry.ExactGoalPredictions,
                entry.AiProjectedPoints,
                entry.IsCurrentUser,
                entry.IsAi
            })
            .ToArrayAsync(cancellationToken);

        return ranking
            .Select(entry =>
            {
                var countryCode = entry.IsCurrentUser ? currentUser.CountryCode : entry.CountryCode;
                return new RankingEntry(
                    entry.Position,
                    entry.IsCurrentUser ? "Voce" : entry.DisplayName,
                    countryCode,
                    GetCountryName(countryCode, countries),
                    entry.Points,
                    entry.CorrectWinners,
                    entry.ExactGoalPredictions,
                    entry.AiProjectedPoints,
                    entry.IsCurrentUser,
                    entry.IsAi);
            })
            .ToArray();
    }

    private async Task<IReadOnlyList<CountryRanking>> LoadCountryRankingAsync(CancellationToken cancellationToken)
    {
        var countries = await _dbContext.Countries
            .AsNoTracking()
            .Where(country => country.Code != "AI")
            .OrderByDescending(country => country.Points)
            .ThenBy(country => country.Name)
            .ToArrayAsync(cancellationToken);

        return countries
            .Select((country, index) => new CountryRanking(
                index + 1,
                country.Code,
                country.Name,
                country.PlayerCount,
                country.Points,
                country.Accuracy))
            .ToArray();
    }

    private async Task<SponsorPrize> LoadSponsorPrizeAsync(CancellationToken cancellationToken)
    {
        var prize = await _dbContext.SponsorPrizes
            .AsNoTracking()
            .Include(item => item.Rules)
            .OrderBy(item => item.SponsorName)
            .FirstOrDefaultAsync(cancellationToken);

        if (prize is null)
        {
            return BuildSponsorPrize();
        }

        return new SponsorPrize(
            prize.SponsorName,
            prize.PrizeName,
            prize.Summary,
            prize.Rules
                .OrderBy(rule => rule.SortOrder)
                .Select(rule => new PrizeRule(rule.Title, rule.Description))
                .ToArray());
    }

    private async Task PersistAiBundleAsync(
        AiPredictionBundle aiBundle,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var matchIds = aiBundle.Projections.Keys.ToArray();
        var persistedProjections = await _dbContext.AiMatchProjections
            .Where(projection => matchIds.Contains(projection.MatchId))
            .ToDictionaryAsync(projection => projection.MatchId, cancellationToken);

        foreach (var (matchId, projection) in aiBundle.Projections)
        {
            if (!persistedProjections.TryGetValue(matchId, out var entity))
            {
                entity = new AiMatchProjectionEntity
                {
                    MatchId = matchId
                };

                _dbContext.AiMatchProjections.Add(entity);
            }

            entity.Pick = projection.Pick;
            entity.WinnerChance = projection.WinnerChance;
            entity.ExpectedGoals = projection.ExpectedGoals;
            entity.ExtraTimeChance = projection.ExtraTimeChance;
            entity.PenaltiesChance = projection.PenaltiesChance;
            entity.Signal = projection.Signal;
            entity.ModelName = aiBundle.ModelName;
            entity.GeneratedAt = now;
        }

        var hasRecentInsights = await _dbContext.AiInsights
            .AnyAsync(
                insight => insight.ModelName == aiBundle.ModelName &&
                           insight.GeneratedAt > now.AddMinutes(-5),
                cancellationToken);

        if (!hasRecentInsights)
        {
            foreach (var insight in aiBundle.Insights.Take(4))
            {
                _dbContext.AiInsights.Add(new AiInsightEntity
                {
                    Id = Guid.NewGuid(),
                    Title = insight.Title,
                    Description = insight.Description,
                    Delta = insight.Delta,
                    PremiumOnly = insight.PremiumOnly,
                    ModelName = aiBundle.ModelName,
                    GeneratedAt = now
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSeedDataAsync(CancellationToken cancellationToken)
    {
        await EnsureCountriesAsync(cancellationToken);
        await EnsureTeamsAsync(cancellationToken);
        await EnsureHostCitiesAsync(cancellationToken);
        await EnsureMatchesAsync(cancellationToken);
        await EnsureAiProjectionsAsync(cancellationToken);
        await EnsureRankingsAsync(cancellationToken);
        await EnsureInsightsAsync(cancellationToken);
        await EnsureSponsorPrizeAsync(cancellationToken);
        await GetOrCreateCurrentUserAsync(cancellationToken);
    }

    private async Task EnsureCountriesAsync(CancellationToken cancellationToken)
    {
        var countries = await _dbContext.Countries
            .ToDictionaryAsync(country => country.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var seed in CountrySeeds)
        {
            if (!countries.TryGetValue(seed.Code, out var country))
            {
                _dbContext.Countries.Add(new CountryEntity
                {
                    Code = seed.Code,
                    Name = seed.Name,
                    PlayerCount = seed.Players,
                    Points = seed.Points,
                    Accuracy = seed.Accuracy
                });
                continue;
            }

            if (country.PlayerCount == 0 && country.Points == 0 && country.Accuracy == 0m)
            {
                country.PlayerCount = seed.Players;
                country.Points = seed.Points;
                country.Accuracy = seed.Accuracy;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureTeamsAsync(CancellationToken cancellationToken)
    {
        var existingCodes = await _dbContext.Teams
            .Select(team => team.Code)
            .ToArrayAsync(cancellationToken);
        var existing = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var seed in TeamSeeds.Where(seed => !existing.Contains(seed.Code)))
        {
            _dbContext.Teams.Add(new TeamEntity
            {
                Id = seed.Id,
                Code = seed.Code,
                Name = seed.Name,
                CountryCode = seed.CountryCode,
                Color = seed.Color
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureHostCitiesAsync(CancellationToken cancellationToken)
    {
        var existingCodes = await _dbContext.HostCities
            .Select(city => city.Code)
            .ToArrayAsync(cancellationToken);
        var existing = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var seed in HostCitySeeds.Where(seed => !existing.Contains(seed.Code)))
        {
            _dbContext.HostCities.Add(new HostCityEntity
            {
                Id = seed.Id,
                Code = seed.Code,
                Name = seed.Name,
                CountryCode = seed.CountryCode,
                Venue = seed.Venue,
                TimeZone = seed.TimeZone,
                ImageKey = seed.ImageKey
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureMatchesAsync(CancellationToken cancellationToken)
    {
        var existingCodes = await _dbContext.Matches
            .Select(match => match.Code)
            .ToArrayAsync(cancellationToken);
        var existing = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var teamIds = await _dbContext.Teams
            .ToDictionaryAsync(team => team.Code, team => team.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var cityIds = await _dbContext.HostCities
            .ToDictionaryAsync(city => city.Code, city => city.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var seed in MatchSeeds.Where(seed => !existing.Contains(seed.Code)))
        {
            _dbContext.Matches.Add(new WorldCupMatchEntity
            {
                Id = seed.Id,
                Code = seed.Code,
                Stage = seed.Stage,
                KickoffUtc = seed.KickoffUtc,
                TeamAId = teamIds[seed.TeamACode],
                TeamBId = teamIds[seed.TeamBCode],
                HostCityId = cityIds[seed.HostCityCode],
                HumanTeamAChance = seed.HumanTeamAChance,
                HumanDrawChance = seed.HumanDrawChance,
                HumanTeamBChance = seed.HumanTeamBChance,
                HumanExpectedGoals = seed.HumanExpectedGoals,
                IsLive = seed.IsLive
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureAiProjectionsAsync(CancellationToken cancellationToken)
    {
        var projectionMatchIds = await _dbContext.AiMatchProjections
            .Select(projection => projection.MatchId)
            .ToArrayAsync(cancellationToken);
        var existing = projectionMatchIds.ToHashSet();
        var matchIds = await _dbContext.Matches
            .ToDictionaryAsync(match => match.Code, match => match.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var seed in MatchSeeds.Where(seed => !existing.Contains(matchIds[seed.Code])))
        {
            _dbContext.AiMatchProjections.Add(new AiMatchProjectionEntity
            {
                MatchId = matchIds[seed.Code],
                Pick = seed.AiPick,
                WinnerChance = seed.AiWinnerChance,
                ExpectedGoals = seed.AiExpectedGoals,
                ExtraTimeChance = seed.AiExtraTimeChance,
                PenaltiesChance = seed.AiPenaltiesChance,
                Signal = seed.AiSignal,
                ModelName = "heuristica-local",
                GeneratedAt = DateTimeOffset.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRankingsAsync(CancellationToken cancellationToken)
    {
        var hasHumanRanking = await _dbContext.RankingEntries
            .AnyAsync(entry => entry.RankingType == "human", cancellationToken);
        var hasAiRanking = await _dbContext.RankingEntries
            .AnyAsync(entry => entry.RankingType == "ai", cancellationToken);

        if (!hasHumanRanking)
        {
            _dbContext.RankingEntries.AddRange(HumanRankingSeeds.Select(ToEntity));
        }

        if (!hasAiRanking)
        {
            _dbContext.RankingEntries.AddRange(AiRankingSeeds.Select(ToEntity));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureInsightsAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.AiInsights.AnyAsync(cancellationToken))
        {
            return;
        }

        _dbContext.AiInsights.AddRange(BuildFallbackInsights().Select(insight => new AiInsightEntity
        {
            Id = Guid.NewGuid(),
            Title = insight.Title,
            Description = insight.Description,
            Delta = insight.Delta,
            PremiumOnly = insight.PremiumOnly,
            ModelName = "heuristica-local",
            GeneratedAt = DateTimeOffset.UtcNow
        }));

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSponsorPrizeAsync(CancellationToken cancellationToken)
    {
        var sponsorPrizeId = Guid.Parse("35823D5D-56A6-4E7F-8C62-8086EA5F8948");
        var prize = await _dbContext.SponsorPrizes
            .Include(item => item.Rules)
            .FirstOrDefaultAsync(item => item.Id == sponsorPrizeId, cancellationToken);

        if (prize is null)
        {
            prize = new SponsorPrizeEntity
            {
                Id = sponsorPrizeId,
                SponsorName = "Advance",
                PrizeName = "Viagem a Portugal",
                Summary = "Concurso gratuito do patrocinador para a final, separado do acesso premium."
            };

            _dbContext.SponsorPrizes.Add(prize);
        }

        if (prize.Rules.Count == 0)
        {
            _dbContext.SponsorPrizeRules.AddRange(
                new SponsorPrizeRuleEntity
                {
                    Id = Guid.Parse("C9005413-2EF6-435B-B2E7-2538DCA61EE9"),
                    SponsorPrizeId = sponsorPrizeId,
                    SortOrder = 1,
                    Title = "Resultado exato",
                    Description = "Acertar vencedor, total de golos, prolongamento e penaltis da final."
                },
                new SponsorPrizeRuleEntity
                {
                    Id = Guid.Parse("95E88D9D-70D4-4B4E-9232-F8406419C6F9"),
                    SponsorPrizeId = sponsorPrizeId,
                    SortOrder = 2,
                    Title = "Quem, quando e como",
                    Description = "Indicar marcador decisivo, momento e metodo da vitoria."
                },
                new SponsorPrizeRuleEntity
                {
                    Id = Guid.Parse("6D841B51-BC02-4647-98EA-D11EAA1CB63B"),
                    SponsorPrizeId = sponsorPrizeId,
                    SortOrder = 3,
                    Title = "Desempate auditavel",
                    Description = "Ganha a submissao valida mais antiga apos aplicacao dos criterios objetivos."
                },
                new SponsorPrizeRuleEntity
                {
                    Id = Guid.Parse("8C42B748-EE4E-4269-8B2A-A2B01AB6EE68"),
                    SponsorPrizeId = sponsorPrizeId,
                    SortOrder = 4,
                    Title = "Separacao comercial",
                    Description = "Comprar premium nao aumenta a probabilidade de ganhar o premio."
                });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Match ToDomain(
        WorldCupMatchEntity match,
        IReadOnlyDictionary<string, CountryEntity> countries)
    {
        var projection = match.AiProjection is null
            ? new AiMatchProjection(
                PredictionWinner.TeamA,
                50m,
                match.HumanExpectedGoals,
                0m,
                0m,
                "Sem projecao IA persistida.")
            : new AiMatchProjection(
                match.AiProjection.Pick,
                match.AiProjection.WinnerChance,
                match.AiProjection.ExpectedGoals,
                match.AiProjection.ExtraTimeChance,
                match.AiProjection.PenaltiesChance,
                match.AiProjection.Signal);

        return new Match(
            match.Id,
            match.Code,
            match.Stage,
            match.KickoffUtc,
            ToDomain(match.TeamA, countries),
            ToDomain(match.TeamB, countries),
            ToDomain(match.HostCity, countries),
            match.HumanTeamAChance,
            match.HumanDrawChance,
            match.HumanTeamBChance,
            match.HumanExpectedGoals,
            projection,
            match.IsLive);
    }

    private static Team ToDomain(
        TeamEntity team,
        IReadOnlyDictionary<string, CountryEntity> countries)
    {
        return new Team(
            team.Code,
            team.Name,
            GetCountryName(team.CountryCode, countries),
            team.Color);
    }

    private static HostCity ToDomain(
        HostCityEntity city,
        IReadOnlyDictionary<string, CountryEntity> countries)
    {
        return new HostCity(
            city.Code,
            city.Name,
            GetCountryName(city.CountryCode, countries),
            city.Venue,
            city.TimeZone,
            city.ImageKey);
    }

    private static string GetCountryName(
        string countryCode,
        IReadOnlyDictionary<string, CountryEntity> countries)
    {
        return countries.TryGetValue(countryCode, out var country)
            ? country.Name
            : countryCode;
    }

    private static RankingEntryEntity ToEntity(RankingSeed seed)
    {
        return new RankingEntryEntity
        {
            Id = seed.Id,
            RankingType = seed.RankingType,
            Position = seed.Position,
            DisplayName = seed.DisplayName,
            CountryCode = seed.CountryCode,
            Points = seed.Points,
            CorrectWinners = seed.CorrectWinners,
            ExactGoalPredictions = seed.ExactGoalPredictions,
            AiProjectedPoints = seed.AiProjectedPoints,
            IsCurrentUser = seed.IsCurrentUser,
            IsAi = seed.IsAi
        };
    }

    private static IReadOnlyList<AiInsight> BuildFallbackInsights() =>
    [
        new("Brasil em alta", "A IA aumentou a chance de titulo de 18.7% para 21.4%.", 2.7m, false),
        new("Golos por jogo", "A media prevista sobe nas fases a eliminar.", 0.23m, false),
        new("Prolongamentos", "Probabilidade acima de 28% nos jogos equilibrados.", 4.3m, true),
        new("Disputas de penaltis", "Cenario mais provavel em quartas e semifinal.", 3.1m, true)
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

    private static readonly IReadOnlyList<CountrySeed> CountrySeeds =
    [
        new("PT", "Portugal", 20140, 684300, 60.8m),
        new("BR", "Brasil", 42810, 915600, 63.4m),
        new("MX", "Mexico", 37200, 631200, 59.1m),
        new("US", "Estados Unidos", 58400, 598700, 57.5m),
        new("CA", "Canada", 18900, 421100, 54.2m),
        new("AR", "Argentina", 0, 0, 0m),
        new("FR", "Franca", 0, 0, 0m),
        new("AI", "FanCup26 IA", 0, 0, 0m)
    ];

    private static readonly IReadOnlyList<TeamSeed> TeamSeeds =
    [
        new(Guid.Parse("7E4C63B0-7FF7-4D21-BB73-A6D0C3D1163F"), "BRA", "Brasil", "BR", "#a6d63a"),
        new(Guid.Parse("D8B44F46-8235-4BE5-97E8-C094900BC15C"), "POR", "Portugal", "PT", "#d8a43a"),
        new(Guid.Parse("61C662E5-E15F-43FA-993E-5609E7F778B2"), "MEX", "Mexico", "MX", "#26b58a"),
        new(Guid.Parse("8C8D70D4-EC5E-438F-9997-C4E852E1E742"), "CAN", "Canada", "CA", "#d84d4d"),
        new(Guid.Parse("37A22CB3-99BC-48E4-8A73-6F95FC586996"), "USA", "Estados Unidos", "US", "#3a8bd8"),
        new(Guid.Parse("608CD5B7-0066-421E-AC12-FF69F6C2E21B"), "FRA", "Franca", "FR", "#78a9ff"),
        new(Guid.Parse("E1153168-076E-4A26-B972-A2D109B682A6"), "ARG", "Argentina", "AR", "#6fd2ff"),
        new(Guid.Parse("485FA65F-9260-426B-8143-03033FFAAE33"), "JPN", "Japao", "JP", "#f4f4f4")
    ];

    private static readonly IReadOnlyList<HostCitySeed> HostCitySeeds =
    [
        new(Guid.Parse("31D389F3-42B4-444A-A077-A59952CA0C1F"), "MIA", "Miami", "US", "Hard Rock Stadium", "UTC-04", "miami"),
        new(Guid.Parse("CF3C6A02-A4EF-4AD4-BB89-07162B2CC701"), "TOR", "Toronto", "CA", "BMO Field", "UTC-04", "toronto"),
        new(Guid.Parse("0B05C85A-A6AE-4E83-86C8-B525A20C61A1"), "MEX", "Mexico City", "MX", "Estadio Azteca", "UTC-06", "mexico-city"),
        new(Guid.Parse("AEF5BCFD-654C-4F82-91F1-3786E46CC10B"), "DAL", "Dallas", "US", "AT&T Stadium", "UTC-05", "dallas"),
        new(Guid.Parse("221B732A-9706-4696-9184-89FD157F2181"), "NYNJ", "New York/New Jersey", "US", "MetLife Stadium", "UTC-04", "new-york")
    ];

    private static readonly IReadOnlyList<MatchSeed> MatchSeeds =
    [
        new(
            Guid.Parse("5CDE8DF2-5829-4E2D-9B47-473958DE99E1"),
            "J01",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 11, 20, 0, 0, TimeSpan.Zero),
            "MEX",
            "CAN",
            "MEX",
            43.2m,
            28.1m,
            28.7m,
            2.12m,
            PredictionWinner.TeamA,
            47.8m,
            2.35m,
            7.5m,
            3.1m,
            "Altitude e posse favorecem o Mexico",
            false),
        new(
            Guid.Parse("A8BD8D8F-96C9-4A4B-8B4D-3F34CE385284"),
            "J18",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 16, 22, 0, 0, TimeSpan.Zero),
            "BRA",
            "POR",
            "MIA",
            39.4m,
            26.3m,
            34.3m,
            2.45m,
            PredictionWinner.TeamA,
            41.9m,
            2.62m,
            12.4m,
            6.8m,
            "Transicoes ofensivas em alta",
            false),
        new(
            Guid.Parse("3B292B10-054F-4853-9E82-03A82201CB21"),
            "J27",
            "Fase de grupos",
            new DateTimeOffset(2026, 6, 20, 1, 0, 0, TimeSpan.Zero),
            "USA",
            "JPN",
            "DAL",
            46.5m,
            24.8m,
            28.7m,
            2.31m,
            PredictionWinner.TeamA,
            50.1m,
            2.44m,
            9.2m,
            4.5m,
            "Ritmo alto e pressao em casa",
            false),
        new(
            Guid.Parse("5A69D2C9-0BD9-4625-8CEB-F5043FCA7CB0"),
            "O08",
            "Oitavos de final",
            new DateTimeOffset(2026, 6, 29, 23, 0, 0, TimeSpan.Zero),
            "FRA",
            "ARG",
            "TOR",
            33.8m,
            29.4m,
            36.8m,
            2.18m,
            PredictionWinner.TeamB,
            38.7m,
            2.21m,
            31.6m,
            18.9m,
            "Jogo equilibrado com risco de prolongamento",
            false),
        new(
            Guid.Parse("60C49D73-7BD0-4B36-820E-25CB50E22FD5"),
            "FIN",
            "Final",
            new DateTimeOffset(2026, 7, 19, 19, 0, 0, TimeSpan.Zero),
            "BRA",
            "ARG",
            "NYNJ",
            35.1m,
            30.6m,
            34.3m,
            2.05m,
            PredictionWinner.TeamA,
            37.4m,
            2.18m,
            28.6m,
            21.4m,
            "Final com margem curta e penaltis provaveis",
            true)
    ];

    private static readonly IReadOnlyList<RankingSeed> HumanRankingSeeds =
    [
        new(Guid.Parse("C2C5B846-F840-4A43-9C16-7F426280043F"), "human", 1, "Campeao", "BR", 12540, 32, 11, 13100, false, false),
        new(Guid.Parse("9FDB88F7-A638-4B18-ACD0-01BA07A9093D"), "human", 2, "GlobalFan", "PT", 11230, 30, 9, 11920, false, false),
        new(Guid.Parse("D75CE5ED-1339-40E7-84F8-D30F2FD7776B"), "human", 3, "Preditor26", "MX", 10890, 29, 8, 11600, false, false),
        new(Guid.Parse("3F57749F-D649-440C-AB3E-4C81B50B1C4B"), "human", 4, "Fanatico", "CA", 9780, 26, 7, 10410, false, false),
        new(Guid.Parse("B614CF02-82DF-4B61-A8D4-238EDB3EC984"), "human", 5, "TopPlayer", "US", 9120, 24, 6, 9900, false, false),
        new(Guid.Parse("2B2B456C-BD58-466D-8D6F-F6C616254521"), "human", 56, "Voce", "PT", 6250, 18, 4, 7710, true, false)
    ];

    private static readonly IReadOnlyList<RankingSeed> AiRankingSeeds =
    [
        new(Guid.Parse("7A4AE50A-5C38-4F3B-A64B-25293045873D"), "ai", 1, "IA Master", "AI", 13460, 35, 13, 13460, false, true),
        new(Guid.Parse("081982BC-16FA-43A9-9290-444FD092981B"), "ai", 2, "AlgoritmoFC", "AI", 12310, 33, 12, 12310, false, true),
        new(Guid.Parse("8F4CB8C8-416D-4C17-A0B5-8A0EB53C16AD"), "ai", 3, "DataWinner", "AI", 11070, 30, 10, 11070, false, true),
        new(Guid.Parse("9EC99395-A2B2-434D-B2DE-84451138F7F1"), "ai", 4, "NeuralFan", "AI", 9980, 27, 8, 9980, false, true),
        new(Guid.Parse("7571373B-BFBB-421F-8F2D-27A511AD3C73"), "ai", 5, "IA Champion", "AI", 9220, 25, 7, 9220, false, true),
        new(Guid.Parse("70F227DD-5E53-4394-8237-A59225A3F786"), "ai", 56, "Voce", "PT", 6250, 18, 4, 7710, true, false)
    ];

    private sealed record CountrySeed(
        string Code,
        string Name,
        int Players,
        int Points,
        decimal Accuracy);

    private sealed record TeamSeed(
        Guid Id,
        string Code,
        string Name,
        string CountryCode,
        string Color);

    private sealed record HostCitySeed(
        Guid Id,
        string Code,
        string Name,
        string CountryCode,
        string Venue,
        string TimeZone,
        string ImageKey);

    private sealed record MatchSeed(
        Guid Id,
        string Code,
        string Stage,
        DateTimeOffset KickoffUtc,
        string TeamACode,
        string TeamBCode,
        string HostCityCode,
        decimal HumanTeamAChance,
        decimal HumanDrawChance,
        decimal HumanTeamBChance,
        decimal HumanExpectedGoals,
        PredictionWinner AiPick,
        decimal AiWinnerChance,
        decimal AiExpectedGoals,
        decimal AiExtraTimeChance,
        decimal AiPenaltiesChance,
        string AiSignal,
        bool IsLive);

    private sealed record RankingSeed(
        Guid Id,
        string RankingType,
        int Position,
        string DisplayName,
        string CountryCode,
        int Points,
        int CorrectWinners,
        int ExactGoalPredictions,
        int AiProjectedPoints,
        bool IsCurrentUser,
        bool IsAi);
}
