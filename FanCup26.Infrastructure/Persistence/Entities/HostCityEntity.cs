namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class HostCityEntity
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    public string Venue { get; set; } = string.Empty;

    public string TimeZone { get; set; } = string.Empty;

    public string ImageKey { get; set; } = string.Empty;

    public ICollection<WorldCupMatchEntity> Matches { get; set; } = [];
}
