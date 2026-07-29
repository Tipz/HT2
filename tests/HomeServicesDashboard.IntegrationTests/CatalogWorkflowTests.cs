using HomeServicesDashboard.Application;
using HomeServicesDashboard.Application.Common;
using HomeServicesDashboard.Application.Features.Categories.ManageCategories;
using HomeServicesDashboard.Application.Features.Services;
using HomeServicesDashboard.Application.Features.Services.CreateService;
using HomeServicesDashboard.Application.Features.Services.DeleteService;
using HomeServicesDashboard.Application.Features.Services.GetServices;
using HomeServicesDashboard.Application.Features.Services.ToggleServiceActivity;
using HomeServicesDashboard.Application.Features.Services.UpdateService;
using HomeServicesDashboard.Domain.Services;
using HomeServicesDashboard.Infrastructure;
using HomeServicesDashboard.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeServicesDashboard.IntegrationTests;

public sealed class CatalogWorkflowTests
{
    [Fact]
    public async Task CreateAndListSortsDeterministicallyAndExcludesInactiveServices()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateServiceHandler create = environment.Services.GetRequiredService<CreateServiceHandler>();
        ToggleServiceActivityHandler toggle = environment.Services.GetRequiredService<ToggleServiceActivityHandler>();
        GetServicesHandler get = environment.Services.GetRequiredService<GetServicesHandler>();

        var second = await create.HandleAsync(
            new CreateServiceCommand("Beta", null, "https://beta.example.com", null, null, 5),
            CancellationToken.None);
        var first = await create.HandleAsync(
            new CreateServiceCommand("Alpha", null, "https://alpha.example.com", null, null, 5),
            CancellationToken.None);
        var disabled = await create.HandleAsync(
            new CreateServiceCommand("Disabled", null, "https://disabled.example.com", null, null, 0),
            CancellationToken.None);

        Assert.True(second.IsSuccess);
        Assert.True(first.IsSuccess);
        Assert.True(disabled.IsSuccess);

        await toggle.HandleAsync(
            new ToggleServiceActivityCommand(disabled.Value!.Id, false),
            CancellationToken.None);

        var active = await get.HandleAsync(new GetServicesQuery(), CancellationToken.None);

