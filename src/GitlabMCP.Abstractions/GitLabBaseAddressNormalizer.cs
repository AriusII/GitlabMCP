namespace GitlabMCP.Abstractions;

public static class GitLabBaseAddressNormalizer
{
    public static Uri Normalize(Uri baseAddress)
    {
        if (!baseAddress.IsAbsoluteUri)
            return baseAddress;

        var segments = baseAddress.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length >= 2 && segments[^1] == "v4" && segments[^2] == "api")
            return WithPath(baseAddress, segments);

        if (Array.IndexOf(segments, "api") >= 0)
            return baseAddress;

        return WithPath(baseAddress, [.. segments, "api", "v4"]);
    }

    private static Uri WithPath(Uri baseAddress, string[] segments)
    {
        var path = "/" + string.Join('/', segments) + "/";
        return new UriBuilder(baseAddress) { Path = path, Query = "", Fragment = "" }.Uri;
    }
}
