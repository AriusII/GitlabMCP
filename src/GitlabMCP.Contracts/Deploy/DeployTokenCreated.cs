namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A freshly created deploy token together with its plaintext password — the only moment GitLab ever
///     discloses it (<c>GitLabDeployTokenWithSecret</c>'s own doc: "cannot be retrieved afterwards... every
///     read-side operation returns the secret-free <c>GitLabDeployToken</c> instead"). A deliberate secret
///     exception alongside People's <c>ImpersonationTokenCreated</c>, <c>RunnerRegistrationResult</c> and
///     <c>ResourceAccessTokenCreated</c>: without <see cref="Token" /> this tool cannot do what it exists to
///     do, since GitLab can never show the value again after this one response.
/// </summary>
public sealed record DeployTokenCreated(
    long Id,
    string? Name,
    string? Username,
    string Token,
    DateTimeOffset? ExpiresAt,
    IReadOnlyList<string> Scopes);