using HomeServicesDashboard.Domain.Services;

namespace HomeServicesDashboard.Application.Features.Services;

internal static class ServiceMapping
{
    public static ServiceDto ToDto(this HomeService service) =>
        new(
            service.Id,
            service.Name,
            service.Description,
            service.Url,
            service.CategoryId,
            service.Category?.Name,
            service.Icon,
            service.Accent,
            service.IsActive,
            service.SortOrder,
            service.CreatedAtUtc,
            service.UpdatedAtUtc);
}
