using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FanCup26.Application.Contracts;
using FanCup26.Application.Services;
using FanCup26.Infrastructure.Services;

namespace FanCup26.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFanCup26Persistence(
        this IServiceCollection services,
        string? connectionString)
    {
        services.AddScoped<ICurrentFanCupUserContext, CurrentFanCupUserContext>();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddScoped<IFanCupDataService, InMemoryFanCupDataService>();
            services.AddScoped<IUserAccountService, InMemoryUserAccountService>();
            return services;
        }

        services.AddDbContext<FanCup26DbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(FanCup26DbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(5);
            });
        });
        services.AddScoped<IFanCupDataService, EfFanCupDataService>();
        services.AddScoped<IUserAccountService, EfUserAccountService>();

        return services;
    }
}
