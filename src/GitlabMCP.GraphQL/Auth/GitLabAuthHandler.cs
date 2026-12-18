namespace GitlabMCP.GraphQL.Auth;

/// <summary>Applies the same PRIVATE-TOKEN authentication header as the REST client configuration.</summary>
public sealed class GitLabAuthHandler(IOptions<GitLabClientOptions> options) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var o = options.Value;
        request.Headers.TryAddWithoutValidation("PRIVATE-TOKEN", o.AccessToken);

        return base.SendAsync(request, cancellationToken);
    }
}