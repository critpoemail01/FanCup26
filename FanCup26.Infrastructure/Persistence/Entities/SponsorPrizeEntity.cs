namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class SponsorPrizeEntity
{
    public Guid Id { get; set; }

    public string SponsorName { get; set; } = string.Empty;

    public string PrizeName { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public ICollection<SponsorPrizeRuleEntity> Rules { get; set; } = [];
}
