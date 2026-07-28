using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Common;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Features.Services.DeleteService;

public sealed record DeleteServiceCommand(Guid Id);

public sealed class DeleteServiceHandler(
    IHomeServiceStore store,
    ILogger<DeleteServiceHandler> logger)
{
    public async Task<UseCaseResult<Guid>> HandleAsync(
        DeleteServiceCommand command,
        CancellationToken cancellationToken)
    {
        var service = await store.FindAsync(command.Id, cancellationToken);
        if (service is null)
        {
            return UseCaseResult.NotFound<Guid>("Service was not found.");
        }

        store.Remove(service);
        await store.SaveChangesAsync(cancellationToken);
        ApplicationLog.ServiceDeleted(logger, service.Id);
        return UseCaseResult.Success(service.Id);
    }
}
