namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     A newly created OAuth application together with its plaintext client secret -- projected anyway
///     under the same plaintext-credential carve-out PeopleTools.cs documents for personal/impersonation/
///     resource access token creation and AdminTools.cs's own <c>ExchangePlatformTokenAsync</c> already
///     uses: minting and returning this secret exactly once is the entire purpose of
///     <c>gitlab_create_oauth_application</c>/<c>gitlab_create_my_oauth_application</c>. GitLab cannot
///     disclose it again afterward, and no other tool ever echoes it.
/// </summary>
public sealed record OAuthApplicationWithSecretSummary(
    long Id,
    string? ApplicationId,
    string? ApplicationName,
    string? CallbackUrl,
    bool? Confidential,
    IReadOnlyList<string> Scopes,
    string Secret);