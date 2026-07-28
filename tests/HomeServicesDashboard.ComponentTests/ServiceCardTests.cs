using Bunit;
using HomeServicesDashboard.Application.Features.Services;
using HomeServicesDashboard.Web.Components.Services;

namespace HomeServicesDashboard.ComponentTests;

public sealed class ServiceCardTests : IDisposable
{
    private readonly BunitContext context = new();

    [Fact]
    public void RenderUsesSafeBlankTargetAttributesForExternalLink()
    {
        ServiceDto service = CreateService("Media", "https://example.com/");

        var component = context.Render<ServiceCard>(parameters => parameters.Add(card => card.Service, service));
        var link = component.Find("a.service-link");

        Assert.Equal("_blank", link.GetAttribute("target"));
        Assert.Equal("noopener noreferrer", link.GetAttribute("rel"));
        Assert.Equal(service.Url, link.GetAttribute("href"));
    }

    [Fact]
    public void RenderHtmlEncodesUserText()
    {
        ServiceDto service = CreateService("<script>alert(1)</script>", "https://example.com/");

        var component = context.Render<ServiceCard>(parameters => parameters.Add(card => card.Service, service));

        Assert.DoesNotContain("<script>", component.Markup, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;", component.Markup, StringComparison.Ordinal);
    }

    public void Dispose() => context.Dispose();

    private static ServiceDto CreateService(string name, string url) =>
        new(
            Guid.NewGuid(),
            name,
            "Description",
            url,
            null,
            null,
            null,
            true,
            0,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);
}
