using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Infrastructure.Persistence;

public sealed class DatabaseInitializer(
    IDbContextFactory<DashboardDbContext> contextFactory,
    ILogger<DatabaseInitializer> logger)
{
    private static readonly Guid InfrastructureCategoryId = new("f2a17acd-27e1-453f-a4b0-09bbb83fc8ab");
    private static readonly Guid KnowledgeCategoryId = new("61c0f9af-511f-43e8-a936-34d184b8f770");
    private static readonly Guid RouterServiceId = new("4e52b2dd-ddab-4e46-86dc-e9ccb7113d5e");
    private static readonly Guid DocumentationServiceId = new("bf844472-6cb6-47bf-87f2-8f4ad03df38b");

    public async Task InitializeAsync(
        bool applyMigrations,
        bool seedDemoData,
        bool isDevelopment,
        CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);

        if (applyMigrations)
        {
            await context.Database.MigrateAsync(cancellationToken);
            DatabaseInitializerLog.MigrationsApplied(logger);
        }

        if (!seedDemoData)
        {
            return;
        }

        if (!isDevelopment)
        {
            throw new InvalidOperationException("Demo data can only be seeded in Development.");
        }

        if (await context.HomeServices.AnyAsync(cancellationToken) ||
            await context.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        Category infrastructure = Category.Create(InfrastructureCategoryId, "Infrastructure", 0);
        Category knowledge = Category.Create(KnowledgeCategoryId, "Knowledge", 10);
        DateTimeOffset now = DateTimeOffset.UtcNow;

        context.Categories.AddRange(infrastructure, knowledge);
        context.HomeServices.AddRange(
            HomeService.Create(
                RouterServiceId,
                "Router documentation",
                "Example infrastructure link for local UI development.",
                "https://example.com/",
                InfrastructureCategoryId,
                "Icons.Material.Filled.Router",
                true,
                0,
                now),
            HomeService.Create(
                DocumentationServiceId,
                "Wikipedia",
                "Public knowledge service used as safe demo data.",
                "https://www.wikipedia.org/",
                KnowledgeCategoryId,
                "Icons.Material.Filled.MenuBook",
                true,
                10,
                now));

        await context.SaveChangesAsync(cancellationToken);
        DatabaseInitializerLog.DemoDataSeeded(logger);
    }
}

internal static partial class DatabaseInitializerLog
{
    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Database migrations applied")]
    public static partial void MigrationsApplied(ILogger logger);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = "Development demo data seeded")]
    public static partial void DemoDataSeeded(ILogger logger);
}
