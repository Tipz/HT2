using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Common;

namespace HomeServicesDashboard.Domain.Services;

public sealed class HomeService
{
    private HomeService()
    {
    }

    private HomeService(
        Guid id,
        string name,
        string? description,
        string url,
        Guid? categoryId,
        string? icon,
        bool isActive,
        int sortOrder,
        DateTimeOffset createdAtUtc,
        string accent)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Service identifier cannot be empty.", nameof(id));
        }

        Id = id;
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
        ApplyDetails(name, description, url, categoryId, icon, sortOrder, accent);
        IsActive = isActive;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string NormalizedName { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string Url { get; private set; } = string.Empty;

    public string NormalizedUrl { get; private set; } = string.Empty;

    public Guid? CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public string? Icon { get; private set; }

    public string Accent { get; private set; } = ServiceAccent.Default;

    public bool IsActive { get; private set; }

    public int SortOrder { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static HomeService Create(
        string name,
        string? description,
        string url,
        Guid? categoryId,
        string? icon,
        int sortOrder,
        DateTimeOffset utcNow,
        string accent = ServiceAccent.Default) =>
        new(Guid.NewGuid(), name, description, url, categoryId, icon, true, sortOrder, utcNow, accent);

    public static HomeService Create(
        Guid id,
        string name,
        string? description,
        string url,
        Guid? categoryId,
        string? icon,
        bool isActive,
        int sortOrder,
        DateTimeOffset utcNow,
        string accent = ServiceAccent.Default) =>
        new(id, name, description, url, categoryId, icon, isActive, sortOrder, utcNow, accent);

    public void Update(
        string name,
        string? description,
        string url,
        Guid? categoryId,
        string? icon,
        int sortOrder,
        DateTimeOffset utcNow,
        string accent = ServiceAccent.Default)
    {
        ApplyDetails(name, description, url, categoryId, icon, sortOrder, accent);
        UpdatedAtUtc = utcNow.ToUniversalTime();
    }

    public void SetActivity(bool isActive, DateTimeOffset utcNow)
    {
        if (IsActive == isActive)
        {
            return;
        }

        IsActive = isActive;
        UpdatedAtUtc = utcNow.ToUniversalTime();
    }

    private void ApplyDetails(
        string name,
        string? description,
        string url,
        Guid? categoryId,
        string? icon,
        int sortOrder,
        string accent)
    {
        string normalizedName = TextNormalizer.NormalizeRequired(name, nameof(name));
        string? normalizedDescription = TextNormalizer.NormalizeOptional(description);
        string? normalizedIcon = TextNormalizer.NormalizeOptional(icon);

        if (normalizedName.Length > ModelLimits.ServiceName)
        {
            throw new ArgumentException($"Service name cannot exceed {ModelLimits.ServiceName} characters.", nameof(name));
        }

        if (normalizedDescription?.Length > ModelLimits.ServiceDescription)
        {
            throw new ArgumentException($"Description cannot exceed {ModelLimits.ServiceDescription} characters.", nameof(description));
        }

        if (normalizedIcon?.Length > ModelLimits.ServiceIcon)
        {
            throw new ArgumentException($"Icon name cannot exceed {ModelLimits.ServiceIcon} characters.", nameof(icon));
        }

        if (sortOrder < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sortOrder), "Sort order cannot be negative.");
        }

        if (!ServiceAccent.IsAllowed(accent))
        {
            throw new ArgumentException("Service accent is not supported.", nameof(accent));
        }

        string normalizedUrl = ServiceUrlNormalizer.Normalize(url);

        Name = normalizedName;
        NormalizedName = normalizedName.ToUpperInvariant();
        Description = normalizedDescription;
        Url = normalizedUrl;
        NormalizedUrl = normalizedUrl;
        CategoryId = categoryId;
        Icon = normalizedIcon;
        Accent = accent;
        SortOrder = sortOrder;
    }
}
