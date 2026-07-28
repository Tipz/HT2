using HomeServicesDashboard.Domain.Categories;

namespace HomeServicesDashboard.Application.Abstractions;

public interface ICategoryStore
{
    Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken);

    Task<Category?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(
        string normalizedName,
        Guid? excludingId,
        CancellationToken cancellationToken);

    Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken);

    void Add(Category category);

    void Update(Category category);

    void Remove(Category category);

    Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken);
}
