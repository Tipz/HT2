using HomeServicesDashboard.Domain.Services;

namespace HomeServicesDashboard.UnitTests.Domain;

public sealed class ServiceUrlNormalizerTests
{
    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:text/html,test")]
    [InlineData("/relative/path")]
    [InlineData("https://user:password@example.com")]
    [InlineData("")]
    public void TryNormalizeReturnsFalseForUnsafeOrRelativeUrl(string value)
    {
        bool result = ServiceUrlNormalizer.TryNormalize(value, out string normalized);

        Assert.False(result);
        Assert.Equal(string.Empty, normalized);
    }

    [Fact]
    public void NormalizeReturnsCanonicalUrlForEquivalentHostAndDefaultPort()
    {
        string normalized = ServiceUrlNormalizer.Normalize(" HTTPS://EXAMPLE.COM:443 ");

        Assert.Equal("https://example.com/", normalized);
    }
}
