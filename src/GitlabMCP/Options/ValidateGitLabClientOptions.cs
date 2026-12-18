using GitlabMCP.GraphQL.Client;

namespace GitlabMCP.Options;

internal sealed class ValidateGitLabClientOptions(IConfiguration configuration) : IValidateOptions<GitLabClientOptions>
{
    private static readonly string[] UnsupportedAuthKeys =
    [
        "GitLab:Username",
        "GitLab:Password",
        "GitLab:OAuthToken",
        "GitLab:JobToken",
        "GitLab:AccessKey"
    ];

    public ValidateOptionsResult Validate(string? name, GitLabClientOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.AccessToken))
            return ValidateOptionsResult.Fail(
                "GitLab token is required. Set GITLAB_TOKEN.");

        var configuredUnsupportedKeys = UnsupportedAuthKeys
            .Where(key => !string.IsNullOrWhiteSpace(configuration[key]))
            .ToArray();

        if (configuredUnsupportedKeys.Length > 0)
            return ValidateOptionsResult.Fail(
                $"Only token-based authentication is supported. Remove: {string.Join(", ", configuredUnsupportedKeys)}");

        if (options.BaseAddress is not { IsAbsoluteUri: true } baseAddress ||
            !baseAddress.AbsoluteUri.EndsWith('/'))
            return ValidateOptionsResult.Fail(
                $"GitLab base address ('{options.BaseAddress}') must be an absolute URL.");

        try
        {
            GitLabGraphQlEndpoint.Resolve(baseAddress);
        }
        catch (InvalidOperationException ex)
        {
            return ValidateOptionsResult.Fail($"GitLab base address is invalid: {ex.Message}");
        }

        return ValidateOptionsResult.Success;
    }
}