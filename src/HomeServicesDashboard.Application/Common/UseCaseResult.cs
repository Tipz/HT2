using FluentValidation.Results;

namespace HomeServicesDashboard.Application.Common;

public enum UseCaseStatus
{
    Success,
    ValidationFailure,
    NotFound,
    Conflict,
}

public sealed record UseCaseError(string PropertyName, string Message);

public sealed record UseCaseResult<T>(
    UseCaseStatus Status,
    T? Value = default,
    IReadOnlyList<UseCaseError>? Errors = null)
{
    public bool IsSuccess => Status == UseCaseStatus.Success;
}

public static class UseCaseResult
{
    public static UseCaseResult<T> Success<T>(T value) => new(UseCaseStatus.Success, value);

    public static UseCaseResult<T> Validation<T>(ValidationResult result) =>
        new(
            UseCaseStatus.ValidationFailure,
            Errors: result.Errors
                .Select(error => new UseCaseError(error.PropertyName, error.ErrorMessage))
                .ToArray());

    public static UseCaseResult<T> NotFound<T>(string message) =>
        new(UseCaseStatus.NotFound, Errors: [new UseCaseError(string.Empty, message)]);

    public static UseCaseResult<T> Conflict<T>(string message) =>
        new(UseCaseStatus.Conflict, Errors: [new UseCaseError(string.Empty, message)]);
}
