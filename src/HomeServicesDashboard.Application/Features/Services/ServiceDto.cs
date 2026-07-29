namespace HomeServicesDashboard.Application.Features.Services;

public sealed record ServiceDto(
    Guid Id,
    string Name,
    string? Description,
    string Url,
    Guid? CategoryId,
    string? CategoryName,
    string? Icon,
    string Accent,
    bool IsActive,
    int SortOrder,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
