namespace HomeServicesDashboard.Application.Features.Services;

public sealed record ServiceDto(
    Guid Id,
    string Name,
    string? Description,
    string Url,
    Guid? CategoryId,
    string? CategoryName,
    string? Icon,
    bool IsActive,
    int SortOrder,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
