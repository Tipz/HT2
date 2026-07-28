using HomeServicesDashboard.Application.Abstractions;

namespace HomeServicesDashboard.Application.Features.Categories.GetCategories;

public sealed class GetCategoriesHandler(ICategoryStore store)
{
    public async Task<IReadOnlyList<CategoryDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var categories = await store.ListAsync(cancellationToken);
        return categories.Select(category => category.ToDto()).ToArray();
    }
}
