namespace GitlabMCP.Options;

internal sealed class ValidateGitLabClientOptions : IValidateOptions<GitLabClientOptions>
{
    public ValidateOptionsResult Validate(string? name, GitLabClientOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.AccessToken))
            return ValidateOptionsResult.Fail(
                "GitLab token is required. Set GITLAB_TOKEN (or GitLab__AccessToken).");

        if (options.AuthenticationMode != GitLabAuthenticationMode.PersonalAccessToken)
            return ValidateOptionsResult.Fail(
                "Only PersonalAccessToken authentication is supported (PRIVATE-TOKEN header).");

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
