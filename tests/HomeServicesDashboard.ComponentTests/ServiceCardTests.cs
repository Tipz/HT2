using Bunit;
using HomeServicesDashboard.Application.Features.Services;
using HomeServicesDashboard.Domain.Services;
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
        Assert.Empty(component.FindAll(".service-address"));
    }

    [Fact]
    public void RenderHtmlEncodesUserText()
    {
        ServiceDto service = CreateService("<script>alert(1)</script>", "https://example.com/");

        var component = context.Render<ServiceCard>(parameters => parameters.Add(card => card.Service, service));

        Assert.Empty(component.FindAll("script"));
        Assert.Equal(service.Name, component.Find(".service-name").TextContent);
    }

    [Fact]
    public void RenderDoesNotNavigateToUnsafeUrl()
    {
        ServiceDto service = CreateService("Unsafe", "javascript:alert(1)");

        var component = context.Render<ServiceCard>(parameters => parameters.Add(card => card.Service, service));

        Assert.Empty(component.FindAll("a.service-link"));
        Assert.Contains("Ссылка недоступна", component.Markup, StringComparison.Ordinal);
        Assert.Equal("Адрес недоступен", component.Find(".service-address").TextContent);
    }

    [Fact]
    public void RenderDoesNotLinkInactiveService()
    {
        ServiceDto service = CreateService("Offline", "https://example.com/") with { IsActive = false };

        var component = context.Render<ServiceCard>(parameters => parameters.Add(card => card.Service, service));

        Assert.Empty(component.FindAll("a.service-link"));
        Assert.Contains("Сервис отключён", component.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void ManagementModeUsesActionsWithoutExternalNavigation()
    {
        ServiceDto service = CreateService("Media", "https://example.com/");
        ServiceDto? editedService = null;

        var component = context.Render<ServiceCard>(parameters => parameters
            .Add(card => card.Service, service)
            .Add(card => card.ManagementMode, true)
            .Add(card => card.OnEdit, selected => editedService = selected));

        Assert.Empty(component.FindAll("a.service-link"));
        component.Find("button.service-card-edit").Click();
        Assert.Equal(service, editedService);
        Assert.Single(component.FindAll("details.card-actions"));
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
            ServiceAccent.Blue,
            true,
            0,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);
}
