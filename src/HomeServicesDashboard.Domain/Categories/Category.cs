using HomeServicesDashboard.Domain.Common;

namespace HomeServicesDashboard.Domain.Categories;

public sealed class Category
{
    private Category()
    {
    }

    private Category(Guid id, string name, int sortOrder)
    {
        Id = id;
        SetName(name);
        SetSortOrder(sortOrder);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string NormalizedName { get; private set; } = string.Empty;

    public int SortOrder { get; private set; }

    public static Category Create(string name, int sortOrder = 0) =>
        new(Guid.NewGuid(), name, sortOrder);

    public static Category Create(Guid id, string name, int sortOrder = 0)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Category identifier cannot be empty.", nameof(id));
        }

        return new Category(id, name, sortOrder);
    }

    public void Update(string name, int sortOrder)
    {
        SetName(name);
        SetSortOrder(sortOrder);
    }

    private void SetName(string name)
    {
        string normalized = TextNormalizer.NormalizeRequired(name, nameof(name));
        if (normalized.Length > ModelLimits.CategoryName)
        {
            throw new ArgumentException($"Category name cannot exceed {ModelLimits.CategoryName} characters.", nameof(name));
        }

        Name = normalized;
        NormalizedName = normalized.ToUpperInvariant();
    }

    private void SetSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sortOrder), "Sort order cannot be negative.");
        }

        SortOrder = sortOrder;
    }
}
