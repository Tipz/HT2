using FluentValidation;
using HomeServicesDashboard.Application.Abstractions;
using HomeServicesDashboard.Application.Common;
using HomeServicesDashboard.Domain;
using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Common;
using Microsoft.Extensions.Logging;

namespace HomeServicesDashboard.Application.Features.Categories.ManageCategories;

public sealed record CreateCategoryCommand(string Name, int SortOrder = 0);

public sealed record UpdateCategoryCommand(Guid Id, string Name, int SortOrder);

public sealed record DeleteCategoryCommand(Guid Id);

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(ModelLimits.CategoryName);
        RuleFor(command => command.SortOrder).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Name).NotEmpty().MaximumLength(ModelLimits.CategoryName);
        RuleFor(command => command.SortOrder).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateCategoryHandler(
    ICategoryStore store,
    IValidator<CreateCategoryCommand> validator,
    ILogger<CreateCategoryHandler> logger)
{
    public async Task<UseCaseResult<CategoryDto>> HandleAsync(
        CreateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return UseCaseResult.Validation<CategoryDto>(validation);
        }

        string normalizedName = TextNormalizer.NormalizeKey(command.Name, nameof(command.Name));
        if (await store.NameExistsAsync(normalizedName, null, cancellationToken))
        {
            return UseCaseResult.Conflict<CategoryDto>("A category with this name already exists.");
        }

        Category category = Category.Create(command.Name, command.SortOrder);
        store.Add(category);
        if (await store.SaveChangesAsync(cancellationToken) == PersistenceResult.Conflict)
        {
            return UseCaseResult.Conflict<CategoryDto>("A category with this name already exists.");
        }

        ApplicationLog.CategoryCreated(logger, category.Id);
        return UseCaseResult.Success(category.ToDto());
    }
}

public sealed class UpdateCategoryHandler(
    ICategoryStore store,
    IValidator<UpdateCategoryCommand> validator,
    ILogger<UpdateCategoryHandler> logger)
{
    public async Task<UseCaseResult<CategoryDto>> HandleAsync(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return UseCaseResult.Validation<CategoryDto>(validation);
        }

        Category? category = await store.FindAsync(command.Id, cancellationToken);
        if (category is null)
        {
            return UseCaseResult.NotFound<CategoryDto>("Category was not found.");
        }

        string normalizedName = TextNormalizer.NormalizeKey(command.Name, nameof(command.Name));
        if (await store.NameExistsAsync(normalizedName, command.Id, cancellationToken))
        {
            return UseCaseResult.Conflict<CategoryDto>("A category with this name already exists.");
        }

        category.Update(command.Name, command.SortOrder);
        store.Update(category);
        if (await store.SaveChangesAsync(cancellationToken) == PersistenceResult.Conflict)
        {
            return UseCaseResult.Conflict<CategoryDto>("A category with this name already exists.");
        }

        ApplicationLog.CategoryUpdated(logger, category.Id);
        return UseCaseResult.Success(category.ToDto());
    }
}

public sealed class DeleteCategoryHandler(
    ICategoryStore store,
    ILogger<DeleteCategoryHandler> logger)
{
    public async Task<UseCaseResult<Guid>> HandleAsync(
        DeleteCategoryCommand command,
        CancellationToken cancellationToken)
    {
        Category? category = await store.FindAsync(command.Id, cancellationToken);
        if (category is null)
        {
            return UseCaseResult.NotFound<Guid>("Category was not found.");
        }

        if (await store.IsInUseAsync(command.Id, cancellationToken))
        {
            return UseCaseResult.Conflict<Guid>("Category is used by one or more services.");
        }

        store.Remove(category);
        if (await store.SaveChangesAsync(cancellationToken) == PersistenceResult.Conflict)
        {
            return UseCaseResult.Conflict<Guid>("Category is used by one or more services.");
        }

        ApplicationLog.CategoryDeleted(logger, category.Id);
        return UseCaseResult.Success(category.Id);
    }
}
