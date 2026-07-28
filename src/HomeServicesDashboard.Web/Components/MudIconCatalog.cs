using MudBlazor;

namespace HomeServicesDashboard.Web.Components;

public sealed record MudIconOption(string Name, string Label, string Value);

public static class MudIconCatalog
{
    public static IReadOnlyList<MudIconOption> Options { get; } =
    [
        new("Icons.Material.Filled.Home", "Дом", Icons.Material.Filled.Home),
        new("Icons.Material.Filled.Router", "Роутер", Icons.Material.Filled.Router),
        new("Icons.Material.Filled.Storage", "Хранилище", Icons.Material.Filled.Storage),
        new("Icons.Material.Filled.Cloud", "Облако", Icons.Material.Filled.Cloud),
        new("Icons.Material.Filled.Dns", "Сервер", Icons.Material.Filled.Dns),
        new("Icons.Material.Filled.PhotoLibrary", "Фотографии", Icons.Material.Filled.PhotoLibrary),
        new("Icons.Material.Filled.Movie", "Видео", Icons.Material.Filled.Movie),
        new("Icons.Material.Filled.MusicNote", "Музыка", Icons.Material.Filled.MusicNote),
        new("Icons.Material.Filled.MenuBook", "Документация", Icons.Material.Filled.MenuBook),
        new("Icons.Material.Filled.Settings", "Настройки", Icons.Material.Filled.Settings),
    ];

    public static string Resolve(string? name) =>
        Options.FirstOrDefault(option => option.Name == name)?.Value ?? Icons.Material.Filled.Apps;
}
