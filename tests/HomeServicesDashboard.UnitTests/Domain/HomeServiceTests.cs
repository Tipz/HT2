using HomeServicesDashboard.Domain.Services;

namespace HomeServicesDashboard.UnitTests.Domain;

public sealed class HomeServiceTests
{
    [Fact]
    public void CreateNormalizesTextAndUtcTimestamps()
    {
        var timestamp = new DateTimeOffset(2026, 7, 28, 12, 0, 0, TimeSpan.FromHours(3));

        HomeService service = HomeService.Create(
            "  Media  ",
            "   ",
            "https://EXAMPLE.com:443",
            null,
            null,
            3,
            timestamp,
            ServiceAccent.Violet);

        Assert.Equal("Media", service.Name);
        Assert.Equal("MEDIA", service.NormalizedName);
        Assert.Null(service.Description);
        Assert.Equal("https://example.com/", service.Url);
        Assert.Equal(TimeSpan.Zero, service.CreatedAtUtc.Offset);
        Assert.True(service.IsActive);
        Assert.Equal(ServiceAccent.Violet, service.Accent);
    }

    [Fact]
    public void SetActivityUpdatesTimestampWhenValueChanges()
    {
        var created = new DateTimeOffset(2026, 7, 28, 9, 0, 0, TimeSpan.Zero);
        HomeService service = HomeService.Create("Media", null, "https://example.com", null, null, 0, created);
        DateTimeOffset updated = created.AddMinutes(5);

        service.SetActivity(false, updated);

        Assert.False(service.IsActive);
        Assert.Equal(updated, service.UpdatedAtUtc);
    }
}
