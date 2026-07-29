namespace HomeServicesDashboard.Domain.Services;

public static class ServiceAccent
{
    public const string Default = Blue;
    public const string Blue = "blue";
    public const string Mint = "mint";
    public const string Amber = "amber";
    public const string Violet = "violet";
    public const string Sky = "sky";

    public static IReadOnlySet<string> Allowed { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        Blue,
        Mint,
        Amber,
        Violet,
        Sky,
    };

    public static bool IsAllowed(string value) => Allowed.Contains(value);
}
