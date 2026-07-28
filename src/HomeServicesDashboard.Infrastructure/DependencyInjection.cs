using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeServicesDashboard.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddPooledDbContextFactory<DashboardDbContext>(options =>
            options.UseSqlite(connectionString));
        services.AddTransient<IHomeServiceStore, EfHomeServiceStore>();
        services.AddTransient<ICategoryStore, EfCategoryStore>();
        services.AddTransient<DatabaseInitializer>();
        return services;
    }
}
