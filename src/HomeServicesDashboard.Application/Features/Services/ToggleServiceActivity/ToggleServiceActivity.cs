using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Common;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Features.Services.ToggleServiceActivity;

public sealed record ToggleServiceActivityCommand(Guid Id, bool IsActive);

public sealed class ToggleServiceActivityHandler(
    IHomeServiceStore store,
    TimeProvider timeProvider,
    ILogger<ToggleServiceActivityHandler> logger)
{
    public async Task<UseCaseResult<ServiceDto>> HandleAsync(
        ToggleServiceActivityCommand command,
        CancellationToken cancellationToken)
    {
        var service = await store.FindAsync(command.Id, cancellationToken);
        if (service is null)
        {
            return UseCaseResult.NotFound<ServiceDto>("Service was not found.");
        }

        service.SetActivity(command.IsActive, timeProvider.GetUtcNow());
        store.Update(service);
        await store.SaveChangesAsync(cancellationToken);
        ApplicationLog.ServiceActivityChanged(logger, service.Id, service.IsActive);
        return UseCaseResult.Success(service.ToDto());
    }
}
