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
        Assert.Contains("1 сервис", component.Markup, StringComparison.Ordinal);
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

    [Fact]
    public async Task ServicesAreGroupedAndDeterministicallyOrdered()
    {
        Category utilities = Category.Create("Utilities", 20);
        Category media = Category.Create("Media", 10);
        await using var context = CreateContext(
            [utilities, media],
            HomeService.Create("Zeta", null, "https://zeta.example.com", media.Id, null, 5, DateTimeOffset.UtcNow),
            HomeService.Create("Alpha", null, "https://alpha.example.com", media.Id, null, 5, DateTimeOffset.UtcNow),
            HomeService.Create("Router", null, "https://router.example.com", utilities.Id, null, 0, DateTimeOffset.UtcNow),
            HomeService.Create("Notes", null, "https://notes.example.com", null, null, 0, DateTimeOffset.UtcNow));

        var component = context.Render<Home>();
        component.WaitForAssertion(() => Assert.Equal(3, component.FindAll(".category-section").Count));

        var sections = component.FindAll(".category-section");
        Assert.Equal("Media", sections[0].GetAttribute("data-category"));
        Assert.Equal("Utilities", sections[1].GetAttribute("data-category"));
        Assert.Equal("Без категории", sections[2].GetAttribute("data-category"));
        Assert.Equal(["Alpha", "Zeta"], sections[0].QuerySelectorAll(".service-name").Select(element => element.TextContent));
    }

    [Fact]
    public async Task SearchHidesSectionsWithoutMatchingCards()
    {
        Category media = Category.Create("Media", 0);
        Category utilities = Category.Create("Utilities", 1);
        await using var context = CreateContext(
            [media, utilities],
            HomeService.Create("Plex", "Фильмы", "https://plex.example.com", media.Id, null, 0, DateTimeOffset.UtcNow),
            HomeService.Create("Router", "Сеть", "https://router.example.com", utilities.Id, null, 0, DateTimeOffset.UtcNow));

        var component = context.Render<Home>();
        component.WaitForAssertion(() => Assert.Equal(2, component.FindAll(".category-section").Count));

        component.Find("input[type=search]").Input("Фильмы");

        Assert.Single(component.FindAll(".category-section"));
        Assert.Equal("Media", component.Find(".category-section").GetAttribute("data-category"));
    }

    private static BunitContext CreateContext(params HomeService[] services)
        => CreateContext([], services);

    private static BunitContext CreateContext(IReadOnlyList<Category> categories, params HomeService[] services)
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        context.Services.AddLogging();
        context.Services.AddApplication();
        context.Services.AddSingleton<IHomeServiceStore>(new ReadOnlyHomeServiceStore(services));
        context.Services.AddSingleton<ICategoryStore>(new ReadOnlyCategoryStore(categories));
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

    private sealed class ReadOnlyCategoryStore(IReadOnlyList<Category> categories) : ICategoryStore
    {
        public Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken) => Task.FromResult(categories);
        public Task<Category?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(categories.FirstOrDefault(category => category.Id == id));
        public Task<bool> NameExistsAsync(string normalizedName, Guid? excludingId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);
        public void Add(Category category) { }
        public void Update(Category category) { }
        public void Remove(Category category) { }
        public Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(PersistenceResult.Saved);
    }
}
