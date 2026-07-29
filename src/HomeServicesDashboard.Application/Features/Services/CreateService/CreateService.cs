using FluentValidation;
using FluentValidation.Results;
using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Common;
using HomeServicesDashboard.Domain.Common;
using HomeServicesDashboard.Domain.Services;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Features.Services.CreateService;

public sealed record CreateServiceCommand(
    string Name,
    string? Description,
    string Url,
    Guid? CategoryId,
    string? Icon,
    int SortOrder = 0,
    string Accent = ServiceAccent.Default);

public sealed class CreateServiceValidator : AbstractValidator<CreateServiceCommand>
{
    public CreateServiceValidator() => ServiceValidationRules.Apply(
        this,
        request => request.Name,
        request => request.Description,
        request => request.Url,
        request => request.Icon,
        request => request.Accent,
        request => request.SortOrder);
}

public sealed class CreateServiceHandler(
    IHomeServiceStore services,
    ICategoryStore categories,
    IValidator<CreateServiceCommand> validator,
    TimeProvider timeProvider,
    ILogger<CreateServiceHandler> logger)
{
    public async Task<UseCaseResult<ServiceDto>> HandleAsync(
        CreateServiceCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return UseCaseResult.Validation<ServiceDto>(validation);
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

        if (await services.NameExistsAsync(normalizedName, null, cancellationToken))
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this name already exists.");
        }

        if (await services.UrlExistsAsync(normalizedUrl, null, cancellationToken))
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this URL already exists.");
        }

        HomeService service = HomeService.Create(
            command.Name,
            command.Description,
            command.Url,
            command.CategoryId,
            command.Icon,
            command.SortOrder,
            timeProvider.GetUtcNow(),
            command.Accent);

        services.Add(service);
        if (await services.SaveChangesAsync(cancellationToken) == PersistenceResult.Conflict)
        {
            return UseCaseResult.Conflict<ServiceDto>("A service with this name or URL already exists.");
        }

        ApplicationLog.ServiceCreated(logger, service.Id);
        return UseCaseResult.Success(service.ToDto());
    }
}
