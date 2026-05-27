namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class SponsorPrizeRuleEntity
{
    public Guid Id { get; set; }

    public Guid SponsorPrizeId { get; set; }

    public SponsorPrizeEntity SponsorPrize { get; set; } = null!;

    public int SortOrder { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
