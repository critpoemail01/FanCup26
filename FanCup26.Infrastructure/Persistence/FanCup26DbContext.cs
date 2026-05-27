using FanCup26.Domain;
using FanCup26.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FanCup26.Infrastructure.Persistence;

public sealed class FanCup26DbContext : DbContext
{
    public FanCup26DbContext(DbContextOptions<FanCup26DbContext> options)
        : base(options)
    {
    }

    public DbSet<FanCupUserEntity> Users => Set<FanCupUserEntity>();

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();

    public DbSet<HostCityEntity> HostCities => Set<HostCityEntity>();

    public DbSet<TeamEntity> Teams => Set<TeamEntity>();

    public DbSet<WorldCupMatchEntity> Matches => Set<WorldCupMatchEntity>();

    public DbSet<AiMatchProjectionEntity> AiMatchProjections => Set<AiMatchProjectionEntity>();

    public DbSet<UserPredictionEntity> UserPredictions => Set<UserPredictionEntity>();

    public DbSet<RankingEntryEntity> RankingEntries => Set<RankingEntryEntity>();

    public DbSet<AiInsightEntity> AiInsights => Set<AiInsightEntity>();

    public DbSet<SponsorPrizeEntity> SponsorPrizes => Set<SponsorPrizeEntity>();

    public DbSet<SponsorPrizeRuleEntity> SponsorPrizeRules => Set<SponsorPrizeRuleEntity>();

