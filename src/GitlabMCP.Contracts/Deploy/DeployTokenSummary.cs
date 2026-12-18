namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Deploy token metadata only — <c>GitLabDeployToken</c> carries no secret value itself (the
///     plaintext token is returned once, by the create call, as a separate <c>GitLabDeployTokenWithSecret</c>
///     type this domain never touches).
/// </summary>
public sealed record DeployTokenSummary(
    long Id,
    string? Name,
    string? Username,
    DateTimeOffset? ExpiresAt,
    IReadOnlyList<string> Scopes,
    bool? Revoked,
    bool? Expired);