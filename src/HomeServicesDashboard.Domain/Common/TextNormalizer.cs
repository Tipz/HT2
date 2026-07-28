namespace HomeServicesDashboard.Domain.Common;

public static class TextNormalizer
{
    public static string NormalizeRequired(string value, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);

        string normalized = value.Trim();
        if (normalized.Length == 0)
        {
            throw new ArgumentException("Value cannot be empty or whitespace.", parameterName);
        }

        return normalized;
    }

    public static string NormalizeKey(string value, string parameterName) =>
        NormalizeRequired(value, parameterName).ToUpperInvariant();

    public static string? NormalizeOptional(string? value)
    {
        string? normalized = value?.Trim();
        return string.IsNullOrEmpty(normalized) ? null : normalized;
    }
}
