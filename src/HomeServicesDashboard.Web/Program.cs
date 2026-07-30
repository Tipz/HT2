using System.Globalization;
using HomeServicesDashboard.Application;
using HomeServicesDashboard.Infrastructure;
using HomeServicesDashboard.Infrastructure.Persistence;
using HomeServicesDashboard.Web.Components;
using HomeServicesDashboard.Web.Configuration;
using Microsoft.Data.Sqlite;
using MudBlazor.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture));

builder.Services.AddOptions<DatabaseOptions>()
    .BindConfiguration(DatabaseOptions.SectionName)
    .Validate(options => !string.IsNullOrWhiteSpace(options.ConnectionString), "Database connection string is required.")
    .ValidateOnStart();

DatabaseOptions databaseOptions = builder.Configuration
    .GetRequiredSection(DatabaseOptions.SectionName)
    .Get<DatabaseOptions>()
    ?? throw new InvalidOperationException("Database configuration is required.");

string connectionString = ResolveConnectionString(
    databaseOptions.ConnectionString,
    builder.Environment.ContentRootPath);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddMudServices();
builder.Services.AddHealthChecks();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapHealthChecks("/health");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    DatabaseInitializer initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync(
        databaseOptions.ApplyMigrationsAtStartup,
        databaseOptions.SeedDemoData,
        app.Environment.IsDevelopment(),
        app.Lifetime.ApplicationStopping);
}

await app.RunAsync();

static string ResolveConnectionString(string connectionString, string contentRootPath)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

    var builder = new SqliteConnectionStringBuilder(connectionString);
    if (string.IsNullOrWhiteSpace(builder.DataSource) || builder.DataSource == ":memory:")
    {
        return connectionString;
    }

    string dataSource = Path.IsPathRooted(builder.DataSource)
        ? builder.DataSource
        : Path.GetFullPath(builder.DataSource, contentRootPath);
    string? directory = Path.GetDirectoryName(dataSource);
    if (!string.IsNullOrEmpty(directory))
    {
        Directory.CreateDirectory(directory);
    }

    builder.DataSource = dataSource;
    return builder.ConnectionString;
}
