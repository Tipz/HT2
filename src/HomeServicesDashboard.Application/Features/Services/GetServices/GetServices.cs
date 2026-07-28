using HomeServicesDashboard.Application.Abstractions;

namespace HomeServicesDashboard.Application.Features.Services.GetServices;

public sealed record GetServicesQuery(bool IncludeInactive = false, Guid? CategoryId = null);

public sealed class GetServicesHandler(IHomeServiceStore store)
{
    public async Task<IReadOnlyList<ServiceDto>> HandleAsync(
        GetServicesQuery query,
        CancellationToken cancellationToken)
    {
        var services = await store.ListAsync(query.IncludeInactive, query.CategoryId, cancellationToken);
        return services.Select(service => service.ToDto()).ToArray();
    }
}
