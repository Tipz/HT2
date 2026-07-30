using Bunit;
using HomeServicesDashboard.Web.Components.Dashboard;
using HomeServicesDashboard.Web.Components.Layout;

namespace HomeServicesDashboard.ComponentTests;

public sealed class DashboardHeaderTests : IDisposable
{
    private readonly BunitContext context = new();

    [Fact]
    public void RenderStartsWithSystemThemeAndAppliesNextThemeOnDemand()
    {
        var themeState = new DashboardThemeState();

        var component = context.Render<DashboardHeader>(parameters => parameters
            .AddCascadingValue(themeState));
        var themeButton = component.Find("button[title='Тема: системная']");

        themeButton.Click();

        Assert.Equal("Тема: светлая", component.Find("button.icon-action").GetAttribute("title"));
        Assert.Equal(DashboardThemeMode.Light, themeState.Mode);
    }

    public void Dispose() => context.Dispose();
}
