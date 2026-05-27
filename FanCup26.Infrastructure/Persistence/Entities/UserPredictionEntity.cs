using FanCup26.Domain;

namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class UserPredictionEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public FanCupUserEntity User { get; set; } = null!;

    public Guid MatchId { get; set; }

    public WorldCupMatchEntity Match { get; set; } = null!;

    public PredictionWinner Winner { get; set; }

    public int Goals { get; set; }

    public bool ExtraTime { get; set; }

    public bool Penalties { get; set; }

    public DateTimeOffset SubmittedAt { get; set; }
}
