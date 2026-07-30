namespace HomeServicesDashboard.Web.Components.Layout;

public enum DashboardThemeMode
{
    System,
    Light,
    Dark,
}

public sealed class DashboardThemeState
{
    public DashboardThemeMode Mode { get; private set; } = DashboardThemeMode.System;

    public event Action? Changed;

    public event Func<DashboardThemeMode, Task>? ModeChanged;

    public Task CycleAsync() => SetAsync(Mode switch
    {
        DashboardThemeMode.System => DashboardThemeMode.Light,
        DashboardThemeMode.Light => DashboardThemeMode.Dark,
        _ => DashboardThemeMode.System,
    });

    public async Task SetAsync(DashboardThemeMode mode)
    {
        if (Mode == mode)
        {
            return;
        }

        Mode = mode;
        Changed?.Invoke();
        if (ModeChanged is not null)
        {
            await ModeChanged.Invoke(mode);
        }
    }
}
