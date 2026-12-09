namespace Messaging.Http.Helpers;

/// <summary>
/// Provides helpers for building HTTP request URIs.
/// </summary>
public static class UriHelper
{
    /// <summary>
    /// Combines an absolute base address with a relative route.
    /// </summary>
    /// <param name="baseAddress">The absolute base address. Must end with '/'.</param>
    /// <param name="route">The route appended to the base address. Must not start with '/'.</param>
    /// <returns>The combined URI.</returns>
    /// <exception cref="ArgumentNullException">Thrown when baseAddress is null.</exception>
    /// <exception cref="ArgumentException">Thrown when route is null or white space, baseAddress is not absolute or does not end with '/', or route starts with '/'.</exception>
    public static Uri Combine(Uri baseAddress, string route)
    {
        ArgumentNullException.ThrowIfNull(baseAddress);
        ArgumentException.ThrowIfNullOrWhiteSpace(route);

        if (!baseAddress.IsAbsoluteUri || !baseAddress.AbsolutePath.EndsWith('/'))
        {
            throw new ArgumentException("Base address must be absolute and end with '/'.", nameof(baseAddress));
        }

        if (route.StartsWith('/'))
        {
            throw new ArgumentException("Route must not start with '/'.", nameof(route));
        }

        return new Uri(baseAddress, route);
    }
}
