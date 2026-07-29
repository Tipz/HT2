using FluentValidation;
using FluentValidation.Results;
using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Common;
using HomeServicesDashboard.Domain.Common;
using HomeServicesDashboard.Domain.Services;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Features.Services.UpdateService;

public sealed record UpdateServiceCommand(
    Guid Id,
    string Name,
    string? Description,
    string Url,
    Guid? CategoryId,
    string? Icon,
    int SortOrder,
    string Accent = ServiceAccent.Default);

public sealed class UpdateServiceValidator : AbstractValidator<UpdateServiceCommand>
{
    public UpdateServiceValidator()
    {
        RuleFor(request => request.Id).NotEmpty();
        ServiceValidationRules.Apply(
            this,
            request => request.Name,
            request => request.Description,
            request => request.Url,
            request => request.Icon,
            request => request.Accent,
            request => request.SortOrder);
    }
}

public sealed class UpdateServiceHandler(
    IHomeServiceStore services,
    ICategoryStore categories,
    IValidator<UpdateServiceCommand> validator,
    TimeProvider timeProvider,
    ILogger<UpdateServiceHandler> logger)
{
    public async Task<UseCaseResult<ServiceDto>> HandleAsync(
        UpdateServiceCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return UseCaseResult.Validation<ServiceDto>(validation);
        }

        HomeService? service = await services.FindAsync(command.Id, cancellationToken);
        if (service is null)
        {
            return UseCaseResult.NotFound<ServiceDto>("Service was not found.");
        }

        if (command.CategoryId is Guid categoryId &&
            await categories.FindAsync(categoryId, cancellationToken) is null)
        {
            return UseCaseResult.Validation<ServiceDto>(
                new ValidationResult(
                    new[] { new ValidationFailure("CategoryId", "Selected category does not exist.") }));
        }

        string normalizedName = TextNormalizer.NormalizeKey(command.Name, nameof(command.Name));
        string normalizedUrl = ServiceUrlNormalizer.Normalize(command.Url);

        if (await services.NameExistsAsync(normalizedName, command.Id, cancellationToken))
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this name already exists.");
        }

        if (await services.UrlExistsAsync(normalizedUrl, command.Id, cancellationToken))
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this URL already exists.");
        }

        service.Update(
            command.Name,
            command.Description,
            command.Url,
            command.CategoryId,
            command.Icon,
            command.SortOrder,
            timeProvider.GetUtcNow(),
            command.Accent);

        services.Update(service);
        if (await services.SaveChangesAsync(cancellationToken) == PersistenceResult.Conflict)
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this name or URL already exists.");
        }

        ApplicationLog.ServiceUpdated(logger, service.Id);
        return UseCaseResult.Success(service.ToDto());
    }
}
