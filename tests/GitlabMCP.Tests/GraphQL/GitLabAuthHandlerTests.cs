using System.Net;
using GitLab.Client.Configuration;
using GitlabMCP.GraphQL.Auth;
using Microsoft.Extensions.Options;

namespace GitlabMCP.Tests.GraphQL;

public sealed class GitLabAuthHandlerTests
{
    [Fact]
    public async Task SendAsync_AddsPrivateTokenHeader()
    {
        var options = Options.Create(new GitLabClientOptions
        {
            BaseAddress = new Uri("https://gitlab.com/api/v4/"),
            AccessToken = "token-value",
            AuthenticationMode = GitLabAuthenticationMode.PersonalAccessToken
        });

        HttpRequestMessage? capturedRequest = null;
        using var invoker = new HttpMessageInvoker(new GitLabAuthHandler(options)
        {
            InnerHandler = new StubHandler((request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            })
        });

        _ = await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Post, "https://gitlab.com/api/graphql"),
            CancellationToken.None);

        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest!.Headers.TryGetValues("PRIVATE-TOKEN", out var values));
        Assert.Equal("token-value", Assert.Single(values));
    }

    [Fact]
    public async Task SendAsync_RequestAlreadyHasPrivateToken_AddsConfiguredTokenValue()
    {
        var options = Options.Create(new GitLabClientOptions
        {
            BaseAddress = new Uri("https://gitlab.com/api/v4/"),
            AccessToken = "token-value",
            AuthenticationMode = GitLabAuthenticationMode.PersonalAccessToken
        });

        HttpRequestMessage? capturedRequest = null;
        using var invoker = new HttpMessageInvoker(new GitLabAuthHandler(options)
        {
            InnerHandler = new StubHandler((request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            })
        });

        var request = new HttpRequestMessage(HttpMethod.Post, "https://gitlab.com/api/graphql");
        request.Headers.TryAddWithoutValidation("PRIVATE-TOKEN", "existing-token");

        _ = await invoker.SendAsync(request, CancellationToken.None);

        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest!.Headers.TryGetValues("PRIVATE-TOKEN", out var values));
        Assert.Equal(["existing-token", "token-value"], values.ToArray());
    }

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return sendAsync(request, cancellationToken);
        }
    }
}
