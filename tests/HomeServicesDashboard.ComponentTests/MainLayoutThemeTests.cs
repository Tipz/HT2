using Bunit;
using HomeServicesDashboard.Web.Components.Dashboard;
using HomeServicesDashboard.Web.Components.Layout;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Extensions;
using MudBlazor.Services;

namespace HomeServicesDashboard.ComponentTests;

public sealed class MainLayoutThemeTests : IAsyncDisposable
{
    private readonly BunitContext context = new();

    [Fact]
    public void ThemeControlUpdatesMudThemeProviderDarkMode()
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        RenderFragment body = builder =>
        {
            builder.OpenComponent<DashboardHeader>(0);
            builder.CloseComponent();
        };

        var component = context.Render<MainLayout>(parameters => parameters.Add(layout => layout.Body, body));
        component.Find("button.icon-action").Click();
        component.Find("button.icon-action").Click();

        MudThemeProvider provider = component.FindComponent<MudThemeProvider>().Instance;
        Assert.True(provider.GetState(themeProvider => themeProvider.IsDarkMode));
        Assert.False(provider.GetState(themeProvider => themeProvider.ObserveSystemDarkModeChange));
    }

    public ValueTask DisposeAsync() => context.DisposeAsync();
}
