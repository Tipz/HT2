using HomeServicesDashboard.Domain.Services;

namespace HomeServicesDashboard.Application.Abstractions;

public interface IHomeServiceStore
{
    Task<IReadOnlyList<HomeService>> ListAsync(
        bool includeInactive,
        Guid? categoryId,
        CancellationToken cancellationToken);

    Task<HomeService?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(
        string normalizedName,
        Guid? excludingId,
        CancellationToken cancellationToken);

    Task<bool> UrlExistsAsync(
        string normalizedUrl,
        Guid? excludingId,
        CancellationToken cancellationToken);

    void Add(HomeService service);

    void Update(HomeService service);

    void Remove(HomeService service);

    Task<PersistenceResult> SaveChangesAsync(CancellationToken cancellationToken);
}
