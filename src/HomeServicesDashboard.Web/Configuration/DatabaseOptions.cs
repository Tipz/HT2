namespace HomeServicesDashboard.Web.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public string ConnectionString { get; init; } = string.Empty;

    public bool ApplyMigrationsAtStartup { get; init; }

    public bool SeedDemoData { get; init; }
}