        Assert.Equal(["Alpha", "Beta"], active.Select(service => service.Name));
    }

    [Fact]
    public async Task CreateReturnsConflictForDuplicateNameIgnoringCase()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateServiceHandler create = environment.Services.GetRequiredService<CreateServiceHandler>();

        var original = await create.HandleAsync(
            new CreateServiceCommand("Media", null, "https://media.example.com", null, null),
            CancellationToken.None);
        var duplicate = await create.HandleAsync(
            new CreateServiceCommand(" media ", null, "https://other.example.com", null, null),
            CancellationToken.None);

        Assert.True(original.IsSuccess);
        Assert.Equal(UseCaseStatus.Conflict, duplicate.Status);
    }

    [Fact]
    public async Task DeleteCategoryReturnsConflictWhenCategoryIsInUse()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateCategoryHandler createCategory = environment.Services.GetRequiredService<CreateCategoryHandler>();
        DeleteCategoryHandler deleteCategory = environment.Services.GetRequiredService<DeleteCategoryHandler>();
        CreateServiceHandler createService = environment.Services.GetRequiredService<CreateServiceHandler>();

        var category = await createCategory.HandleAsync(
            new CreateCategoryCommand("Media"),
            CancellationToken.None);
        Assert.True(category.IsSuccess);

        var service = await createService.HandleAsync(
            new CreateServiceCommand(
                "Photos",
                null,
                "https://photos.example.com",
                category.Value!.Id,
                null),
            CancellationToken.None);
        Assert.True(service.IsSuccess);

        var deletion = await deleteCategory.HandleAsync(
            new DeleteCategoryCommand(category.Value.Id),
            CancellationToken.None);

        Assert.Equal(UseCaseStatus.Conflict, deletion.Status);
    }

    [Fact]
    public async Task DeleteServiceRemovesService()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateServiceHandler create = environment.Services.GetRequiredService<CreateServiceHandler>();
        DeleteServiceHandler delete = environment.Services.GetRequiredService<DeleteServiceHandler>();
        GetServicesHandler get = environment.Services.GetRequiredService<GetServicesHandler>();

        var created = await create.HandleAsync(
            new CreateServiceCommand("Temporary", null, "https://temporary.example.com", null, null),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var deleted = await delete.HandleAsync(
            new DeleteServiceCommand(created.Value!.Id),
            CancellationToken.None);
        var remaining = await get.HandleAsync(
            new GetServicesQuery(IncludeInactive: true),
            CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.Empty(remaining);
    }

    [Fact]
    public async Task UpdateServicePersistsChangedValues()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateServiceHandler create = environment.Services.GetRequiredService<CreateServiceHandler>();
        UpdateServiceHandler update = environment.Services.GetRequiredService<UpdateServiceHandler>();
        GetServicesHandler get = environment.Services.GetRequiredService<GetServicesHandler>();

        var created = await create.HandleAsync(
            new CreateServiceCommand("Old name", null, "https://old.example.com", null, null),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var updated = await update.HandleAsync(
            new UpdateServiceCommand(
                created.Value!.Id,
                "New name",
                "Updated description",
                "https://new.example.com",
                null,
                "Icons.Material.Filled.Home",
                4,
                ServiceAccent.Amber),
            CancellationToken.None);
        var services = await get.HandleAsync(
            new GetServicesQuery(IncludeInactive: true),
            CancellationToken.None);

        Assert.True(updated.IsSuccess);
        ServiceDto service = Assert.Single(services);
        Assert.Equal("New name", service.Name);
        Assert.Equal("https://new.example.com/", service.Url);
        Assert.Equal(4, service.SortOrder);
        Assert.Equal(ServiceAccent.Amber, service.Accent);
    }

    [Fact]
    public async Task ListFiltersServicesByCategory()
    {
        await using TestEnvironment environment = await TestEnvironment.CreateAsync();
        CreateCategoryHandler createCategory = environment.Services.GetRequiredService<CreateCategoryHandler>();
        CreateServiceHandler createService = environment.Services.GetRequiredService<CreateServiceHandler>();
        GetServicesHandler get = environment.Services.GetRequiredService<GetServicesHandler>();

        var media = await createCategory.HandleAsync(
            new CreateCategoryCommand("Media"),
            CancellationToken.None);
        var tools = await createCategory.HandleAsync(
            new CreateCategoryCommand("Tools"),
            CancellationToken.None);
        Assert.True(media.IsSuccess);
        Assert.True(tools.IsSuccess);

        await createService.HandleAsync(
            new CreateServiceCommand("Photos", null, "https://photos.example.com", media.Value!.Id, null),
            CancellationToken.None);
        await createService.HandleAsync(
            new CreateServiceCommand("Monitor", null, "https://monitor.example.com", tools.Value!.Id, null),
            CancellationToken.None);

        var filtered = await get.HandleAsync(
            new GetServicesQuery(CategoryId: media.Value.Id),
            CancellationToken.None);

        ServiceDto service = Assert.Single(filtered);
        Assert.Equal("Photos", service.Name);
    }

    private sealed class TestEnvironment : IAsyncDisposable
    {
        private readonly string directoryPath;
        private readonly ServiceProvider serviceProvider;
        private readonly AsyncServiceScope serviceScope;

        private TestEnvironment(
            string directoryPath,
            ServiceProvider serviceProvider,
            AsyncServiceScope serviceScope)
        {
            this.directoryPath = directoryPath;
            this.serviceProvider = serviceProvider;
            this.serviceScope = serviceScope;
        }

        public IServiceProvider Services => serviceScope.ServiceProvider;

        public static async Task<TestEnvironment> CreateAsync()
        {
            string directoryPath = Path.Combine(
                Path.GetTempPath(),
                "HomeServicesDashboard.IntegrationTests",
                Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directoryPath);
            string databasePath = Path.Combine(directoryPath, "test.db");

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddApplication();
            services.AddInfrastructure($"Data Source={databasePath}");
            ServiceProvider provider = services.BuildServiceProvider(validateScopes: true);
            AsyncServiceScope scope = provider.CreateAsyncScope();

            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<DashboardDbContext>>();
            await using DashboardDbContext context = await factory.CreateDbContextAsync(CancellationToken.None);
            await context.Database.MigrateAsync(CancellationToken.None);

            return new TestEnvironment(directoryPath, provider, scope);
        }

        public async ValueTask DisposeAsync()
        {
            await serviceScope.DisposeAsync();
            await serviceProvider.DisposeAsync();
            SqliteConnection.ClearAllPools();
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, recursive: true);
            }
        }
    }
}
