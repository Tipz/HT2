using HomeServicesDashboard.Domain.Categories;

namespace HomeServicesDashboard.Application.Features.Categories;

public sealed record CategoryDto(Guid Id, string Name, int SortOrder);

internal static class CategoryMapping
{
    public static CategoryDto ToDto(this Category category) =>
        new(category.Id, category.Name, category.SortOrder);
}
