namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class TeamEntity
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;
}
