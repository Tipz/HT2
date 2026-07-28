using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Domain.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HomeServicesDashboard.Infrastructure.Persistence;

internal sealed class EfHomeServiceStore(IDbContextFactory<DashboardDbContext> contextFactory)
    : IHomeServiceStore
{
    private HomeService? added;
    private HomeService? updated;
    private HomeService? removed;

    public async Task<IReadOnlyList<HomeService>> ListAsync(
        bool includeInactive,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        IQueryable<HomeService> query = context.HomeServices
            .AsNoTracking()
            .Include(service => service.Category);

        if (!includeInactive)
        {
            query = query.Where(service => service.IsActive);
        }

        if (categoryId is Guid selectedCategoryId)
        {
            query = query.Where(service => service.CategoryId == selectedCategoryId);
        }

        return await query
            .OrderBy(service => service.SortOrder)
            .ThenBy(service => service.Name)
            .ThenBy(service => service.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<HomeService?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.HomeServices
            .AsNoTracking()
            .Include(service => service.Category)
            .SingleOrDefaultAsync(service => service.Id == id, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string normalizedName,
        Guid? excludingId,
        CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.HomeServices.AnyAsync(
            service => service.NormalizedName == normalizedName &&
                (!excludingId.HasValue || service.Id != excludingId.Value),
            cancellationToken);
    }

    public async Task<bool> UrlExistsAsync(
        string normalizedUrl,
        Guid? excludingId,
        CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.HomeServices.AnyAsync(
            service => service.NormalizedUrl == normalizedUrl &&
                (!excludingId.HasValue || service.Id != excludingId.Value),
            cancellationToken);
    }

    public void Add(HomeService service) => added = service;

    public void Update(HomeService service) => updated = service;

    public void Remove(HomeService service) => removed = service;

    public async Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);

        if (added is not null)
        {
            context.HomeServices.Add(added);
        }

        if (updated is not null)
        {
            context.HomeServices.Update(updated);
        }

        if (removed is not null)
        {
            context.HomeServices.Remove(removed);
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            ClearPendingChanges();
            return PersistenceResult.Saved;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            ClearPendingChanges();
            return PersistenceResult.Conflict;
        }
    }

    private void ClearPendingChanges()
    {
        added = null;
        updated = null;
        removed = null;
    }
}
