using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FanCup26.Infrastructure.Persistence;

public sealed class FanCup26DbContextFactory : IDesignTimeDbContextFactory<FanCup26DbContext>
{
    public FanCup26DbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("FANCUP26_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set FANCUP26_CONNECTION_STRING before running EF migrations.");
        }

        var options = new DbContextOptionsBuilder<FanCup26DbContext>()
            .UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(FanCup26DbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(5);
            })
            .Options;

        return new FanCup26DbContext(options);
    }
}
