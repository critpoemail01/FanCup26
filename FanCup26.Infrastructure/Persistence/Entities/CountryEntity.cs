namespace FanCup26.Infrastructure.Persistence.Entities;

public sealed class CountryEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int PlayerCount { get; set; }

    public int Points { get; set; }

    public decimal Accuracy { get; set; }
}
