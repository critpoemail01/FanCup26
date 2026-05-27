namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class WorldCupMatchEntity
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Stage { get; set; } = string.Empty;

    public DateTimeOffset KickoffUtc { get; set; }

    public Guid TeamAId { get; set; }

    public TeamEntity TeamA { get; set; } = null!;

    public Guid TeamBId { get; set; }

    public TeamEntity TeamB { get; set; } = null!;

    public Guid HostCityId { get; set; }

    public HostCityEntity HostCity { get; set; } = null!;

    public decimal HumanTeamAChance { get; set; }

    public decimal HumanDrawChance { get; set; }

    public decimal HumanTeamBChance { get; set; }

    public decimal HumanExpectedGoals { get; set; }

    public bool IsLive { get; set; }

    public AiMatchProjectionEntity? AiProjection { get; set; }

    public ICollection<UserPredictionEntity> UserPredictions { get; set; } = [];
}
