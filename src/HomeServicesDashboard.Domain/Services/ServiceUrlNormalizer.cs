namespace HomeServicesDashboard.Domain.Services;

public static class ServiceUrlNormalizer
{
    private static readonly HashSet<string> AllowedSchemes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            Uri.UriSchemeHttp,
            Uri.UriSchemeHttps,
        };

    public static bool TryNormalize(string? value, out string normalizedUrl)
    {
        normalizedUrl = string.Empty;

        if (string.IsNullOrWhiteSpace(value) ||
            !Uri.TryCreate(value.Trim(), UriKind.Absolute, out Uri? uri) ||
            !AllowedSchemes.Contains(uri.Scheme) ||
            string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo))
        {
            return false;
        }

        var builder = new UriBuilder(uri)
        {
            Scheme = uri.Scheme.ToLowerInvariant(),
            Host = uri.IdnHost.ToLowerInvariant(),
        };

        if (uri.IsDefaultPort)
        {
            builder.Port = -1;
        }

        normalizedUrl = builder.Uri.AbsoluteUri;
        return normalizedUrl.Length <= ModelLimits.ServiceUrl;
    }

    public static string Normalize(string value)
    {
        if (!TryNormalize(value, out string normalizedUrl))
        {
            throw new ArgumentException(
                "URL must be an absolute HTTP or HTTPS address without credentials.",
                nameof(value));
        }

        return normalizedUrl;
    }
}