    public DbSet<PremiumEntitlementEntity> PremiumEntitlements => Set<PremiumEntitlementEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
        ConfigureCountries(modelBuilder);
        ConfigureHostCities(modelBuilder);
        ConfigureTeams(modelBuilder);
        ConfigureMatches(modelBuilder);
        ConfigureAiMatchProjections(modelBuilder);
        ConfigureUserPredictions(modelBuilder);
        ConfigureRankingEntries(modelBuilder);
        ConfigureAiInsights(modelBuilder);
        ConfigureSponsorPrize(modelBuilder);
        ConfigurePremiumEntitlements(modelBuilder);
        SeedReferenceData(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FanCupUserEntity>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.DisplayName).HasMaxLength(80).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(256);
            entity.Property(user => user.NormalizedEmail).HasMaxLength(256);
            entity.Property(user => user.PasswordHash).HasMaxLength(512);
            entity.Property(user => user.CountryCode).HasMaxLength(3).IsRequired();
            entity.Property(user => user.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasIndex(user => user.DisplayName);
            entity.HasIndex(user => user.NormalizedEmail)
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL");
            entity.HasIndex(user => user.CountryCode);
        });
    }

    private static void ConfigureCountries(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CountryEntity>(entity =>
        {
            entity.ToTable("Countries");
            entity.HasKey(country => country.Code);
            entity.Property(country => country.Code).HasMaxLength(3).IsRequired();
            entity.Property(country => country.Name).HasMaxLength(80).IsRequired();
            entity.Property(country => country.Accuracy).HasPrecision(5, 2);
        });
    }

    private static void ConfigureHostCities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HostCityEntity>(entity =>
        {
            entity.ToTable("HostCities");
            entity.HasKey(city => city.Id);
            entity.Property(city => city.Code).HasMaxLength(12).IsRequired();
            entity.Property(city => city.Name).HasMaxLength(80).IsRequired();
            entity.Property(city => city.CountryCode).HasMaxLength(3).IsRequired();
            entity.Property(city => city.Venue).HasMaxLength(120).IsRequired();
            entity.Property(city => city.TimeZone).HasMaxLength(24).IsRequired();
            entity.Property(city => city.ImageKey).HasMaxLength(40).IsRequired();
            entity.HasIndex(city => city.Code).IsUnique();
            entity.HasIndex(city => city.CountryCode);
        });
    }

    private static void ConfigureTeams(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamEntity>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(team => team.Id);
            entity.Property(team => team.Code).HasMaxLength(3).IsRequired();
            entity.Property(team => team.Name).HasMaxLength(80).IsRequired();
            entity.Property(team => team.CountryCode).HasMaxLength(3).IsRequired();
            entity.Property(team => team.Color).HasMaxLength(12).IsRequired();
            entity.HasIndex(team => team.Code).IsUnique();
            entity.HasIndex(team => team.CountryCode);
        });
    }

    private static void ConfigureMatches(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorldCupMatchEntity>(entity =>
        {
            entity.ToTable("Matches");
            entity.HasKey(match => match.Id);
            entity.Property(match => match.Code).HasMaxLength(16).IsRequired();
            entity.Property(match => match.Stage).HasMaxLength(80).IsRequired();
            entity.Property(match => match.HumanTeamAChance).HasPrecision(5, 2);
            entity.Property(match => match.HumanDrawChance).HasPrecision(5, 2);
            entity.Property(match => match.HumanTeamBChance).HasPrecision(5, 2);
            entity.Property(match => match.HumanExpectedGoals).HasPrecision(4, 2);
            entity.HasIndex(match => match.Code).IsUnique();
            entity.HasIndex(match => match.KickoffUtc);
            entity.HasOne(match => match.TeamA)
                .WithMany()
                .HasForeignKey(match => match.TeamAId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(match => match.TeamB)
                .WithMany()
                .HasForeignKey(match => match.TeamBId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(match => match.HostCity)
                .WithMany(city => city.Matches)
                .HasForeignKey(match => match.HostCityId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureAiMatchProjections(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiMatchProjectionEntity>(entity =>
        {
            entity.ToTable("AiMatchProjections");
            entity.HasKey(projection => projection.MatchId);
            entity.Property(projection => projection.Pick)
                .HasConversion<string>()
                .HasMaxLength(16)
                .IsRequired();
            entity.Property(projection => projection.WinnerChance).HasPrecision(5, 2);
            entity.Property(projection => projection.ExpectedGoals).HasPrecision(4, 2);
            entity.Property(projection => projection.ExtraTimeChance).HasPrecision(5, 2);
            entity.Property(projection => projection.PenaltiesChance).HasPrecision(5, 2);
            entity.Property(projection => projection.Signal).HasMaxLength(280).IsRequired();
            entity.Property(projection => projection.ModelName).HasMaxLength(80).IsRequired();
            entity.HasOne(projection => projection.Match)
                .WithOne(match => match.AiProjection)
                .HasForeignKey<AiMatchProjectionEntity>(projection => projection.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureUserPredictions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserPredictionEntity>(entity =>
        {
            entity.ToTable("UserPredictions");
            entity.HasKey(prediction => prediction.Id);
            entity.Property(prediction => prediction.Winner)
                .HasConversion<string>()
                .HasMaxLength(16)
                .IsRequired();
            entity.HasIndex(prediction => new { prediction.UserId, prediction.MatchId }).IsUnique();
            entity.HasIndex(prediction => prediction.SubmittedAt);
            entity.HasOne(prediction => prediction.User)
                .WithMany(user => user.Predictions)
                .HasForeignKey(prediction => prediction.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(prediction => prediction.Match)
                .WithMany(match => match.UserPredictions)
                .HasForeignKey(prediction => prediction.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureRankingEntries(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RankingEntryEntity>(entity =>
        {
            entity.ToTable("RankingEntries");
            entity.HasKey(ranking => ranking.Id);
            entity.Property(ranking => ranking.RankingType).HasMaxLength(16).IsRequired();
            entity.Property(ranking => ranking.DisplayName).HasMaxLength(80).IsRequired();
            entity.Property(ranking => ranking.CountryCode).HasMaxLength(3).IsRequired();
            entity.HasIndex(ranking => new { ranking.RankingType, ranking.Position }).IsUnique();
            entity.HasIndex(ranking => ranking.CountryCode);
        });
    }

    private static void ConfigureAiInsights(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiInsightEntity>(entity =>
        {
            entity.ToTable("AiInsights");
            entity.HasKey(insight => insight.Id);
            entity.Property(insight => insight.Title).HasMaxLength(120).IsRequired();
            entity.Property(insight => insight.Description).HasMaxLength(500).IsRequired();
            entity.Property(insight => insight.Delta).HasPrecision(5, 2);
            entity.Property(insight => insight.ModelName).HasMaxLength(80).IsRequired();
            entity.HasIndex(insight => insight.GeneratedAt);
        });
    }

    private static void ConfigureSponsorPrize(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SponsorPrizeEntity>(entity =>
        {
            entity.ToTable("SponsorPrizes");
            entity.HasKey(prize => prize.Id);
            entity.Property(prize => prize.SponsorName).HasMaxLength(80).IsRequired();
            entity.Property(prize => prize.PrizeName).HasMaxLength(120).IsRequired();
            entity.Property(prize => prize.Summary).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<SponsorPrizeRuleEntity>(entity =>
        {
            entity.ToTable("SponsorPrizeRules");
            entity.HasKey(rule => rule.Id);
            entity.Property(rule => rule.Title).HasMaxLength(120).IsRequired();
            entity.Property(rule => rule.Description).HasMaxLength(500).IsRequired();
            entity.HasIndex(rule => new { rule.SponsorPrizeId, rule.SortOrder }).IsUnique();
            entity.HasOne(rule => rule.SponsorPrize)
                .WithMany(prize => prize.Rules)
                .HasForeignKey(rule => rule.SponsorPrizeId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurePremiumEntitlements(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PremiumEntitlementEntity>(entity =>
        {
            entity.ToTable("PremiumEntitlements");
            entity.HasKey(entitlement => entitlement.Id);
            entity.Property(entitlement => entitlement.Amount).HasPrecision(10, 2);
            entity.Property(entitlement => entitlement.Currency).HasMaxLength(3).IsRequired();
            entity.Property(entitlement => entitlement.Provider).HasMaxLength(40).IsRequired();
            entity.Property(entitlement => entitlement.ExternalReference).HasMaxLength(120);
            entity.HasIndex(entitlement => new { entitlement.UserId, entitlement.IsActive });
            entity.HasOne(entitlement => entitlement.User)
                .WithMany(user => user.PremiumEntitlements)
                .HasForeignKey(entitlement => entitlement.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void SeedReferenceData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CountryEntity>().HasData(
            new CountryEntity { Code = "PT", Name = "Portugal", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "BR", Name = "Brasil", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "MX", Name = "Mexico", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "US", Name = "Estados Unidos", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "CA", Name = "Canada", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "AR", Name = "Argentina", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "FR", Name = "Franca", PlayerCount = 0, Points = 0, Accuracy = 0m },
            new CountryEntity { Code = "AI", Name = "FanCup26 IA", PlayerCount = 0, Points = 0, Accuracy = 0m });

        var sponsorPrizeId = Guid.Parse("35823D5D-56A6-4E7F-8C62-8086EA5F8948");
        modelBuilder.Entity<SponsorPrizeEntity>().HasData(new SponsorPrizeEntity
        {
            Id = sponsorPrizeId,
            SponsorName = "Advance",
            PrizeName = "Viagem a Portugal",
            Summary = "Concurso gratuito do patrocinador para a final, separado do acesso premium."
        });

        modelBuilder.Entity<SponsorPrizeRuleEntity>().HasData(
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
}
