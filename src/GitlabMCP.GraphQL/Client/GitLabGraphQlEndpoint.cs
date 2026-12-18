namespace GitlabMCP.GraphQL.Client;

public static class GitLabGraphQlEndpoint
{
    public static Uri Resolve(Uri restApiV4BaseAddress)
    {
        var segments = restApiV4BaseAddress.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length < 2 || segments[^1] != "v4" || segments[^2] != "api")
            throw new InvalidOperationException(
                $"GitLabClientOptions.BaseAddress '{restApiV4BaseAddress}' does not end in '/api/v4/'; " +
                "cannot derive the GraphQL endpoint from it.");

        var prefix = string.Join('/', segments[..^2]);
        var path = string.IsNullOrEmpty(prefix) ? "/api/graphql" : $"/{prefix}/api/graphql";

        return new UriBuilder(restApiV4BaseAddress) { Path = path, Query = "", Fragment = "" }.Uri;
    }
}