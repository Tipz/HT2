using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Domain.Categories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HomeServicesDashboard.Infrastructure.Persistence;

internal sealed class EfCategoryStore(IDbContextFactory<DashboardDbContext> contextFactory)
    : ICategoryStore
{
    private Category? added;
    private Category? updated;
    private Category? removed;

    public async Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.SortOrder)
            .ThenBy(category => category.Name)
            .ThenBy(category => category.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string normalizedName,
        Guid? excludingId,
        CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Categories.AnyAsync(
            category => category.NormalizedName == normalizedName &&
                (!excludingId.HasValue || category.Id != excludingId.Value),
            cancellationToken);
    }

    public async Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.HomeServices.AnyAsync(
            service => service.CategoryId == id,
            cancellationToken);
    }

    public void Add(Category category) => added = category;

    public void Update(Category category) => updated = category;

    public void Remove(Category category) => removed = category;

    public async Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken)
    {
        await using DashboardDbContext context = await contextFactory.CreateDbContextAsync(cancellationToken);

        if (added is not null)
        {
            context.Categories.Add(added);
        }

        if (updated is not null)
        {
            context.Categories.Update(updated);
        }

        if (removed is not null)
        {
            context.Categories.Remove(removed);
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
