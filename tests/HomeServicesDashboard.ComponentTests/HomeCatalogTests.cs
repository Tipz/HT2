using Bunit;
using HomeServicesDashboard.Application;
using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Services;
using HomeServicesDashboard.Web.Components.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace HomeServicesDashboard.ComponentTests;

public sealed class HomeCatalogTests
{
    [Fact]
    public async Task SearchFiltersLoadedServicesWithoutAnotherStoreRequest()
    {
        await using var context = CreateContext(
            HomeService.Create("Plex", "Фильмы", "https://plex.example.com", null, null, 0, DateTimeOffset.UtcNow),
            HomeService.Create("Router", "Сеть", "https://router.example.com", null, null, 1, DateTimeOffset.UtcNow));

        var component = context.Render<Home>();
        component.WaitForAssertion(() => Assert.Equal(2, component.FindAll(".service-card:not(.skeleton)").Count));

        component.Find("input[type=search]").Input("Plex");

        Assert.Contains("Plex", component.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Router", component.Markup, StringComparison.Ordinal);
        Assert.Contains("1 карточка", component.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SearchMatchesServiceUrl()
    {
        await using var context = CreateContext(
            HomeService.Create("Media", null, "https://plex.example.com", null, null, 0, DateTimeOffset.UtcNow),
            HomeService.Create("Router", null, "https://router.example.com", null, null, 1, DateTimeOffset.UtcNow));

        var component = context.Render<Home>();
        component.WaitForAssertion(() => Assert.Equal(2, component.FindAll(".service-card:not(.skeleton)").Count));

        component.Find("input[type=search]").Input("plex.example.com");

        Assert.Contains("Media", component.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Router", component.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task InactiveFilterIsAvailableOnlyInManagementModeAndShowsDisabledServices()
    {
        HomeService active = HomeService.Create(
            "Plex", null, "https://plex.example.com", null, null, 0, DateTimeOffset.UtcNow);
        HomeService inactive = HomeService.Create(
            "Archive", null, "https://archive.example.com", null, null, 1, DateTimeOffset.UtcNow);
        inactive.SetActivity(false, DateTimeOffset.UtcNow.AddMinutes(1));
        await using var context = CreateContext(active, inactive);

        var component = context.Render<Home>();
        component.WaitForAssertion(() => Assert.Contains("Plex", component.Markup, StringComparison.Ordinal));
        Assert.DoesNotContain("Отключённые", component.Find(".category-filters").TextContent, StringComparison.Ordinal);

        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/?manage=true");
        component.WaitForAssertion(() =>
            Assert.Contains("Отключённые", component.Find(".category-filters").TextContent, StringComparison.Ordinal));

        component.FindAll(".category-filters button").Single(button => button.TextContent.Contains("Отключённые", StringComparison.Ordinal)).Click();

        Assert.Contains("Archive", component.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Plex", component.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task EmptyCatalogOffersToAddFirstService()
    {
        await using var context = CreateContext();

        var component = context.Render<Home>();

        component.WaitForAssertion(() => Assert.Contains("Каталог пока пуст", component.Markup, StringComparison.Ordinal));
        Assert.Contains("Добавить первый сервис", component.Find(".catalog-empty button").TextContent, StringComparison.Ordinal);
    }

    private static BunitContext CreateContext(params HomeService[] services)
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        context.Services.AddLogging();
        context.Services.AddApplication();
        context.Services.AddSingleton<IHomeServiceStore>(new ReadOnlyHomeServiceStore(services));
        context.Services.AddSingleton<ICategoryStore>(new ReadOnlyCategoryStore());
        return context;
    }

    private sealed class ReadOnlyHomeServiceStore(IReadOnlyList<HomeService> services) : IHomeServiceStore
    {
        public Task<IReadOnlyList<HomeService>> ListAsync(bool includeInactive, Guid? categoryId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<HomeService>>(services
                .Where(service => includeInactive || service.IsActive)
                .Where(service => categoryId is null || service.CategoryId == categoryId)
                .ToArray());

        public Task<HomeService?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(services.FirstOrDefault(service => service.Id == id));

        public Task<bool> NameExistsAsync(string normalizedName, Guid? excludingId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> UrlExistsAsync(string normalizedUrl, Guid? excludingId, CancellationToken cancellationToken) => Task.FromResult(false);
        public void Add(HomeService service) { }
        public void Update(HomeService service) { }
        public void Remove(HomeService service) { }
        public Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(PersistenceResult.Saved);
    }

    private sealed class ReadOnlyCategoryStore : ICategoryStore
    {
        public Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Category>>([]);
        public Task<Category?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Category?>(null);
        public Task<bool> NameExistsAsync(string normalizedName, Guid? excludingId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);
        public void Add(Category category) { }
        public void Update(Category category) { }
        public void Remove(Category category) { }
        public Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(PersistenceResult.Saved);
    }
}
