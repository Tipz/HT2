using Bunit;
using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Features.Categories.GetCategories;
using HomeServicesDashboard.Application.Features.Services.GetServices;
using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Services;
using HomeServicesDashboard.Web.Components.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MudBlazor.Services;

namespace HomeServicesDashboard.ComponentTests;

public sealed class HomeLoadingFailureTests
{
    [Fact]
    public async Task RenderShowsSafeMessageWhenLoadingFails()
    {
        await using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        context.Services.AddSingleton(new GetCategoriesHandler(new EmptyCategoryStore()));
        context.Services.AddSingleton(new GetServicesHandler(new ThrowingHomeServiceStore()));
        context.Services.AddSingleton(NullLogger<Home>.Instance);

        var component = context.Render<Home>();

        component.WaitForAssertion(() =>
            Assert.Contains("Не удалось загрузить сервисы", component.Markup, StringComparison.Ordinal));
        Assert.DoesNotContain("Simulated database failure", component.Markup, StringComparison.Ordinal);
    }

    private sealed class ThrowingHomeServiceStore : IHomeServiceStore
    {
        public Task<IReadOnlyList<HomeService>> ListAsync(
            bool includeInactive,
            Guid? categoryId,
            CancellationToken cancellationToken) =>
            Task.FromException<IReadOnlyList<HomeService>>(new InvalidOperationException("Simulated database failure"));

        public Task<HomeService?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<HomeService?>(null);

        public Task<bool> NameExistsAsync(
            string normalizedName,
            Guid? excludingId,
            CancellationToken cancellationToken) => Task.FromResult(false);

        public Task<bool> UrlExistsAsync(
            string normalizedUrl,
            Guid? excludingId,
            CancellationToken cancellationToken) => Task.FromResult(false);

        public void Add(HomeService service)
        {
        }

        public void Update(HomeService service)
        {
        }

        public void Remove(HomeService service)
        {
        }

        public Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(PersistenceResult.Saved);
    }

    private sealed class EmptyCategoryStore : ICategoryStore
    {
        public Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Category>>([]);

        public Task<Category?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<Category?>(null);

        public Task<bool> NameExistsAsync(
            string normalizedName,
            Guid? excludingId,
            CancellationToken cancellationToken) => Task.FromResult(false);

        public Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);

        public void Add(Category category)
        {
        }

        public void Update(Category category)
        {
        }

        public void Remove(Category category)
        {
        }

        public Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(PersistenceResult.Saved);
    }
}
